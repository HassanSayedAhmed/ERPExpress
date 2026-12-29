using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Contracts.Manifest;

/// <summary>
/// The questions of module-manifest §2 that a module with settings must answer. Each answer comes within 2 seconds. A module
/// that is late or fails stops the save: its silence is never read as "no effect".
/// A question is about many companies at once, so a module answers it with one named query and not one query for each company.
/// The rules are separate: <see cref="ISettingRule"/>. The items of a package are in <c>IConfigItemType</c> of 002.
/// </summary>
public interface IModuleAnswers
{
    /// <summary>The code of the module in its manifest.</summary>
    string Module { get; }

    /// <summary>What a change of these keys touches in these companies (FR-050).</summary>
    Task<Impact> ImpactAsync(ImpactQuestion question, CancellationToken ct);

    /// <summary>Work that is still open in a feature, before it closes (FR-014).</summary>
    Task<IReadOnlyList<OpenWork>> OpenWorkAsync(string feature, IReadOnlyCollection<int> tenantIds, CancellationToken ct);

    /// <summary>How many records use an item of a list, before it is archived.</summary>
    Task<int> OptionUseAsync(string listKey, RecordId optionId, CancellationToken ct);
}

public sealed record ImpactQuestion(IReadOnlyCollection<string> Keys, IReadOnlyCollection<int> TenantIds);

/// <param name="OrdersInProgress">Open orders that the change touches.</param>
/// <param name="Users">People who work with it.</param>
/// <param name="Stops">What stops, by name.</param>
public sealed record Impact(int OrdersInProgress, int Users, IReadOnlyList<StoppedPart> Stops)
{
    public static readonly Impact None = new(0, 0, []);
}

public sealed record StoppedPart(string Kind, Text2 Name, int Count);

/// <summary>Money work stops the closing until it is settled. Other work is shown only.</summary>
public sealed record OpenWork(int TenantId, string Kind, Text2 Name, int Count, string Link, bool IsMoney);

/// <summary>
/// A pair of settings that may not be together (C-11). It looks at the result for one company at one time, so it does not
/// matter which side changed, at which level, or when it starts. A module adds its own rules as services.
/// </summary>
public interface ISettingRule
{
    /// <summary>For example R-01.</summary>
    string Code { get; }

    /// <summary>Gives nothing while its settings are not loaded, and nothing for a change that does not touch them.</summary>
    IEnumerable<BrokenRule> Check(RuleQuestion question);
}

/// <summary>
/// One company, or one of its legal entities or branches, at one time. The values of single records, such as products, are not
/// here: a rule is about the settings that a company works with.
/// </summary>
/// <param name="Before">At this time without the change.</param>
/// <param name="Earlier">Just before this time, with the change. For a rule about what follows what.</param>
/// <param name="After">At this time with the change.</param>
/// <param name="Changed">The keys of the settings and lists that the change touches.</param>
public sealed record RuleQuestion(ISettingsView Before, ISettingsView Earlier, ISettingsView After, IReadOnlySet<string> Changed);

/// <param name="Refusal">The code that the API gives.</param>
/// <param name="Message">What is wrong.</param>
/// <param name="HowToFix">What to do first.</param>
public sealed record BrokenRule(Kernel.Errors.ErrorCode Refusal, Text2 Message, Text2 HowToFix);
