using Erp.Configuration.Changes;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Errors;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using static Erp.Configuration.IntegrationTests.Asking;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T225: a setting is changed at every level, and the admin always sees which value is in force and why (US3).</summary>
public sealed class ValueSourceTests(TestDatabase db)
{
    private Person Admin => new(db);

    [Fact]
    public async Task The_source_is_right_at_five_levels_and_follows_when_each_one_goes_back()
    {
        var company = await db.AddCompanyAsync("five-levels", "s1");
        var place = AskedPlace.Company(company);
        async Task SeesAsync(int value, SettingLevel source)
        {
            var found = await db.ExplainAsync(SampleSettings.MaxNotes, place);
            Assert.Equal(($"{value}", source), (found.Value.GetRawText(), found.Source));
            Assert.Equal(source, Assert.Single(found.Levels, l => l.InForce).Level);
            Assert.Equal(new Limit(value), await db.ValueAsync("five-levels", SampleSettings.MaxNotes));
        }

        await SeesAsync(5, SettingLevel.Default);
        try
        {
            await Admin.SetAsync(SampleSettings.MaxNotes, SettingLevel.Platform, new Limit(11));
            await SeesAsync(11, SettingLevel.Platform);
            await Admin.SetAsync(SampleSettings.MaxNotes, SettingLevel.Market, new Limit(12), scopeId: "s1");
            await SeesAsync(12, SettingLevel.Market);
            await db.PutOnAsync(company, SetKind.BusinessType, SampleSettings.MaxNotes, new Limit(13));
            await SeesAsync(13, SettingLevel.BusinessType);
            await db.PutOnAsync(company, SetKind.Profile, SampleSettings.MaxNotes, new Limit(14));
            await SeesAsync(14, SettingLevel.Profile);
            await Admin.SetAsync(SampleSettings.MaxNotes, SettingLevel.Company, new Limit(15), company);
            await SeesAsync(15, SettingLevel.Company);

            var levels = (await db.ExplainAsync(SampleSettings.MaxNotes, place)).Levels;
            Assert.Equal(["5", "11", "12", "13", "14", "15"], levels.Select(l => l.Value.Raw()));
            Assert.Equal(("توزيع وجملة", "five-levels"), (levels[4].ScopeName!.Ar, levels[5].ScopeName!.Ar));

            // One level goes back, and then the next one.
            await Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxNotes, SettingLevel.Company, company);
            await SeesAsync(14, SettingLevel.Profile);
            await db.PutOnAsync<Limit?>(company, SetKind.Profile, new SettingKey<Limit?>(SampleSettings.MaxNotes.Key), null);
            await SeesAsync(13, SettingLevel.BusinessType);
            await db.PutOnAsync<Limit?>(company, SetKind.BusinessType, new SettingKey<Limit?>(SampleSettings.MaxNotes.Key), null);
            await SeesAsync(12, SettingLevel.Market);
            await Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxNotes, SettingLevel.Market, scopeId: "s1");
            await SeesAsync(11, SettingLevel.Platform);
        }
        finally
        {
            await Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxNotes, SettingLevel.Platform);
        }

        await SeesAsync(5, SettingLevel.Default);
    }

    [Fact]
    public async Task Every_level_says_who_set_it_when_and_why_and_the_history_keeps_all_of_it()
    {
        var company = await db.AddCompanyAsync("who-when-why", "s2");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4), scopeId: "s2");
        var before = db.Clock.UtcNow;
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), company);
        await Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxAttempts, SettingLevel.Company, company);
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(6), company);

        var found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company));
        var here = found.Levels.Single(l => l.Level == SettingLevel.Company);
        Assert.Equal(Person.Reason, here.SetBy!.Reason);
        Assert.InRange(here.SetBy.At, before.AddMilliseconds(-1), db.Clock.UtcNow);
        Assert.Equal(
            [("4", "6"), ("5", null), ("4", "5"), ("3", "4")],
            found.History.Select(h => (h.Old?.GetRawText(), h.New?.GetRawText())));
        Assert.Equal([ChangeOp.SetValue, ChangeOp.Inherit, ChangeOp.SetValue, ChangeOp.SetValue], found.History.Select(h => h.Op));
        Assert.Equal(SettingLevel.Market, found.History[^1].Level);
    }

    [Fact]
    public async Task Going_back_needs_a_value_and_the_preview_says_what_comes_in_its_place()
    {
        var company = await db.AddCompanyAsync("goes-back", "s3");
        await RefusedAsync(ErrorCode.NotValid, () => Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxAttempts, SettingLevel.Company, company));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4), scopeId: "s3");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), company);
        var preview = await Admin.PreviewAsync(new ChangeInput([new ChangeItem(ChangeOp.Inherit, SampleSettings.MaxAttempts.Key, SettingLevel.Company)], company));
        var after = Assert.Single(preview.After);
        Assert.Equal(("4", SettingLevel.Market), (after.Value.GetRawText(), after.Source));
        Assert.Equal(1, preview.Companies);
        // Nothing moved yet.
        Assert.Equal(new Limit(5), await db.ValueAsync("goes-back", SampleSettings.MaxAttempts));
    }

    [Fact]
    public async Task A_lock_of_the_market_wins_the_company_only_reads_and_its_value_stays_saved()
    {
        var company = await db.AddCompanyAsync("locked", "s4");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(3), scopeId: "s4");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), company);
        await Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxAttempts, SettingLevel.Market, scopeId: "s4");

        var found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company));
        Assert.Equal(("3", SettingLevel.Market, SettingLevel.Market), (found.Value.GetRawText(), found.Source, found.LockedBy!.Value));
        var own = found.Levels.Single(l => l.Level == SettingLevel.Company);
        Assert.Equal(("5", false), (own.Value.Raw(), own.InForce));
        Assert.False(found.CanChange);

        foreach (var op in new[] { ChangeOp.SetValue, ChangeOp.Inherit, ChangeOp.Lock, ChangeOp.Unlock })
        {
            await RefusedAsync(SettingErrors.LevelLocked, () => Admin.DoAsync(op, SampleSettings.MaxAttempts, SettingLevel.Company, company, value: op == ChangeOp.Inherit ? null : new Limit(6)));
        }

        // A new value at the level of the lock keeps the lock.
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4), scopeId: "s4");
        Assert.Equal(SettingLevel.Market, (await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company))).LockedBy);
        await Admin.DoAsync(ChangeOp.Unlock, SampleSettings.MaxAttempts, SettingLevel.Market, scopeId: "s4");
        Assert.Equal(new Limit(5), await db.ValueAsync("locked", SampleSettings.MaxAttempts));
        await RefusedAsync(ErrorCode.NotValid, () => Admin.DoAsync(ChangeOp.Unlock, SampleSettings.MaxAttempts, SettingLevel.Market, scopeId: "s4"));
    }

    [Fact]
    public async Task The_higher_of_two_locks_wins_and_a_lock_without_a_value_keeps_the_inherited_one()
    {
        var company = await db.AddCompanyAsync("two-locks", "s5");
        await db.PutOnAsync(company, SetKind.Profile, SampleSettings.MaxNotes, new Limit(8), isLocked: true);
        // The market has no value of its own. The lock keeps the one that is in force there, and a new default does not move it.
        await Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxNotes, SettingLevel.Market, scopeId: "s5");
        var found = await db.ExplainAsync(SampleSettings.MaxNotes, AskedPlace.Company(company));
        Assert.Equal(("5", SettingLevel.Market, SettingLevel.Market), (found.Value.GetRawText(), found.Source, found.LockedBy!.Value));

        // The value and the lock can come in one change.
        await Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxNotes, SettingLevel.Market, scopeId: "s5", value: new Limit(9));
        Assert.Equal(new Limit(9), await db.ValueAsync("two-locks", SampleSettings.MaxNotes));
        await RefusedAsync(ErrorCode.NotValid, () => Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxNotes, SettingLevel.Market, scopeId: "s5"));

        // Going back takes the lock away too. Then the one of the profile counts.
        await Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxNotes, SettingLevel.Market, scopeId: "s5");
        found = await db.ExplainAsync(SampleSettings.MaxNotes, AskedPlace.Company(company));
        Assert.Equal(("8", SettingLevel.Profile), (found.Value.GetRawText(), found.LockedBy!.Value));
    }

    [Fact]
    public async Task A_lock_needs_a_level_under_it_and_no_planned_change_that_would_open_it()
    {
        var company = await db.AddCompanyAsync("lock-last", "s6");
        // Nothing is under the company for this setting.
        await RefusedAsync(SettingErrors.LevelNotAllowed, () => Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxAttempts, SettingLevel.Company, company, value: new Limit(4)));
        var planned = await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4), scopeId: "s6", from: In(TimeSpan.FromDays(3)));
        await RefusedAsync(SettingErrors.PlannedChangeFirst, () => Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxAttempts, SettingLevel.Market, scopeId: "s6"));
        await Admin.CancelAsync(planned, null);
        await Admin.DoAsync(ChangeOp.Lock, SampleSettings.MaxAttempts, SettingLevel.Market, scopeId: "s6");
    }

    [Fact]
    public async Task No_limit_is_a_value_like_any_other()
    {
        var company = await db.AddCompanyAsync("no-limit", "s7");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(3), scopeId: "s7");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, Limit.Unlimited, company);
        var found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company));
        Assert.Equal(("\"unlimited\"", SettingLevel.Company), (found.Value.GetRawText(), found.Source));
        Assert.True((await db.ValueAsync("no-limit", SampleSettings.MaxAttempts)).Allows(1_000_000));
    }

    [Fact]
    public async Task A_planned_value_shows_before_its_time_and_never_as_planned_after_it()
    {
        var company = await db.AddCompanyAsync("planned-shows", "s8");
        var from = In(TimeSpan.FromMinutes(5));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), company, from: from);
        var found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company));
        Assert.Equal(("3", from), (found.Value.GetRawText(), found.NextChange!.Value));
        var plan = Assert.Single(found.Levels.Single(l => l.Level == SettingLevel.Company).Planned);
        Assert.Equal(("5", from, Person.Reason), (plan.Value.Raw(), plan.From, plan.SetBy!.Reason));
        Assert.Equal(ChangeState.Scheduled, Assert.Single(found.History).State);

        db.Clock.Add(TimeSpan.FromMinutes(6));
        found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company));
        Assert.Equal("5", found.Value.GetRawText());
        Assert.Null(found.NextChange);
        Assert.Empty(found.Levels.SelectMany(l => l.Planned));
        // The row still says "scheduled". The time decides, and not the row.
        Assert.Equal(ChangeState.Applied, Assert.Single(found.History).State);
    }

    [Fact]
    public async Task A_new_range_lists_the_companies_outside_it_and_the_admin_must_choose()
    {
        var (high, fits) = (await db.AddCompanyAsync("range-high", "s9"), await db.AddCompanyAsync("range-fits", "s9"));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(8), high);
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(4), fits);
        var preview = await Admin.PreviewAsync(Range("s9", 1, 5));
        var outside = Assert.Single(preview.OutOfRange);
        Assert.Equal((high, "8", "5"), (outside.TenantId, outside.Value.GetRawText(), outside.Nearest.Raw()));
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.SaveAsync(preview.PreviewToken));
        Assert.Equal(new Limit(8), await db.ValueAsync("range-high", SampleSettings.MaxAttempts));

        // «عدّلهم»: the nearest value that is allowed, in the log of the company too.
        await Admin.SaveAsync(preview.PreviewToken, outOfRange: OutOfRangeChoice.Fix);
        Assert.Equal(new Limit(5), await db.ValueAsync("range-high", SampleSettings.MaxAttempts));
        Assert.Equal(new Limit(4), await db.ValueAsync("range-fits", SampleSettings.MaxAttempts));
        var found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(high));
        Assert.Equal((5m, false), (found.Range.Max!.Value, found.Range.AllowUnlimited));
        // Its first value, and this one.
        Assert.Equal(2, await db.CountInAsync(high, $"select count(*) from aud.AuditEntry where TenantId = {high} and RecordKind = 'setting_change' and ActorKind = 'Support'"));

        // From now on the range counts for every new value.
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(6), fits));
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, Limit.Unlimited, fits));
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(6), scopeId: "s9"));

        // Back to the range above, and then more is allowed again.
        var back = new ChangeInput([new ChangeItem(ChangeOp.SetPolicy, SampleSettings.MaxAttempts.Key, SettingLevel.Market) { ScopeId = "s9", Policy = new PolicyInput() }]);
        await Admin.SaveAsync((await Admin.PreviewAsync(back)).PreviewToken);
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(6), fits);
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), fits);
    }

    [Fact]
    public async Task A_kept_exception_keeps_its_value_and_is_marked_until_the_company_gets_another_one()
    {
        var company = await db.AddCompanyAsync("range-kept", "s10");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(8), company);
        var preview = await Admin.PreviewAsync(Range("s10", 1, 5));
        await Admin.SaveAsync(preview.PreviewToken, outOfRange: OutOfRangeChoice.KeepAsException);
        async Task<LevelExplained> OwnAsync() =>
            (await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company))).Levels.Single(l => l.Level == SettingLevel.Company);
        var own = await OwnAsync();
        Assert.Equal(("8", true, true), (own.Value.Raw(), own.IsRangeException, own.InForce));
        // It was decided once. A narrower range does not ask again.
        Assert.Empty((await Admin.PreviewAsync(Range("s10", 1, 4))).OutOfRange);
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), company);
        Assert.False((await OwnAsync()).IsRangeException);
    }

    [Fact]
    public async Task A_planned_range_and_what_it_does_to_companies_are_cancelled_together()
    {
        var company = await db.AddCompanyAsync("range-planned", "s11");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(8), company);
        var from = In(TimeSpan.FromDays(2));
        var preview = await Admin.PreviewAsync(Range("s11", 1, 5) with { EffectiveFrom = from });
        var range = await Admin.SaveAsync(preview.PreviewToken, outOfRange: OutOfRangeChoice.Fix);
        var found = await db.ExplainAsync(SampleSettings.MaxAttempts, AskedPlace.Company(company));
        Assert.Equal(("8", "5"), (found.Value.GetRawText(), Assert.Single(found.Levels[^1].Planned).Value.Raw()));
        // 7 would be right today, and also on the day of the range, because the planned 5 replaces it then.
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(7), company);
        // A company cannot lose its planned value alone: 7 would stay after the range starts.
        var fix = found.Levels[^1].Planned[0].SetBy!.Id;
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.CancelAsync(new SavedChange(fix, ChangeState.Scheduled, from), company));
        await Admin.CancelAsync(range, null);
        db.Clock.Add(TimeSpan.FromDays(3));
        Assert.Equal(new Limit(7), await db.ValueAsync("range-planned", SampleSettings.MaxAttempts));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(9), company);
    }

    [Fact]
    public async Task A_planned_range_already_counts_for_a_value_that_would_still_be_there()
    {
        var company = await db.AddCompanyAsync("range-later", "s12");
        await Admin.ChangeAsync(Range("s12", 1, 5) with { EffectiveFrom = In(TimeSpan.FromDays(2)) });
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(8), company));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5), company);
    }

    [Fact]
    public async Task A_range_only_gets_narrower_and_the_values_above_the_companies_must_fit_first()
    {
        await db.AddCompanyAsync("range-above", "s13");
        // 0 is under the lowest number of the setting itself.
        await RefusedAsync(ErrorCode.NotValid, () => Admin.PreviewAsync(Range("s13", 0, 5)));
        await RefusedAsync(ErrorCode.NotValid, () => Admin.PreviewAsync(Range("s13", 6, 5)));
        // The default is 3, so the market needs its own value with this range, and both can come together.
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.PreviewAsync(Range("s13", 4, 9)));
        var both = Range("s13", 4, 9);
        await Admin.ChangeAsync(both with { Items = [.. both.Items, ChangeItem.Set(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4)) with { ScopeId = "s13" }] });
        Assert.Equal(new Limit(4), await db.ValueAsync("range-above", SampleSettings.MaxAttempts));
        // Without its value, the market would go back to 3.
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.DoAsync(ChangeOp.Inherit, SampleSettings.MaxAttempts, SettingLevel.Market, scopeId: "s13"));
    }

    [Fact]
    public async Task A_company_that_changes_between_the_preview_and_the_save_makes_the_admin_look_again()
    {
        var company = await db.AddCompanyAsync("range-stale", "s14");
        var preview = await Admin.PreviewAsync(Range("s14", 1, 5));
        Assert.Empty(preview.OutOfRange);
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(8), company);
        await RefusedAsync(SettingErrors.StalePreview, () => Admin.SaveAsync(preview.PreviewToken, outOfRange: OutOfRangeChoice.Fix));
        Assert.Equal(new Limit(8), await db.ValueAsync("range-stale", SampleSettings.MaxAttempts));
    }

    [Fact]
    public async Task A_change_in_another_market_leaves_a_preview_as_it_is()
    {
        var company = await db.AddCompanyAsync("other-market", "s15");
        await db.AddCompanyAsync("other-market-2", "s16");
        var ofCompany = await Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(4))], company));
        var ofMarket = await Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(6)) with { ScopeId = "s15" }]));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(9), scopeId: "s16");
        await Admin.SaveAsync(ofCompany.PreviewToken);
        await Admin.SaveAsync(ofMarket.PreviewToken);

        // Its own market counts, and so does the platform.
        var again = await Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(5))], company));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(7), scopeId: "s15");
        await RefusedAsync(SettingErrors.StalePreview, () => Admin.SaveAsync(again.PreviewToken));
    }

    private static ChangeInput Range(string market, int min, int max) => new(
        [new ChangeItem(ChangeOp.SetPolicy, SampleSettings.MaxAttempts.Key, SettingLevel.Market) { ScopeId = market, Policy = new PolicyInput(new ValueRange { Min = min, Max = max }) }]);

    /// <summary>A time as the store keeps it, with 3 decimals.</summary>
    private DateTime In(TimeSpan time)
    {
        var at = db.Clock.UtcNow + time;
        return at.AddTicks(-(at.Ticks % TimeSpan.TicksPerMillisecond));
    }
}
