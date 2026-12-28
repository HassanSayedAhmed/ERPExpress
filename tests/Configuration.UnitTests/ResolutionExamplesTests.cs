using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using static Erp.Configuration.UnitTests.Given;

namespace Erp.Configuration.UnitTests;

/// <summary>T204: the examples E1 to E10 of settings-resolution §2, each one as it is written there.</summary>
public sealed class ResolutionExamplesTests
{
    private static readonly DateTime Now = Start.AddDays(14);

    [Fact]
    public void E1_the_company_wins_over_the_market() =>
        Expect(new Given().Attempts().Value(SettingLevel.Market, "attempts", 3).Value(SettingLevel.Company, "attempts", 5), "attempts", "5", SettingLevel.Company);

    [Fact]
    public void E2_inherit_goes_back_to_the_market() => Expect(
        new Given().Attempts().Value(SettingLevel.Market, "attempts", 3).Value(SettingLevel.Company, "attempts", 5).Value(SettingLevel.Company, "attempts", null, from: Start.AddDays(1)),
        "attempts", "3", SettingLevel.Market);

    [Fact]
    public void E3_a_locked_market_wins_and_the_value_of_the_company_stays_saved()
    {
        var given = new Given().Attempts().Value(SettingLevel.Market, "attempts", 3, locked: true).Value(SettingLevel.Company, "attempts", 5);
        Expect(given, "attempts", "3", SettingLevel.Market, lockedBy: SettingLevel.Market);
        var company = Assert.Single(given.Snapshot(Now).Explain("attempts", Here, Now).Levels, l => l.Level == SettingLevel.Company);
        Assert.Equal(("5", false), (company.Value!.Value.GetRawText(), company.InForce));
    }

    [Fact]
    public void E4_the_higher_of_two_locks_wins() => Expect(
        new Given().Attempts().Value(SettingLevel.Market, "attempts", 3, locked: true).Value(SettingLevel.Profile, "attempts", 4, locked: true),
        "attempts", "3", SettingLevel.Market, lockedBy: SettingLevel.Market);

    [Fact]
    public void E5_without_a_limit_is_a_real_value()
    {
        var given = new Given().Attempts().Value(SettingLevel.Market, "attempts", 3).Value(SettingLevel.Company, "attempts", Limit.Unlimited);
        Expect(given, "attempts", "\"unlimited\"", SettingLevel.Company);
        var limit = SettingJson.Read<Limit>(given.Snapshot(Now).Find("attempts", Here).Value);
        Assert.True(limit.IsUnlimited && limit.Allows(1_000_000));
    }

    [Fact]
    public void E6_nothing_is_set_so_it_is_the_default() => Expect(new Given().Attempts(), "attempts", "3", SettingLevel.Default);

    [Fact]
    public void E7_a_planned_value_waits_for_its_time_and_shows_as_planned()
    {
        var newYear = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var given = new Given().Attempts().Value(SettingLevel.Market, "attempts", 3).Value(SettingLevel.Company, "attempts", 5, from: newYear);
        var lastDay = newYear.AddDays(-1);
        Expect(given, "attempts", "3", SettingLevel.Market, at: lastDay);
        var snapshot = given.Snapshot(lastDay);
        var planned = Assert.Single(snapshot.Explain("attempts", Here, lastDay).Levels.Single(l => l.Level == SettingLevel.Company).Planned);
        Assert.Equal(("5", newYear), (planned.Value!.Value.GetRawText(), planned.From));
        // The snapshot knows when it stops being right. A new one from the same rows has the new value.
        Assert.Equal(newYear, snapshot.ValidUntil);
        Assert.False(snapshot.IsRightAt(newYear));
        Expect(given, "attempts", "5", SettingLevel.Company, at: newYear);
    }

    [Fact]
    public void E8_a_product_has_its_own_value()
    {
        var given = new Given().Tracking().Value(SettingLevel.Company, "tracking", "none").Value(SettingLevel.Record, "tracking", "serial");
        ExpectForProduct(given, "\"serial\"", SettingLevel.Record);
        Expect(given, "tracking", "\"none\"", SettingLevel.Company);
    }

    [Fact]
    public void E9_a_locked_company_wins_over_its_product() => ExpectForProduct(
        new Given().Tracking().Value(SettingLevel.Company, "tracking", "none", locked: true).Value(SettingLevel.Record, "tracking", "serial"),
        "\"none\"", SettingLevel.Company);

    [Fact]
    public void E10_an_old_order_keeps_the_value_of_its_day()
    {
        var given = new Given().Attempts()
            .Value(SettingLevel.Company, "attempts", 5, from: new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc))
            .Value(SettingLevel.Company, "attempts", 2, from: new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc));
        var configAt = new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Utc);
        Assert.Equal("5", given.Snapshot(Now).FindAt("attempts", Here, configAt).Value.GetRawText());
        Expect(given, "attempts", "2", SettingLevel.Company);
    }

    [Fact]
    public void For_the_same_start_the_later_row_wins() => Expect(
        new Given().Attempts().Value(SettingLevel.Company, "attempts", 5).Value(SettingLevel.Company, "attempts", 6), "attempts", "6", SettingLevel.Company);

    [Fact]
    public void A_level_that_the_key_does_not_allow_is_not_read()
    {
        // From the market to the company, so not the platform and not the branch. The legal entity needs its own word.
        var given = new Given().Attempts().Value(SettingLevel.Platform, "attempts", 9).Value(SettingLevel.Branch, "attempts", 8);
        var inBranch = given.Snapshot(Now).Find("attempts", Here with { BranchId = Branch });
        Assert.Equal(("3", SettingLevel.Default), (inBranch.Value.GetRawText(), inBranch.Source));
        var toBranch = new Definition("x", SettingKind.Number, Json(1), SettingLevel.Platform, SettingLevel.Branch);
        Assert.False(toBranch.Allows(SettingLevel.LegalEntity));
        Assert.True((toBranch with { AllowsLegalEntity = true }).Allows(SettingLevel.LegalEntity));
    }

    [Fact]
    public void An_unknown_key_is_a_fault_and_never_a_silent_default() =>
        Assert.Throws<KeyNotFoundException>(() => new Given().Attempts().Snapshot(Now).Find("attemps", Here));

    private static void Expect(Given given, string key, string value, SettingLevel source, SettingLevel? lockedBy = null, DateTime? at = null)
    {
        var found = given.Snapshot(at ?? Now).Find(key, Here);
        Assert.Equal((value, source, lockedBy), (found.Value.GetRawText(), found.Source, found.LockedBy));
    }

    private static void ExpectForProduct(Given given, string value, SettingLevel source)
    {
        var found = given.Snapshot(Now).FindAt("tracking", OnProduct, Now, given.OfProduct);
        Assert.Equal((value, source), (found.Value.GetRawText(), found.Source));
    }
}
