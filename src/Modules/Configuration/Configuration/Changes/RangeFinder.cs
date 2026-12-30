using System.Text.Json;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;

namespace Erp.Configuration.Changes;

/// <param name="TenantId">The company.</param>
/// <param name="Slot">Where the value is: the company, a legal entity or a branch.</param>
/// <param name="Row">The value.</param>
/// <param name="Fault">What is wrong with it.</param>
/// <param name="Nearest">The nearest value that is allowed at the start of the change, if one is near.</param>
/// <param name="IsPlanned">It starts after the change does.</param>
internal sealed record Outside(int TenantId, Slot Slot, TimedValue Row, ValueFault Fault, JsonElement? Nearest, bool IsPlanned);

/// <summary>
/// Finds the values that a change leaves outside the range of their place (FR-040): now, and on each later date on which a
/// value or a range starts. What was outside before the change is not its fault.
/// </summary>
internal static class RangeFinder
{
    /// <summary>A value above the companies: the default, the platform, the market, a business type or a contract. Nothing here can fix it alone.</summary>
    public static (string Key, ValueFault Fault)? Above(Situation before, Situation after, IEnumerable<string> keys, DateTime from)
    {
        if (ReferenceEquals(before.Platform, after.Platform))
        {
            return null;
        }

        // Companies of one market with no contract and no business type see the same thing.
        var places = after.Companies
            .Select(c => c.Facts.TenantId is { } t && Enum.GetValues<SettingSets.Data.SetKind>().Any(k => after.Platform.CompanySets.ContainsKey((t, k))) ? c.Facts : c.Facts with { TenantId = null })
            .Distinct().ToList();
        foreach (var key in keys.Where(k => HasRange(after, k)))
        {
            foreach (var facts in places)
            {
                var (old, now) = (new Resolver(before.Platform, CompanySettings.Empty, facts), new Resolver(after.Platform, CompanySettings.Empty, facts));
                foreach (var date in Dates(after, key, facts, from).Concat(SettingsSnapshot.Starts(after.Platform, CompanySettings.Empty, facts).Where(d => d > from)))
                {
                    if (Check(after, key, facts, now.Find(key, SettingPlace.Platform, date).Value, date) is { } fault
                        && Check(before, key, facts, old.Find(key, SettingPlace.Platform, date).Value, date) is null)
                    {
                        return (key, fault);
                    }
                }
            }
        }

        return null;
    }

    public static IReadOnlyList<Outside> OfCompanies(Situation before, Situation after, IEnumerable<string> keys, DateTime from)
    {
        var found = new List<Outside>();
        foreach (var key in keys.Where(k => HasRange(after, k)))
        {
            for (var i = 0; i < after.Companies.Count; i++)
            {
                var (company, was) = (after.Companies[i], before.Companies[i]);
                var slots = company.Own.Values.All.Where(v => v.Slot.Name == key).GroupBy(v => v.Slot).ToList();
                if (slots.Count == 0)
                {
                    continue;
                }

                var ranges = Dates(after, key, company.Facts, from).ToList();
                foreach (var slot in slots)
                {
                    foreach (var date in ranges.Concat(slot.Select(r => r.Row.From).Where(d => d > from)).Distinct().Order())
                    {
                        if (company.Own.Values.InForce(slot.Key, date) is not { Value: { } value, IsRangeException: false } row || found.Any(f => f.Row.Id == row.Id)
                            || Check(after, key, company.Facts, value, date) is not { } fault)
                        {
                            continue;
                        }

                        var isOld = was.Own.Values.InForce(slot.Key, date)?.Id == row.Id && Check(before, key, company.Facts, value, date) is not null;
                        if (!isOld)
                        {
                            found.Add(new Outside(
                                company.Facts.TenantId!.Value, slot.Key, row, fault,
                                ValueRanges.Nearest(after.Platform.Define(key).Kind, after.Platform.RangeAt(key, company.Facts.MarketCode, from), value), row.From > from));
                        }
                    }
                }
            }
        }

        return found;
    }

    private static IEnumerable<DateTime> Dates(Situation after, string key, CompanyFacts facts, DateTime from) =>
    [
        from, .. after.Platform.Policies.After(new Slot(key, SettingLevel.Platform, ""), from).Select(p => p.From),
        .. facts.MarketCode is { } market ? after.Platform.Policies.After(new Slot(key, SettingLevel.Market, market), from).Select(p => p.From) : [],
    ];

    private static bool HasRange(Situation now, string key) =>
        now.Platform.Define(key).Kind is SettingKind.Number or SettingKind.Limit or SettingKind.Amount or SettingKind.Choice or SettingKind.MultiChoice;

    private static ValueFault? Check(Situation now, string key, CompanyFacts facts, JsonElement value, DateTime at)
    {
        var definition = now.Platform.Define(key);
        return ValueCheck.Find(definition.Kind, definition.Shape, now.Platform.RangeAt(key, facts.MarketCode, at), value);
    }
}
