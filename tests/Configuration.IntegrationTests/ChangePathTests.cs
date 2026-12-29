using Erp.Configuration.Changes;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using Microsoft.Extensions.DependencyInjection;
using static Erp.Configuration.IntegrationTests.Asking;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T207: the one way to change a setting (C-12): preview, reason, save, and the rules on every date (C-11).</summary>
public sealed class ChangePathTests(TestDatabase db)
{
    private Person Admin => new(db);

    [Fact]
    public async Task There_is_no_save_without_a_preview_of_the_same_person()
    {
        var company = await db.AddCompanyAsync("no-preview");
        await RefusedAsync(ErrorCode.NotValid, () => Admin.SaveAsync("not a token"));
        var preview = await Admin.PreviewAsync(Attempts(5, company));
        await RefusedAsync(ErrorCode.NotValid, () => new Person(db, userId: 502).SaveAsync(preview.PreviewToken));
        Assert.Equal(new Limit(3), await db.ValueAsync("no-preview", SampleSettings.MaxAttempts));
        await Admin.SaveAsync(preview.PreviewToken);
        Assert.Equal(new Limit(5), await db.ValueAsync("no-preview", SampleSettings.MaxAttempts));
        // A token saves once.
        await RefusedAsync(SettingErrors.StalePreview, () => Admin.SaveAsync(preview.PreviewToken));
    }

    [Theory]
    [InlineData("", "reason_needed")]
    [InlineData("  a ", "reason_needed")]
    [InlineData("كلمت العميل على 01012345678", "phone_in_reason")]
    public async Task There_is_no_save_without_a_good_reason_and_nothing_of_it_stays(string reason, string code)
    {
        var name = $"reason-{code[0]}{reason.Length}";
        var company = await db.AddCompanyAsync(name);
        var preview = await Admin.PreviewAsync(Attempts(5, company));
        var refusal = await Assert.ThrowsAsync<DomainException>(() => Admin.SaveAsync(preview.PreviewToken, reason));
        Assert.Equal(code, refusal.Code.Code);
        foreach (var table in new[] { "SettingValue", "SettingChange", "ConfigVersion" })
        {
            Assert.Equal(0, await db.CountInAsync(company, $"select count(*) from cfg.{table} where TenantId = {company}"));
        }
    }

    [Fact]
    public async Task A_save_keeps_who_why_and_the_old_value_and_writes_the_audit_line()
    {
        var company = await db.AddCompanyAsync("one-line");
        var saved = await Admin.ChangeAsync(Attempts(5, company));
        Assert.Equal(ChangeState.Applied, saved.State);
        var where = $"where TenantId = {company}";
        Assert.Equal(1, await db.CountInAsync(company, $"select count(*) from cfg.SettingChange {where} and Id = {saved.Id} and ActorId = 501 and ActorKind = 'Admin' and Reason = N'{Person.Reason}'"));
        Assert.Equal(1, await db.CountInAsync(company, $"select count(*) from cfg.SettingChange {where} and json_value(Items, '$[0].old') = '3' and json_value(Items, '$[0].oldFrom') = 'default' and json_value(Items, '$[0].new') = '5'"));
        Assert.Equal(1, await db.CountInAsync(company, $"select count(*) from cfg.SettingValue {where} and ChangeId = {saved.Id}"));
        Assert.Equal(1, await db.CountInAsync(company, $"select count(*) from aud.AuditEntry {where} and RecordKind = 'setting_change' and RecordId = {saved.Id} and Reason = N'{Person.Reason}'"));
        Assert.Equal(1, await db.CountInAsync(company, $"select Version from cfg.ConfigVersion {where}"));
    }

