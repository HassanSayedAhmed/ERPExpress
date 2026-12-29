using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Ids;

namespace Erp.Configuration.Changes;

/// <param name="Reached">Companies whose value in force changes when the change starts.</param>
/// <param name="BrokenRules">Now and on each later date that has a planned change.</param>
internal sealed record Effect(IReadOnlyList<int> Reached, IReadOnlyList<BrokenNow> BrokenRules);

/// <summary>
/// Looks at the result, company by company (C-11): the company, each of its legal entities and branches with values of their
/// own, at the start of the change and at each later start. So it does not matter which side of a pair changed, or where.
/// </summary>
internal static class EffectFinder
{
    public static Effect Find(Situation before, Situation after, IReadOnlySet<string> changed, DateTime from, IReadOnlyCollection<ISettingRule> rules)
    {
        var reached = new List<int>();
        var broken = new List<(string Rule, BrokenRule Fault, int? TenantId, DateTime On)>();
        for (var i = 0; i < after.Companies.Count; i++)
        {
            var (old, now) = (before.Companies[i], after.Companies[i]);
            var later = SettingsSnapshot.Starts(after.Platform, now.Own, now.Facts).Where(d => d > from).Order();
            DateTime[] dates = [from, .. later];
            var isReached = false;
            foreach (var place in Places(now))
            {
                SettingsView View(Situation s, CompanyNow c, DateTime at) => new(s.Platform, c.Own, c.Facts, place, at);
                var isTouched = false;
                foreach (var date in dates)
                {
                    var (without, with) = (View(before, old, date), View(after, now, date));
                    isTouched |= changed.Any(k => Differs(without, with, k));
                    if (!isTouched)
                    {
                        continue;
                    }

                    isReached |= date == from;
                    var question = new RuleQuestion(without, View(after, now, date.AddTicks(-1)), with, changed);
                    broken.AddRange(rules.SelectMany(r => r.Check(question).Select(f => (r.Code, f, now.Facts.TenantId, date))));
                }
            }

            if (isReached && now.Facts.TenantId is { } tenant)
            {
                reached.Add(tenant);
            }
        }

        return new Effect(
            reached,
            [
                .. broken.GroupBy(b => (b.Rule, b.Fault.Message.Ar)).Select(g => new BrokenNow(
                    g.Key.Rule, g.First().Fault.Refusal, g.First().Fault.Message, g.First().Fault.HowToFix,
                    [.. g.Select(b => b.TenantId).OfType<int>().Distinct()], g.Min(b => b.On))),
            ]);
    }

    private static IEnumerable<SettingPlace> Places(CompanyNow company)
    {
        yield return SettingPlace.Platform;
        var own = company.Own.Values.All.Select(v => v.Slot).Concat(company.Own.ItemStates.All.Select(s => s.Slot))
            .Where(s => s.Level is SettingLevel.LegalEntity or SettingLevel.Branch).Select(s => (s.Level, s.ScopeId)).Distinct();
        foreach (var (level, scope) in own)
        {
            var id = RecordId.Parse(scope, null);
            yield return level == SettingLevel.Branch ? new SettingPlace { BranchId = id } : new SettingPlace { LegalEntityId = id };
        }
    }

    private static bool Differs(SettingsView before, SettingsView after, string key) =>
        after.Platform.Define(key).Kind == SettingKind.List
            ? !before.AllOptions(key).Select(o => (o.Id, o.Status, o.Name)).SequenceEqual(after.AllOptions(key).Select(o => (o.Id, o.Status, o.Name)))
            : !JsonElement.DeepEquals(before.Raw(key).Value, after.Raw(key).Value);
}
