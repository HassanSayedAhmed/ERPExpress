using System.Text.Json;
using Erp.Audit.Data;
using Erp.Customization.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Events;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Kernel.Values;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Email;
using Erp.Platform.Events;
using Erp.TestKits;
using Erp.Workspace.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.ModuleTestKit.IntegrationTests;

public sealed record BoxMoved(int Step);

public sealed record BoxPaid(Money Amount, PartyRef? OtherParty) : IMoneyEvent;

/// <summary>
/// T005: each test runs on the real service and on its stand-in. A stand-in that allows what the real one refuses would
/// make the tests of a module pass and the module fail.
/// </summary>
public sealed class SameRulesTests(TestDatabase database)
{
    private const string Moved = "kit.box_moved";
    private const string Paid = "kit.box_paid";

    [Theory, InlineData(true), InlineData(false)]
    public async Task Items_a_draft_is_published_and_old_records_keep_the_old_version(bool real)
    {
        await using var services = Build(real);
        await using var scope = await database.InAsync(TestDatabase.Volt, services, new RecordId(77));
        var (items, key) = (Items(scope), NewKey());
        await items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("1"), null);
        Assert.Null(await items.FindAsync(NoteType.Kind, key));
        Assert.DoesNotContain(await items.ListAsync(NoteType.Kind), i => i.Key == key);
        var first = await items.PublishAsync(NoteType.Kind, key, " أول نشر ");
        Assert.Equal((1, false, "أول نشر", new RecordId(77)), (first.VersionNo, first.IsDraft, first.Reason, first.AuthorId!.Value));
        var then = database.Clock.UtcNow;
        database.Clock.Add(TimeSpan.FromHours(1));

