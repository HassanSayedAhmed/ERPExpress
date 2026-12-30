using System.Text.Json;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Changes;

/// <summary>What an item of a change does. Later phases add the other ones of settings-api.yaml "ChangeItem".</summary>
public enum ChangeOp
{
    SetValue,

    /// <summary>«ارجع للموروث»: the level has no value any more, and no lock.</summary>
    Inherit,

    /// <summary>«قفل»: the levels under it only read. With a value, both start together.</summary>
    Lock,

    Unlock,

    /// <summary>A narrower range for the platform or for a market. Who may change a setting comes with T267.</summary>
    SetPolicy,

    OptionOn,
    OptionOff,
}

/// <summary>One item of a change, as a person asks for it.</summary>
public sealed record ChangeItem(ChangeOp Op, string Key, SettingLevel Level)
{
    /// <summary>The market code, or the id of the legal entity, the branch or the record. Not needed for the platform and for a company.</summary>
    public string? ScopeId { get; init; }

    /// <summary>For the level "record": product, warehouse ...</summary>
    public string? RecordType { get; init; }

    public JsonElement? Value { get; init; }

    /// <summary>For an item of a list.</summary>
    public RecordId? OptionId { get; init; }

    /// <summary>For <see cref="ChangeOp.SetPolicy"/>.</summary>
    public PolicyInput? Policy { get; init; }

    public static ChangeItem Set<T>(SettingKey<T> key, SettingLevel level, T value) =>
        new(ChangeOp.SetValue, (key ?? throw new ArgumentNullException(nameof(key))).Key, level) { Value = SettingJson.Write(value) };
}

/// <param name="Range">Inside the range of the setting. Null: the place goes back to the range above it.</param>
public sealed record PolicyInput(ValueRange? Range = null);

/// <summary>What happens to the values of companies that a new range leaves outside (FR-040).</summary>
public enum OutOfRangeChoice
{
    /// <summary>The nearest value that is allowed. A choice that is not allowed any more goes back to the inherited one.</summary>
    Fix,

    /// <summary>They stay, and are marked.</summary>
    KeepAsException,
}

/// <param name="Items">They start together.</param>
/// <param name="TenantId">For the levels from the company down. Null for the platform and for a market.</param>
/// <param name="EffectiveFrom">Null: now.</param>
public sealed record ChangeInput(IReadOnlyList<ChangeItem> Items, int? TenantId = null, DateTime? EffectiveFrom = null);

/// <summary>One item as the change keeps it, for the log and to restore it later.</summary>
/// <param name="Op">What it did.</param>
/// <param name="Key">The setting or the list.</param>
/// <param name="Level">Where.</param>
/// <param name="ScopeId">Which market, company or branch.</param>
/// <param name="RecordType">For the level "record".</param>
/// <param name="OptionId">The item of the list.</param>
/// <param name="Old">What was in force at this place before.</param>
/// <param name="OldFrom">The level that <paramref name="Old"/> came from.</param>
/// <param name="New">What the level says from now on. Null: it says nothing. For a range, both are the range of the place.</param>
public sealed record ChangedItem(
    ChangeOp Op, string Key, SettingLevel Level, string ScopeId, string? RecordType = null, RecordId? OptionId = null, JsonElement? Old = null,
    SettingLevel? OldFrom = null, JsonElement? New = null);

/// <summary>What the person sees before the save (FR-050, C-12).</summary>
public sealed record ChangePreview
{
    /// <summary>The save needs it. It stops working when somebody changes one of these settings.</summary>
    public required string PreviewToken { get; init; }

    /// <summary>False while a rule is broken.</summary>
    public bool CanSave => BrokenRules.Count == 0;

    /// <summary>Companies whose value in force changes. A company with its own value is not one of them.</summary>
    public required int Companies { get; init; }

    public required int OrdersInProgress { get; init; }
    public required int Users { get; init; }
    public required IReadOnlyList<StoppedNow> Stops { get; init; }
    public required IReadOnlyList<ChangedItem> Differences { get; init; }

    /// <summary>What each place gets, and from which level. After «ارجع للموروث» this is the value above it.</summary>
    public required IReadOnlyList<ValueAfter> After { get; init; }

    /// <summary>Companies with a value that the new range does not allow. The save needs a choice for them.</summary>
    public required IReadOnlyList<OutOfRangeNow> OutOfRange { get; init; }
    public required IReadOnlyList<BrokenNow> BrokenRules { get; init; }
}

public sealed record ValueAfter(string Key, SettingLevel Level, string ScopeId, JsonElement Value, SettingLevel Source);

/// <param name="TenantId">The company.</param>
/// <param name="Name">Its name.</param>
/// <param name="Key">The setting.</param>
/// <param name="Level">The company itself, or a legal entity or a branch of it.</param>
/// <param name="ScopeId">Which one.</param>
/// <param name="Value">What it has.</param>
/// <param name="Nearest">What a fix gives it. Null: the inherited value.</param>
public sealed record OutOfRangeNow(int TenantId, Text2 Name, string Key, SettingLevel Level, string ScopeId, JsonElement Value, JsonElement? Nearest);

public sealed record StoppedNow(string Kind, Text2 Name, int Count);

/// <summary>A pair of settings that the change would break, for which companies, and from which date.</summary>
public sealed record BrokenNow(string Rule, Kernel.Errors.ErrorCode Refusal, Text2 Message, Text2 HowToFix, IReadOnlyList<int> TenantIds, DateTime OnDate);

public sealed record SavedChange(RecordId Id, ChangeState State, DateTime EffectiveFrom);