    [Fact]
    public async Task The_second_admin_must_look_again_and_sees_who_changed_it_and_when()
    {
        var company = await db.AddCompanyAsync("two-admins");
        var (first, second) = (new Person(db, userId: 601), new Person(db, userId: 602));
        var (one, two) = (await first.PreviewAsync(Attempts(5, company)), await second.PreviewAsync(Attempts(6, company)));
        var before = In(TimeSpan.Zero);
        await first.SaveAsync(one.PreviewToken);
        var refusal = await RefusedAsync(SettingErrors.StalePreview, () => second.SaveAsync(two.PreviewToken));
        Assert.Equal(601L, refusal.ChangedByUserId);
        Assert.InRange(refusal.ChangedAt!.Value, before, db.Clock.UtcNow);
        Assert.Equal(new Limit(5), await db.ValueAsync("two-admins", SampleSettings.MaxAttempts));
        await second.ChangeAsync(Attempts(6, company));
        Assert.Equal(new Limit(6), await db.ValueAsync("two-admins", SampleSettings.MaxAttempts));
    }

    [Fact]
    public async Task Two_saves_at_the_same_moment_do_not_both_pass()
    {
        var company = await db.AddCompanyAsync("same-moment");
        var people = Enumerable.Range(700, 6).Select(id => new Person(db, userId: id)).ToList();
        var tokens = new List<string>();
        foreach (var person in people)
        {
            tokens.Add((await person.PreviewAsync(Attempts(5, company))).PreviewToken);
        }

        var results = await Task.WhenAll(people.Select((p, i) => Record.ExceptionAsync(() => p.SaveAsync(tokens[i])).AsTask()));
        Assert.Single(results, r => r is null);
        Assert.All(results.OfType<Exception>(), r => Assert.Equal("stale_preview", Assert.IsType<DomainException>(r).Code.Code));
        Assert.Equal(1, await db.CountInAsync(company, $"select count(*) from cfg.SettingValue where TenantId = {company}"));
    }