        var draft = await items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("2"), first.RowVersion);
        Assert.Equal((2, true, first.ItemId), (draft.VersionNo, draft.IsDraft, draft.ItemId));
        Assert.Equal("1", Text(await items.FindAsync(NoteType.Kind, key)));
        Assert.Equal("2", Text(await items.FindDraftAsync(NoteType.Kind, key)));
        await items.PublishAsync(NoteType.Kind, key, "تعديل", draft.RowVersion);
        Assert.Equal("2", Text(Assert.Single(await items.ListAsync(NoteType.Kind), i => i.Key == key)));
        Assert.Equal("1", Text(await items.FindAsync(NoteType.Kind, key, then)));
        Assert.Null(await items.FindDraftAsync(NoteType.Kind, key));

        var third = await items.RestoreAsync(NoteType.Kind, key, 1, "رجوع");
        Assert.Equal((3, "1", first.BodyHash), (third.VersionNo, Text(third), third.BodyHash));
        Assert.Equal(4, (await items.ApplyAsync(NoteType.Kind, key, NoteType.Body("4"), "باقة")).VersionNo);
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Items_what_is_wrong_is_refused_with_the_same_code(bool real)
    {
        await using var services = Build(real);
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var (items, key) = (Items(scope), NewKey());
        Assert.Equal("not_found", await CodeAsync(() => items.ListAsync("no_such_type")));
        Assert.Equal("not_found", await CodeAsync(() => items.PublishAsync(NoteType.Kind, key, "سبب")));
        Assert.Equal("not_found", await CodeAsync(() => items.ArchiveAsync(NoteType.Kind, key, "سبب")));
        Assert.Equal("not_valid:key=letters_digits_only", await CodeAsync(() => items.SaveDraftAsync(NoteType.Kind, "Not A Key", NoteType.Body("x"), null)));
        Assert.Equal("not_valid:body=object_needed", await CodeAsync(() => items.SaveDraftAsync(NoteType.Kind, key, JsonSerializer.SerializeToElement(1), null)));
        Assert.Equal("not_valid", await CodeAsync(() => items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body(""), null)));

        var seen = await items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("1"), null);
        Assert.Equal("changed_by_other", await CodeAsync(() => items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("2"), null)));
        await items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("2"), seen.RowVersion);
        Assert.Equal("changed_by_other", await CodeAsync(() => items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("3"), seen.RowVersion)));
        Assert.Equal("changed_by_other", await CodeAsync(() => items.PublishAsync(NoteType.Kind, key, "سبب", seen.RowVersion)));
        Assert.Equal("reason_needed", await CodeAsync(() => items.PublishAsync(NoteType.Kind, key, " ab ")));
        await items.PublishAsync(NoteType.Kind, key, "سبب");
        await items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("4"), null);
        Assert.Equal("not_found", await CodeAsync(() => items.RestoreAsync(NoteType.Kind, key, 9, "سبب")));
        Assert.Equal("not_valid:restoresVersionNo=draft_exists", await CodeAsync(() => items.RestoreAsync(NoteType.Kind, key, 1, "سبب")));

        await items.ArchiveAsync(NoteType.Kind, key, "مش مستخدم");
        Assert.Equal("not_valid:key=archived", await CodeAsync(() => items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body("5"), null)));
        Assert.DoesNotContain(await items.ListAsync(NoteType.Kind), i => i.Key == key);
        Assert.True(Assert.Single(await items.ListAsync(NoteType.Kind, withArchived: true), i => i.Key == key).IsArchived);
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Items_one_company_never_sees_another_and_a_read_only_visit_saves_nothing(bool real)
    {
        await using var services = Build(real);
        var key = NewKey();
        await using (var volt = await database.InAsync(TestDatabase.Volt, services))
        {
            await Items(volt).ApplyAsync(NoteType.Kind, key, NoteType.Body("volt"), "تجربة");
        }

        await using var other = await database.InAsync(TestDatabase.Neighbour, services);
        Assert.Null(await Items(other).FindAsync(NoteType.Kind, key));
        await using var visit = await database.InAsync(TestDatabase.Volt, services, readOnly: true);
        Assert.Equal("volt", Text(await Items(visit).FindAsync(NoteType.Kind, key)));
        Assert.Equal("not_allowed", await CodeAsync(() => Items(visit).ApplyAsync(NoteType.Kind, key, NoteType.Body("x"), "تجربة")));
        Assert.Equal("not_allowed", await CodeAsync(() => Items(visit).ArchiveAsync(NoteType.Kind, key, "تجربة")));
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Items_the_order_of_the_names_in_a_body_changes_nothing(bool real)
    {
        await using var services = Build(real);
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var hashes = new List<string>();
        foreach (var body in new[] { """{"text":"س","more":{"b":1,"a":[2,1]}}""", """{ "more": { "a": [2, 1], "b": 1 }, "text": "س" }""", """{"text":"س","more":{"b":1,"a":[1,2]}}""" })
        {
            using var parsed = JsonDocument.Parse(body);
            hashes.Add((await Items(scope).ApplyAsync(NoteType.Kind, NewKey(), parsed.RootElement, "تجربة")).BodyHash);
        }

        Assert.Equal(hashes[0], hashes[1]);
        Assert.NotEqual(hashes[0], hashes[2]);
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Events_need_a_transaction_a_declared_type_and_the_legal_entity_of_money(bool real)
    {
        await using var services = Build(real);
        await using var scope = await database.InAsync(TestDatabase.Volt, services, new RecordId(77));
        var events = scope.ServiceProvider.GetRequiredService<IEvents>();
        var box = services.GetRequiredService<IRecordIdMaker>().Next();
        var good = new NewEvent(Moved, "box", box, new BoxMoved(1));
        var paid = new NewEvent(Paid, "box", box, new BoxPaid(new Money(5, "EGP"), null));
        await Assert.ThrowsAsync<InvalidOperationException>(() => events.PublishAsync(good));
        await InCompanyAsync(scope, async () =>
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => events.PublishAsync(good with { Type = "kit.unknown" }));
            await Assert.ThrowsAsync<InvalidOperationException>(() => events.PublishAsync(good with { Data = new BoxPaid(new Money(5, "EGP"), null) }));
            await Assert.ThrowsAsync<InvalidOperationException>(() => events.PublishAsync(paid));
            await events.PublishAsync(good);
            await events.PublishAsync(paid with { LegalEntityId = new RecordId(3) });
        });

        var seen = await ReadAsync(events, box);
        Assert.Equal([(Moved, false), (Paid, true)], seen.Select(e => (e.Type, e.IsMoney)));
        Assert.All(seen, e => Assert.Equal(new RecordId(77), e.ActorId));
        Assert.Equal("""{"step":1}""", seen[0].Data.Replace(" ", "", StringComparison.Ordinal));
        Assert.Equal(seen[1].Id, Assert.Single(await ReadAsync(events, box, after: seen[0].Id)).Id);
        await using var other = await database.InAsync(TestDatabase.Neighbour, services);
        Assert.Empty(await ReadAsync(other.ServiceProvider.GetRequiredService<IEvents>(), box));
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Audit_keeps_who_and_why_and_refuses_a_phone_number(bool real)
    {
        var all = NewStandIns();
        await using var services = Build(real, all);
        await using var scope = await database.InAsync(TestDatabase.Volt, services, new RecordId(77));
        var log = scope.ServiceProvider.GetRequiredService<IAuditLog>();
        var kind = NewKey();
        scope.ServiceProvider.GetRequiredService<CallContext>().Reason = "سبب الشاشة";
        await log.LogAsync(AuditStore.Company, "post", kind, new RecordId(5), "INV-1", " مراجعة ");
        await log.LogAsync(AuditStore.Company, "post", kind, null);
        Assert.Equal("phone_in_reason", await CodeAsync(() => log.LogAsync(AuditStore.Company, "post", kind, null, reason: "كلمه على ٠١٠١٢٣٤٥٦٧٨")));

        var lines = real
            ? [.. (await scope.ServiceProvider.GetRequiredService<AuditContext>().Entries.Where(e => e.RecordKind == kind).OrderBy(e => e.Id).ToListAsync())
                .Select(e => (e.Action, e.RecordId, e.RecordLabel, e.Reason, e.ActorId))]
            : all.Audit.All.Where(l => l.RecordKind == kind).Select(l => (l.Action, l.RecordId, l.Label, l.Reason, l.ActorId)).ToList();
        Assert.Equal([("post", new RecordId(5), "INV-1", "مراجعة", new RecordId(77)), ("post", null, null, "سبب الشاشة", new RecordId(77))], lines);

        // Without a company, only the log of the platform is open.
        await using var outside = services.CreateAsyncScope();
        var platform = outside.ServiceProvider.GetRequiredService<IAuditLog>();
        await platform.LogAsync(AuditStore.Platform, "sign_in", kind, null);
        Assert.Equal("company_needed", await CodeAsync(() => platform.LogAsync(AuditStore.Company, "post", kind, null)));
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Email_needs_a_transaction_and_one_plain_address(bool real)
    {
        var all = NewStandIns();
        await using var services = Build(real, all);
        await using var scope = services.CreateAsyncScope();
        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var email = new NewEmail("kit", "mona@example.test", "ar", new Text2("أهلا", "Hello"), new Text2("نص", "Text"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => sender.QueueAsync(email));
        await scope.ServiceProvider.GetRequiredService<PlatformStore>().InTransactionAsync(async ct =>
        {
            await Assert.ThrowsAsync<ArgumentException>(() => sender.QueueAsync(email with { To = "Mona <mona@example.test>" }, ct));
            await sender.QueueAsync(email, ct);
        });
        var kinds = real
            ? await scope.ServiceProvider.GetRequiredService<EmailContext>().Messages.Where(m => m.Kind == "kit").Select(m => m.Kind).ToListAsync()
            : all.Emails.All.Select(e => e.Kind).ToList();
        Assert.Equal(["kit"], kinds);
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Companies_are_found_by_code_and_by_number(bool real)
    {
        var all = NewStandIns();
        await using var services = Build(real, all, withCompanies: true);
        var (volt, platform) = (await database.TenantIdAsync(TestDatabase.Volt), await database.TenantIdAsync(TestDatabase.PlatformCompany));
        all.Companies.Add(TestDatabase.PlatformCompany, platform, isPlatform: true);
        all.Companies.Add(TestDatabase.Volt, volt);
        await using var scope = services.CreateAsyncScope();
        var companies = scope.ServiceProvider.GetRequiredService<ICompanyDirectory>();
        Assert.Equal((volt, false), ((await companies.FindAsync("volt"))!.Place.TenantId, (await companies.FindAsync("volt"))!.IsClosed));
        Assert.Equal(volt, (await companies.FindAsync("VOLT"))!.Place.TenantId);
        Assert.Null(await companies.FindAsync("nobody"));
        Assert.Equal(platform, (await companies.FindPlatformAsync())!.Place.TenantId);
        Assert.Equal(new[] { volt, platform }.Order(), (await companies.FindManyAsync([volt, platform, 9999])).Select(c => c.Place.TenantId));
    }

    [Theory, InlineData(true), InlineData(false)]
    public async Task Lists_check_the_permission_and_count_the_first_page(bool real)
    {
        var all = NewStandIns();
        all.Lists.Give("kit_boxes", "kit_box", new Box { Id = new RecordId(2), Code = "B" }, new Box { Id = new RecordId(1), Code = "A" });
        await using var services = Build(real, all);
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var lists = scope.ServiceProvider.GetRequiredService<ILists>();
        Assert.Equal("not_found", await CodeAsync(() => lists.PageAsync<Box>("no_such_list", new ListQuery())));
        all.Permissions.Deny("kit_box.view");
        Assert.Equal("not_allowed", await CodeAsync(() => lists.PageAsync<Box>("kit_boxes", new ListQuery())));
        all.Permissions.Allow("kit_box.view");
        if (!real)
        {
            // The rows of the real one come from a table: ListTests has them.
            var page = await lists.PageAsync<Box>("kit_boxes", new ListQuery { Limit = 1, Search = "b" });
            Assert.Equal(("B", 2), (Assert.Single(page.Items).Code, page.Total));
            Assert.Equal("b", Assert.Single(all.Lists.Asked).Query.Search);
        }
    }

    private StandIns NewStandIns() => new() { HasDatabase = true, Clock = database.Clock, Permissions = database.Permissions };

    private ServiceProvider Build(bool real, StandIns? all = null, bool withCompanies = false) => database.NewServices(services =>
    {
        services.AddEvent<BoxMoved>(Moved).AddEvent<BoxPaid>(Paid).AddScoped<IListSource, BoxList>();
        if (!real)
        {
            // The directory stays real where the test enters a company of the database.
            services.AddStandIns(all ?? NewStandIns(), withCompanies ? [] : [typeof(ICompanyDirectory)]);
        }
    }).BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

    private static IConfigItems Items(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<IConfigItems>();

    private static string NewKey() => $"kit-{Guid.NewGuid():N}";

    private static string? Text(ConfigItemInfo? item) => item?.Body.GetProperty("text").GetString();

    private static Task InCompanyAsync(AsyncServiceScope scope, Func<Task> work) =>
        scope.ServiceProvider.GetRequiredService<CompanyStore>().InTransactionAsync(_ => work());

    private static async Task<List<BusinessEvent>> ReadAsync(IEvents events, RecordId record, RecordId after = default)
    {
        var seen = new List<BusinessEvent>();
        await foreach (var happened in events.ReadFromStartAsync([Moved, Paid], after))
        {
            if (happened.RecordId == record)
            {
                seen.Add(happened);
            }
        }

        return seen;
    }

    /// <summary>The code of the refusal, with the field that is wrong.</summary>
    private static async Task<string> CodeAsync(Func<Task> call)
    {
        var refusal = await Assert.ThrowsAsync<DomainException>(call);
        return refusal.Fields?.SingleOrDefault() is { Key: { } field, Value: var what } ? $"{refusal.Code.Code}:{field}={what}" : refusal.Code.Code;
    }

    private sealed class Box
    {
        public RecordId Id { get; init; }

        public required string Code { get; init; }
    }

    private sealed class BoxList : ListSource<Box>
    {
        public override string Key => "kit_boxes";

        public override Text2 Name => new("صناديق", "Boxes");

        public override string Permission => "kit_box";

        public override IQueryable<Box> Rows() => throw new NotSupportedException("There is no table.");

        public override System.Linq.Expressions.Expression<Func<Box, RecordId>> Id => b => b.Id;

        public override IReadOnlyList<ListColumn> Columns => [Column("code", new("الكود", "Code"), b => b.Code)];
    }
}
