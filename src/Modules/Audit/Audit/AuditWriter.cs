using System.Globalization;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using Erp.Audit.Data;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Erp.Audit;

/// <summary>
/// Writes audit lines in the transaction of the change (T-13). If a line fails, the change fails.
/// The contexts are made when they are needed: a sign-in has no company, so it can open the platform log only.
/// </summary>
public sealed class AuditWriter(Func<AuditContext> openCompany, Func<PlatformAuditContext> openPlatform, CallContext call, IClock clock, IRecordIdMaker ids)
    : IChangeRecorder, IAuditLog
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Columns that the base fills on every row. They repeat what the line itself says.</summary>
    private static readonly HashSet<string> BaseColumns =
        [nameof(Row.CreatedAt), nameof(Row.CreatedBy), nameof(Row.ChangedAt), nameof(Row.ChangedBy), nameof(Row.RowVersion), nameof(ICompanyRow.TenantId)];

    private AuditContext Company => openCompany();

    private PlatformAuditContext Platform => openPlatform();

    public async Task RecordAsync(StoreContext context, IReadOnlyList<EntityEntry> changes, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(changes);
        var isCompany = context is CompanyContext;
        var any = false;
        foreach (var change in changes)
        {
            if (change.Metadata.ClrType.GetCustomAttribute<AuditedAttribute>() is { } mark && Add(change, mark, isCompany))
            {
                any = true;
            }
        }

        if (any)
        {
            await SaveAsync(isCompany, ct);
        }
    }

    public async Task LogAsync(
        AuditStore store, string action, string recordKind, RecordId? recordId, string? label = null, string? reason = null, CancellationToken ct = default)
    {
        var isCompany = store == AuditStore.Company;
        Add(isCompany, Line(action, recordKind, recordId, label, changes: null, reason ?? call.Reason, row: null));
        await SaveAsync(isCompany, ct);
    }

    private bool Add(EntityEntry change, AuditedAttribute mark, bool isCompany)
    {
        var recordId = KeyId(change);
        var fields = new Dictionary<string, object?>();
        if (recordId is null)
        {
            // A link between two records has no id of its own, so the line names both.
            foreach (var key in change.Properties.Where(p => p.Metadata.IsPrimaryKey() && !(isCompany && p.Metadata.Name == nameof(ICompanyRow.TenantId))))
            {
                fields[key.Metadata.Name] = new { key = key.CurrentValue };
            }
        }

        var keys = fields.Count;
        var histories = new List<(RecordId Id, string Field, string? Old, string? New)>();
        foreach (var property in change.Properties.Where(p => IsShown(p, change.State)))
        {
            var (before, after) = (change.State == EntityState.Added ? null : property.OriginalValue, change.State == EntityState.Deleted ? null : property.CurrentValue);
            if (property.Metadata.IsSecret())
            {
                fields[property.Metadata.Name] = new { changed = true };
            }
            else if (property.Metadata.IsPersonal())
            {
                var history = ids.Next();
                histories.Add((history, property.Metadata.Name, Text(before), Text(after)));
                fields[property.Metadata.Name] = new { history };
            }
            else
            {
                fields[property.Metadata.Name] = new { before = Plain(before), after = Plain(after) };
            }
        }

        if (change.State == EntityState.Modified && fields.Count == keys)
        {
            return false;
        }

        var action = change.State switch { EntityState.Added => "create", EntityState.Deleted => "delete", _ => "change" };
        var label = mark.Label is null ? null : Text(change.Property(mark.Label).CurrentValue);
        var line = Line(action, mark.RecordKind, recordId, label, JsonSerializer.Serialize(fields, Json), call.Reason, change.Entity as IScopedRow);
        Add(isCompany, line);
        foreach (var (id, field, old, @new) in histories)
        {
            var record = recordId ?? throw new InvalidOperationException($"{change.Metadata.ClrType.Name} has a personal field and no single id.");
            if (isCompany)
            {
                Company.History.Add(new RecordHistory { Id = id, RecordKind = mark.RecordKind, RecordId = record, AuditEntryId = line.Id, Field = field, OldValue = old, NewValue = @new });
            }
            else
            {
                Platform.History.Add(new PlatformRecordHistory { Id = id, RecordKind = mark.RecordKind, RecordId = record, AuditEntryId = line.Id, Field = field, OldValue = old, NewValue = @new });
            }
        }

        return true;
    }

    private static bool IsShown(PropertyEntry property, EntityState state) =>
        !BaseColumns.Contains(property.Metadata.Name)
        && !property.Metadata.IsPrimaryKey()
        && !property.Metadata.IsNotAudited()
        && state switch
        {
            EntityState.Added => property.CurrentValue is not null,
            EntityState.Deleted => property.OriginalValue is not null,
            _ => property.IsModified && !Equals(property.OriginalValue, property.CurrentValue),
        };

    /// <summary>The id of the record, without the company column. Null for a link table with two ids.</summary>
    private static RecordId? KeyId(EntityEntry change)
    {
        var keys = change.Metadata.FindPrimaryKey()!.Properties
            .Where(p => change.Entity is not ICompanyRow || p.Name != nameof(ICompanyRow.TenantId)).ToList();
        return keys is [var only] && change.Property(only.Name).CurrentValue is RecordId id ? id
            : keys is [var number] && change.Property(number.Name).CurrentValue is int small ? new RecordId(small)
            : null;
    }

    private AuditLine Line(string action, string recordKind, RecordId? recordId, string? label, string? changes, string? reason, IScopedRow? row) => new(
        ids.Next(), clock.UtcNow, call.Person?.UserId, call.ActorKind, call.GrantId, action, recordKind, recordId, label, changes,
        ReasonCheck.Checked(reason), call.Ip, call.RequestId, row?.LegalEntityId, row?.BranchId);

    private void Add(bool isCompany, AuditLine line)
    {
        if (isCompany)
        {
            Company.Entries.Add(new AuditEntry
            {
                Id = line.Id, At = line.At, ActorId = line.ActorId, ActorKind = line.ActorKind, AccessGrantId = line.AccessGrantId,
                Action = line.Action, RecordKind = line.RecordKind, RecordId = line.RecordId, RecordLabel = line.RecordLabel,
                Changes = line.Changes, Reason = line.Reason, Ip = line.Ip, RequestId = line.RequestId,
                LegalEntityId = line.LegalEntityId, BranchId = line.BranchId,
            });
        }
        else
        {
            Platform.Entries.Add(new PlatformAuditEntry
            {
                Id = line.Id, At = line.At, ActorId = line.ActorId, ActorKind = line.ActorKind, AccessGrantId = line.AccessGrantId,
                Action = line.Action, RecordKind = line.RecordKind, RecordId = line.RecordId, RecordLabel = line.RecordLabel,
                Changes = line.Changes, Reason = line.Reason, Ip = line.Ip, RequestId = line.RequestId,
            });
        }
    }

    private Task<int> SaveAsync(bool isCompany, CancellationToken ct) => isCompany ? Company.SaveChangesAsync(ct) : Platform.SaveChangesAsync(ct);

    private static object? Plain(object? value) => value is Enum e ? e.ToString() : value;

    private static string? Text(object? value) => value is null ? null : Convert.ToString(value, CultureInfo.InvariantCulture);
}