    [Fact]
    public async Task A_rule_also_runs_on_the_date_of_a_planned_change()
    {
        var company = await db.AddCompanyAsync("planned-rule");
        var nextMonth = In(TimeSpan.FromDays(30));
        await Admin.SetAsync(SampleSettings.ByHand, SettingLevel.Company, false, company, from: nextMonth);
        // Today it is fine alone. Next month nobody could confirm an order (R-01).
        var preview = await Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.WhatsApp, SettingLevel.Company, false)], company));
        var broken = Assert.Single(preview.BrokenRules);
        Assert.False(preview.CanSave);
        Assert.Equal(("R-01", nextMonth), (broken.Rule, broken.OnDate));
        Assert.Equal([company], broken.TenantIds);
        await RefusedAsync(SettingErrors.RuleBroken, () => Admin.SaveAsync(preview.PreviewToken));
    }

    [Fact]
    public async Task A_rule_also_runs_when_a_planned_change_is_cancelled()
    {
        var company = await db.AddCompanyAsync("cancelled-rule");
        var (day1, day2) = (In(TimeSpan.FromDays(10)), In(TimeSpan.FromDays(20)));
        await Admin.SetAsync(SampleSettings.WhatsApp, SettingLevel.Company, false, company, from: In(TimeSpan.FromDays(5)));
        var back = await Admin.SetAsync(SampleSettings.WhatsApp, SettingLevel.Company, true, company, from: day1);
        await Admin.SetAsync(SampleSettings.ByHand, SettingLevel.Company, false, company, from: day2);
        await RefusedAsync(SettingErrors.RuleBroken, () => Admin.CancelAsync(back, company));
    }

    [Fact]
    public async Task A_change_of_a_market_meets_the_rule_in_a_company_under_it()
    {
        var company = await db.AddCompanyAsync("under-market", "m1");
        await db.AddCompanyAsync("under-market-2", "m1");
        await Admin.SetAsync(SampleSettings.ByHand, SettingLevel.Company, false, company);
        var preview = await Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.WhatsApp, SettingLevel.Market, false) with { ScopeId = "m1" }]));
        Assert.Equal([company], Assert.Single(preview.BrokenRules).TenantIds);
        Assert.Equal(2, preview.Companies);
    }

    [Fact]
    public async Task A_planned_change_starts_on_its_time_and_can_be_cancelled_before_it()
    {
        var company = await db.AddCompanyAsync("planned");
        var (first, second) = (In(TimeSpan.FromMinutes(2)), In(TimeSpan.FromMinutes(5)));
        var one = await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(7), company, from: first);
        var two = await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(9), company, from: second);
        Assert.Equal((ChangeState.Scheduled, first), (one.State, one.EffectiveFrom));
        Assert.Equal(new Limit(3), await db.ValueAsync("planned", SampleSettings.MaxAttempts));
        Assert.Equal(ChangeState.Cancelled, (await Admin.CancelAsync(two, company)).State);
        db.Clock.Add(TimeSpan.FromMinutes(2));
        Assert.Equal(new Limit(7), await db.ValueAsync("planned", SampleSettings.MaxAttempts));
        db.Clock.Add(TimeSpan.FromMinutes(5));
        Assert.Equal(new Limit(7), await db.ValueAsync("planned", SampleSettings.MaxAttempts));
        await RefusedAsync(SettingErrors.AlreadyStarted, () => Admin.CancelAsync(one, company));
        await RefusedAsync(ErrorCode.NotFound, () => Admin.CancelAsync(one, null));
        await RefusedAsync(ErrorCode.NotValid, () => Admin.PreviewAsync(Attempts(5, company) with { EffectiveFrom = first }));
    }

    [Fact]
    public async Task The_preview_counts_the_companies_that_the_change_reaches()
    {
        var (a, b) = (await db.AddCompanyAsync("counted-a", "m2"), await db.AddCompanyAsync("counted-b", "m2"));
        var own = await db.AddCompanyAsync("counted-own", "m2");
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(9), own);
        var work = db.Services.GetRequiredService<SampleWork>();
        (work.Orders[a], work.Orders[b], work.Orders[own]) = (4, 3, 100);
        var preview = await Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4)) with { ScopeId = "m2" }]));
        Assert.Equal((2, 7), (preview.Companies, preview.OrdersInProgress));
        var item = Assert.Single(preview.Differences);
        Assert.Equal(("3", SettingLevel.Default, "4"), (item.Old.Raw(), item.OldFrom, item.New.Raw()));
        await Admin.SaveAsync(preview.PreviewToken);
        Assert.Equal(new Limit(4), await db.ValueAsync("counted-a", SampleSettings.MaxAttempts));
        Assert.Equal(new Limit(9), await db.ValueAsync("counted-own", SampleSettings.MaxAttempts));
    }

    [Fact]
    public async Task A_module_that_is_slow_or_fails_stops_the_save()
    {
        var company = await db.AddCompanyAsync("slow-module");
        var good = await Admin.PreviewAsync(Attempts(5, company));
        var work = db.Services.GetRequiredService<SampleWork>();
        try
        {
            work.Trouble = ct => Task.Delay(TimeSpan.FromSeconds(30), ct);
            await RefusedAsync(SettingErrors.EffectNotReady, () => Admin.PreviewAsync(Attempts(6, company)));
            work.Trouble = _ => throw new InvalidOperationException("the module is broken");
            await RefusedAsync(SettingErrors.EffectNotReady, () => Admin.PreviewAsync(Attempts(6, company)));
            await RefusedAsync(SettingErrors.EffectNotReady, () => Admin.SaveAsync(good.PreviewToken));
        }
        finally
        {
            work.Trouble = null;
        }

        Assert.Equal(new Limit(3), await db.ValueAsync("slow-module", SampleSettings.MaxAttempts));
    }

    [Fact]
    public async Task A_value_must_fit_the_kind_the_range_and_the_level()
    {
        var company = await db.AddCompanyAsync("must-fit");
        await RefusedAsync(SettingErrors.ValueOutOfRange, () => Admin.PreviewAsync(Attempts(0, company)));
        await RefusedAsync(ErrorCode.NotValid, () => Admin.PreviewAsync(new ChangeInput([Raw(SampleSettings.MaxAttempts, "\"many\"")], company)));
        await RefusedAsync(ErrorCode.NotValid, () => Admin.PreviewAsync(new ChangeInput([Raw(SampleSettings.WhatsApp, "1")], company)));
        await RefusedAsync(ErrorCode.NotFound, () => Admin.PreviewAsync(new ChangeInput([new ChangeItem(ChangeOp.SetValue, "no.such_key", SettingLevel.Company)], company)));
        await RefusedAsync(SettingErrors.LevelNotAllowed, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Branch, new Limit(4), company, "77"));
        await RefusedAsync(SettingErrors.LevelNotAllowed, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Platform, new Limit(4)));
        await RefusedAsync(ErrorCode.NotFound, () => Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4), scopeId: "no-such-market"));
        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, Limit.Unlimited, company);
        Assert.True((await db.ValueAsync("must-fit", SampleSettings.MaxAttempts)).IsUnlimited);
    }

    [Fact]
    public async Task Only_the_people_that_the_setting_names_may_change_it()
    {
        var company = await db.AddCompanyAsync("who-may");
        var owner = new Person(db, "who-may");
        await owner.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(4), company);
        await RefusedAsync(SettingErrors.NotAllowedToChange, () => owner.SetAsync(SampleSettings.WhatsApp, SettingLevel.Company, false, company));
        await RefusedAsync(SettingErrors.NotAllowedToChange, () => owner.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Market, new Limit(4), scopeId: "eg"));
        var other = await db.TenantIdAsync(TestDatabase.Volt);
        await RefusedAsync(ErrorCode.NotFound, () => owner.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(4), other));
        db.Permissions.Deny("settings.change");
        try
        {
            await RefusedAsync(ErrorCode.NotAllowed, () => Admin.PreviewAsync(Attempts(5, company)));
        }
        finally
        {
            db.Permissions.Allow("settings.change");
        }
    }

    [Fact]
    public async Task A_product_and_a_branch_can_have_their_own_value()
    {
        var company = await db.AddCompanyAsync("own-places");
        await Admin.SetAsync(SampleSettings.MaxNotes, SettingLevel.Branch, new Limit(50), company, "801");
        await Admin.ChangeAsync(new ChangeInput([ChangeItem.Set(SampleSettings.Tracking, SettingLevel.Record, "serial") with { ScopeId = "901", RecordType = "product" }], company));
        await RefusedAsync(SettingErrors.LevelNotAllowed, () => Admin.PreviewAsync(new ChangeInput([ChangeItem.Set(SampleSettings.Tracking, SettingLevel.Record, "serial") with { ScopeId = "901", RecordType = "customer" }], company)));
        await using var scope = await db.InAsync("own-places");
        var settings = scope.ServiceProvider.GetRequiredService<ISettings>();
        Assert.Equal(new Limit(50), await settings.GetAsync(SampleSettings.MaxNotes, SettingPlace.Of(company) with { BranchId = new RecordId(801) }));
        Assert.Equal(new Limit(5), await settings.GetAsync(SampleSettings.MaxNotes));
        var products = await settings.GetForRecordsAsync(SampleSettings.Tracking, "product", [new RecordId(901), new RecordId(902)]);
        Assert.Equal(["serial", "none"], products.OrderBy(p => p.Key).Select(p => p.Value));
    }

    [Fact]
    public async Task The_last_item_that_is_on_stays_on_and_an_item_that_is_not_complete_stays_off()
    {
        var company = await db.AddCompanyAsync("list-rules");
        await using var scope = await db.InAsync("list-rules");
        var view = (await scope.ServiceProvider.GetRequiredService<ISettings>().CurrentAsync()).View;
        var items = view.AllOptions(SampleSettings.ColorList).ToDictionary(o => o.Code, o => o.Id);
        ChangeInput Turn(ChangeOp op, params string[] codes) =>
            new([.. codes.Select(c => new ChangeItem(op, SampleSettings.ColorList, SettingLevel.Company) { OptionId = items[c] })], company);

        var last = await Admin.PreviewAsync(Turn(ChangeOp.OptionOff, "red", "blue"));
        Assert.Equal("R-04", Assert.Single(last.BrokenRules).Rule);
        await RefusedAsync(SettingErrors.LastActiveItem, () => Admin.SaveAsync(last.PreviewToken));
        var empty = await Admin.PreviewAsync(Turn(ChangeOp.OptionOn, "new"));
        var broken = Assert.Single(empty.BrokenRules);
        Assert.Equal("R-05", broken.Rule);
        Assert.Contains("كود اللون", broken.Message.Ar, StringComparison.Ordinal);
        await RefusedAsync(SettingErrors.ItemIncomplete, () => Admin.SaveAsync(empty.PreviewToken));
        await Admin.ChangeAsync(Turn(ChangeOp.OptionOff, "red"));
        Assert.Equal(["blue"], (await db.OptionsAsync("list-rules", SampleSettings.ColorList)).Select(o => o.Code));
    }

    [Fact]
    public async Task A_feature_needs_the_other_one_and_the_time_to_keep_never_shrinks()
    {
        var company = await db.AddCompanyAsync("needs-other");
        await Admin.SetAsync(SampleSettings.Enabled, SettingLevel.Company, true, company);
        await RefusedAsync(SettingErrors.NeedsOtherFeature, () => Admin.SetAsync(SampleSettings.Notes, SettingLevel.Company, false, company));
        await Admin.ChangeAsync(new ChangeInput(
            [ChangeItem.Set(SampleSettings.Notes, SettingLevel.Company, false), ChangeItem.Set(SampleSettings.Colors, SettingLevel.Company, false)], company));

        await Admin.SetAsync(SampleSettings.KeepDays, SettingLevel.Company, new Limit(60), company);
        await RefusedAsync(SettingErrors.RuleBroken, () => Admin.SetAsync(SampleSettings.KeepDays, SettingLevel.Company, new Limit(40), company));
        await RefusedAsync(SettingErrors.RuleBroken, () => Admin.SetAsync(SampleSettings.KeepDays, SettingLevel.Company, new Limit(40), company, from: In(TimeSpan.FromDays(3))));
        await Admin.SetAsync(SampleSettings.KeepDays, SettingLevel.Company, Limit.Unlimited, company);
        await RefusedAsync(SettingErrors.RuleBroken, () => Admin.SetAsync(SampleSettings.KeepDays, SettingLevel.Company, new Limit(900), company));
    }

    [Fact]
    public async Task Another_server_sees_the_change_at_its_next_check_and_a_new_order_keeps_the_time_it_used()
    {
        var company = await db.AddCompanyAsync("two-servers");
        await using var other = db.NewServices().BuildServiceProvider();
        Assert.Equal(new Limit(3), await db.ValueAsync("two-servers", SampleSettings.MaxAttempts, other));
        db.Clock.Add(TimeSpan.FromSeconds(5));
        await Admin.ChangeAsync(Attempts(8, company));
        db.Clock.Add(TimeSpan.FromSeconds(3));

        // The other server has the old value, and says a time at which it was right (C-09).
        Assert.Equal(new Limit(3), await db.ValueAsync("two-servers", SampleSettings.MaxAttempts, other));
        DateTime configAt;
        await using (var scope = await db.InAsync("two-servers", other))
        {
            configAt = (await scope.ServiceProvider.GetRequiredService<ISettings>().CurrentAsync()).AsOf;
        }

        Assert.True(await other.GetRequiredService<Resolution.SettingsCache>().CheckAsync());
        Assert.Equal(new Limit(8), await db.ValueAsync("two-servers", SampleSettings.MaxAttempts, other));
        await using var after = await db.InAsync("two-servers", other);
        Assert.Equal(new Limit(3), await after.ServiceProvider.GetRequiredService<ISettings>().GetAtAsync(SampleSettings.MaxAttempts, configAt));
    }

    /// <summary>A time as the store keeps it, with 3 decimals.</summary>
    private DateTime In(TimeSpan time)
    {
        var at = db.Clock.UtcNow + time;
        return at.AddTicks(-(at.Ticks % TimeSpan.TicksPerMillisecond));
    }

    private static ChangeInput Attempts(int count, int tenantId) => new([ChangeItem.Set(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(count))], tenantId);

    private static ChangeItem Raw<T>(SettingKey<T> key, string json) =>
        new(ChangeOp.SetValue, key.Key, SettingLevel.Company) { Value = System.Text.Json.JsonElement.Parse(json) };
}
