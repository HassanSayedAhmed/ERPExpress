using System.Globalization;
using System.Text.Json;
using Erp.Configuration.Changes;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Configuration.Api.Admin;

public sealed record OptionBody(RecordId Id);

/// <summary>Only the range for now. Who may change a setting, and whether companies see it, come with T267.</summary>
public sealed record PolicyBody(RangeBody? Range);

public sealed record RangeBody(decimal? Min, decimal? Max, bool AllowUnlimited, IReadOnlyList<string>? Choices);

public sealed record ItemBody(
    ChangeOp? Op, string? Key, SettingLevel? Level, string? ScopeId, string? RecordType, JsonElement? Value, OptionBody? Option, PolicyBody? Policy);

public sealed record ChangeBody(IReadOnlyList<ItemBody>? Items, IReadOnlyList<string>? TenantIds, DateTimeOffset? EffectiveFrom);

public sealed record SaveBody(string? PreviewToken, string? Reason, OutOfRangeChoice? OutOfRange);

public sealed record ReasonBody(string? Reason);

/// <param name="Left">What was in force at the place.</param>
/// <param name="Right">What it says from now on. Null for «ارجع للموروث».</param>
/// <param name="After">What is then in force there, and from which level.</param>
public sealed record DifferenceRow(string Key, Text2 Name, ChangeOp Op, SettingLevel Level, string? ScopeId, JsonElement? Left, JsonElement? Right, ValueAfter? After);

public sealed record BrokenRow(string Rule, Text2 Message, Text2 HowToFix, IReadOnlyList<string> TenantIds, DateTime OnDate);

public sealed record OutsideRow(string TenantId, Text2 Name, string Key, SettingLevel Level, string ScopeId, JsonElement Value, JsonElement? Nearest);

public sealed record PreviewAnswer(
    string PreviewToken, bool CanSave, int Companies, int OrdersInProgress, int Users, IReadOnlyList<StoppedNow> Stops, IReadOnlyList<DifferenceRow> Differences,
    IReadOnlyList<BrokenRow> BrokenRules, IReadOnlyList<OutsideRow> OutOfRangeCompanies, bool NeedsApproval);

/// <summary>Only what a saved answer may hold (T-14). The screen reads the setting again.</summary>
public sealed record SavedAnswerRow(RecordId Id, ChangeState State, DateTime EffectiveFrom);

/// <summary>Preview, save and cancel, for the platform admin (FR-050, FR-051).</summary>
internal static class ChangeEndpoints
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/admin/setting-changes/preview", async (ChangeBody body, ChangeService changes, SettingsCache cache, CancellationToken ct) =>
        {
            var found = await changes.PreviewAsync(Read(body), ct);
            var definitions = (await cache.GetAsync(null, ct)).Platform.Definitions;
            return TypedResults.Ok(new PreviewAnswer(
                found.PreviewToken, found.CanSave, found.Companies, found.OrdersInProgress, found.Users, found.Stops,
                [
                    .. found.Differences.Select(d => new DifferenceRow(
                        d.Key, definitions.GetValueOrDefault(d.Key)?.Name ?? new Text2(d.Key, d.Key), d.Op, d.Level, d.ScopeId.Length == 0 ? null : d.ScopeId, d.Old, d.New,
                        found.After.FirstOrDefault(a => (a.Key, a.Level, a.ScopeId) == (d.Key, d.Level, d.ScopeId)))),
                ],
                [.. found.BrokenRules.Select(b => new BrokenRow(b.Rule, b.Message, b.HowToFix, [.. b.TenantIds.Select(SettingEndpoints.Text)], b.OnDate))],
                [.. found.OutOfRange.Select(o => new OutsideRow(SettingEndpoints.Text(o.TenantId), o.Name, o.Key, o.Level, o.ScopeId, o.Value, o.Nearest))],
                NeedsApproval: false));
        });
        routes.MapPost("/api/admin/setting-changes", async (SaveBody body, ChangeService changes, CancellationToken ct) =>
        {
            var saved = await changes.SaveAsync(body.PreviewToken ?? throw new DomainException(ErrorCode.NotValid), body.Reason ?? "", body.OutOfRange, ct);
            return TypedResults.Created((string?)null, Answer(saved));
        }).OnlyOnce();
        routes.MapPost("/api/admin/setting-changes/{id}/cancel", async (RecordId id, int? tenantId, ReasonBody body, ChangeService changes, CancellationToken ct) =>
            TypedResults.Ok(Answer(await changes.CancelAsync(id, tenantId, body.Reason ?? "", ct))));
    }

    private static SavedAnswerRow Answer(SavedChange saved) => new(saved.Id, saved.State, saved.EffectiveFrom);

    private static ChangeInput Read(ChangeBody body) => new(
        [
            .. (body.Items ?? []).Select(i => i is { Op: { } op, Key: { } key, Level: { } level }
                ? new ChangeItem(op, key, level)
                {
                    ScopeId = i.ScopeId, RecordType = i.RecordType, Value = i.Value, OptionId = i.Option?.Id,
                    Policy = i.Policy is { } policy
                        ? new PolicyInput(policy.Range is { } r ? new ValueRange { Min = r.Min, Max = r.Max, AllowUnlimited = r.AllowUnlimited, Choices = r.Choices } : null)
                        : null,
                }
                : throw new DomainException(ErrorCode.NotValid)),
        ],
        Tenant(body.TenantIds), body.EffectiveFrom?.UtcDateTime);

    /// <summary>One company at a time until the batches come (T234): the same change for many is refused, and never done for the first one only.</summary>
    private static int? Tenant(IReadOnlyList<string>? ids) => ids switch
    {
        null or [] => null,
        [var only] when int.TryParse(only, NumberStyles.None, CultureInfo.InvariantCulture, out var tenant) => tenant,
        _ => throw new DomainException(ErrorCode.NotValid)
        {
            FieldTexts = new Dictionary<string, Text2> { ["tenantIds"] = new("اختار شركة واحدة", "Choose one company") },
        },
    };
}
