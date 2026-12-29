using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Values;

namespace Erp.Configuration.Changes.Rules;

/// <summary>R-03: a feature is on only while everything that it needs is on (FR-014).</summary>
public sealed class NeededFeaturesAreOn : ISettingRule
{
    public string Code => "R-03";

    public IEnumerable<BrokenRule> Check(RuleQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        var features = question.After.Features.ToDictionary(f => f.Key);
        if (!features.Values.Any(f => f.SwitchKey is { } key && question.Changed.Contains(key)))
        {
            yield break;
        }

        foreach (var feature in features.Values.Where(f => f.IsOn))
        {
            foreach (var need in feature.Needs.Where(n => !features[n].IsOn))
            {
                var (name, other) = (NameOf(question.After, feature), NameOf(question.After, features[need]));
                yield return new BrokenRule(
                    SettingErrors.NeedsOtherFeature,
                    new($"«{name.Ar}» محتاجة «{other.Ar}» تكون شغالة", $"“{name.En}” needs “{other.En}” to be on"),
                    new($"شغّل «{other.Ar}» الأول، أو اقفل «{name.Ar}» معاها", $"Turn on “{other.En}” first, or turn off “{name.En}” with it"));
            }
        }
    }

    /// <summary>A part without a switch has no name in the catalogue.</summary>
    private static Text2 NameOf(ISettingsView view, FeatureNow feature) => feature.SwitchKey is { } key ? view.NameOf(key) : new Text2(feature.Key, feature.Key);
}

/// <summary>R-04: a list that must have an item keeps at least one that is on (FR-063).</summary>
public sealed class OneItemStaysOn : ISettingRule
{
    public string Code => "R-04";

    public IEnumerable<BrokenRule> Check(RuleQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        foreach (var list in question.After.Lists.Where(l => l.MustHaveActive && question.Changed.Contains(l.Key)))
        {
            if (question.After.AllOptions(list.Key).All(o => o.Status != OptionStatus.On))
            {
                var name = question.After.NameOf(list.Key);
                yield return new BrokenRule(
                    SettingErrors.LastActiveItem,
                    new($"ده آخر اختيار شغال في «{name.Ar}»", $"This is the last item that is on in “{name.En}”"),
                    new("شغّل اختيار تاني الأول", "Turn on another item first"));
            }
        }
    }
}

/// <summary>R-05: an item is turned on only when its needed fields are filled (FR-062).</summary>
public sealed class ItemIsComplete : ISettingRule
{
    public string Code => "R-05";

    public IEnumerable<BrokenRule> Check(RuleQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        foreach (var list in question.After.Lists.Where(l => question.Changed.Contains(l.Key)))
        {
            // A release can add a needed field to a list. The items that were on before it stay as they are.
            var wasOn = question.Before.AllOptions(list.Key).Where(o => o.Status == OptionStatus.On).Select(o => o.Id).ToHashSet();
            foreach (var item in question.After.AllOptions(list.Key).Where(o => o.Status == OptionStatus.On && o.Missing.Count > 0 && !wasOn.Contains(o.Id)))
            {
                var fields = item.Missing.Select(m => list.FieldNames.GetValueOrDefault(m) ?? new Text2(m, m)).ToList();
                yield return new BrokenRule(
                    SettingErrors.ItemIncomplete,
                    new($"«{item.Name.Ar}» ناقصه: {string.Join("، ", fields.Select(f => f.Ar))}", $"“{item.Name.En}” has no: {string.Join(", ", fields.Select(f => f.En))}"),
                    new("كمّل البيانات دي وبعدين شغّله", "Fill these in, then turn it on"));
            }
        }
    }
}

/// <summary>
/// R-06: some settings can grow and never shrink, such as the time to keep the audit log (ST-121). It compares each start with
/// what was in force just before it, so a planned smaller value is found, and cancelling a planned bigger one is allowed.
/// </summary>
public sealed class NeverShrinks : ISettingRule
{
    public string Code => "R-06";

    public IEnumerable<BrokenRule> Check(RuleQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        foreach (var key in question.Changed.Where(question.After.OnlyGrows))
        {
            var setting = new SettingKey<Limit>(key);
            var (was, next) = (question.Earlier.Get(setting), question.After.Get(setting));
            if (!next.IsUnlimited && (was.IsUnlimited || next.Most < was.Most))
            {
                var name = question.After.NameOf(key);
                yield return new BrokenRule(
                    SettingErrors.RuleBroken,
                    new($"«{name.Ar}» تزيد وما تقلّش", $"“{name.En}” can grow and never shrink"),
                    new("اختار قيمة أكبر من الحالية", "Choose a value above the one in force"));
            }
        }
    }
}
