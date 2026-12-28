using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Http;
using Erp.TestKits;
using Erp.Workspace.Contracts;
using Erp.Workspace.Lists;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Workspace.IntegrationTests;

/// <summary>T039: filters, order, pages, saved views, bulk actions and the one export.</summary>
public sealed class ListTests(TestDatabase database, ListTests.Setup setup) : IClassFixture<ListTests.Setup>, IAsyncLifetime
{
    private const string Rows = "/api/app/test-parcels";
    private const string List = $"/api/app/lists/{ParcelList.ListKey}";
    private const string Views = $"/api/app/saved-views/{ParcelList.ListKey}";
    private const string Secret = "منى السيد";

    private static readonly DateTime Noon = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly ServiceProvider _services = setup.Services;
    private readonly Browser _owner = setup.Owner;

    /// <summary>One API and one sign-in for all the tests. Each test starts with the same rows.</summary>
    public sealed class Setup(TestDatabase database) : IAsyncLifetime
    {
        public ServiceProvider Services { get; } = database.NewServices(ParcelList.AddTo).BuildServiceProvider();

        public Browser Owner { get; private set; } = null!;

        public async ValueTask InitializeAsync()
        {
            await using (var scope = await database.InAsync(TestDatabase.Volt, Services))
            await using (var admin = await database.AsAdminAsync("shared"))
            {
                await ParcelList.BuildTableAsync(admin, scope.ServiceProvider.GetRequiredService<ParcelContext>());
            }

            Owner = await (await database.StartApiAsync(Routes, ParcelList.AddTo)).SignInAsync(database.User(TestDatabase.Volt));
            Owner.Company = TestDatabase.Volt;
        }

        public ValueTask DisposeAsync() => Services.DisposeAsync();
    }

    public async ValueTask InitializeAsync()
    {
        await using (var admin = await database.AsAdminAsync("shared"))
        {
            // The wall hides the rows from the administrator too, so the table is emptied without looking at rows.
            await admin.AskAsync("alter security policy sec.parcelParcel with (state = off); delete parcel.Parcel; alter security policy sec.parcelParcel with (state = on); delete ui.SavedView");
        }

        await AddAsync(
            TestDatabase.Volt,
            Make("A1", cod: 10, pieces: 1, due: new DateOnly(2026, 3, 5), booked: Noon, note: "=1+1"),
            Make("A2", cod: null, pieces: 2, due: null, booked: new DateTime(2026, 2, 28, 22, 0, 0, DateTimeKind.Utc), state: ParcelState.OnTheWay),
            Make("A3", cod: 10, pieces: 2, due: new DateOnly(2026, 3, 6), booked: new DateTime(2026, 2, 28, 21, 59, 59, DateTimeKind.Utc), note: "فيها 100% خصم", fragile: true),
            Make("A4", cod: 250.5m, pieces: 3, due: null, booked: new DateTime(2026, 3, 1, 22, 0, 0, DateTimeKind.Utc), state: ParcelState.Delivered),
            Make("A5", cod: null, pieces: 2, due: new DateOnly(2026, 3, 5), booked: new DateTime(2026, 4, 23, 22, 0, 0, DateTimeKind.Utc), note: "a, \"b\"", state: ParcelState.OnTheWay),
            Make("A6", cod: -5, pieces: 9, due: new DateOnly(2026, 1, 1), booked: new DateTime(2026, 4, 23, 21, 59, 0, DateTimeKind.Utc)),
            Make("A7", cod: 0, pieces: 9, due: null, booked: Noon, note: "a_b", state: ParcelState.OnTheWay));
        await AddAsync(TestDatabase.Neighbour, Make("N1", 10, 1, null, Noon));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Theory]
    [InlineData("", "A7 A6 A5 A4 A3 A2 A1")]
    [InlineData("state=on_the_way", "A7 A5 A2")]
    [InlineData("state=on_the_way&state=delivered", "A7 A5 A4 A2")]
    [InlineData("state.ne=on_the_way", "A6 A4 A3 A1")]
    [InlineData("cod=10", "A3 A1")]
    [InlineData("cod.gte=10", "A4 A3 A1")]
    [InlineData("cod.gt=10", "A4")]
    [InlineData("cod.lt=0", "A6")]
    [InlineData("cod.lte=0", "A7 A6")]
    [InlineData("cod.empty", "A5 A2")]
    [InlineData("cod.filled=true", "A7 A6 A4 A3 A1")]
    [InlineData("cod.ne=10", "A7 A6 A5 A4 A2")]
    [InlineData("cod.gte=0&pieces=9", "A7")]
    [InlineData("due=2026-03-05", "A5 A1")]
    [InlineData("due.lt=2026-03-05", "A6")]
    [InlineData("fragile=true", "A3")]
    [InlineData("fragile=false&pieces.lte=2", "A5 A2 A1")]
    [InlineData("code=A1", "A1")]
    // A day is a day in Cairo: from 22:00 UTC of the day before.
    [InlineData("booked=2026-03-01", "A7 A2 A1")]
    [InlineData("booked.ne=2026-03-01", "A6 A5 A4 A3")]
    [InlineData("booked.lt=2026-03-01", "A3")]
    [InlineData("booked.lte=2026-03-01", "A7 A3 A2 A1")]
    [InlineData("booked.gt=2026-03-01", "A6 A5 A4")]
    [InlineData("booked.gte=2026-03-01&booked.lte=2026-03-02", "A7 A4 A2 A1")]
    // On this day the clock jumps from 00:00 to 01:00, so midnight is not there.
    [InlineData("booked=2026-04-24", "A5")]
    [InlineData("booked=2026-04-23", "A6")]
    [InlineData("booked.gt=2026-03-01T10:00:00Z", "A6 A5 A4")]
    [InlineData("q=a3", "A3")]
    [InlineData("q=100%25", "A3")]
    [InlineData("q=a_b", "A7")]
    [InlineData("q=%25", "A3")]
    [InlineData("q=nothing", "")]
    [InlineData("sort=code", "A1 A2 A3 A4 A5 A6 A7")]
    [InlineData("sort=-cod", "A4 A3 A1 A7 A6 A5 A2")]
    [InlineData("sort=pieces&limit=2", "A1 A2")]
    public async Task Filters_search_and_order_give_the_right_rows(string query, string expected) =>
        Assert.Equal(expected, Codes(await _owner.GetAsync($"{Rows}?{query}")));

    [Theory]
    [InlineData("nope=1", "nope", "unknown_filter")]
    [InlineData("code.nope=1", "code.nope", "unknown_filter")]
    [InlineData("state.gt=new", "state.gt", "unknown_filter")]
    [InlineData("state=lost", "state", "not_valid")]
    [InlineData("state=1", "state", "not_valid")]
    [InlineData("cod=ten", "cod", "not_valid")]
    [InlineData("cod=1,000", "cod", "not_valid")]
    [InlineData("due=05/03/2026", "due", "not_valid")]
    [InlineData("booked=yesterday", "booked", "not_valid")]
    [InlineData("cod.gte=1&cod.gte=2", "cod.gte", "unknown_filter")]
    [InlineData("cod.empty=no", "cod.empty", "no_value_needed")]
    [InlineData("customer=x", "customer", "unknown_filter")]
    [InlineData("sort=customer", "sort", "unknown_column")]
    [InlineData("sort=state", "sort", "unknown_column")]
    [InlineData("limit=many", "limit", "not_valid")]
    [InlineData("view=abc", "view", "not_valid")]
    [InlineData("cursor=abc", "cursor", "not_valid")]
    [InlineData("cursor=W10", "cursor", "not_valid")]
    public async Task A_wrong_query_is_refused_and_never_ignored(string query, string field, string why)
    {
        var answer = await _owner.GetAsync($"{Rows}?{query}");
        Assert.Equal((422, why), (answer.Status, answer.Body.GetProperty("fields").GetProperty(field).GetString()));
    }

    [Fact]
    public async Task Pages_give_each_row_once_in_every_order()
    {
        foreach (var sort in new[] { "", "code", "note", "cod", "pieces", "due", "booked" }.SelectMany(s => s.Length == 0 ? new[] { s } : [s, $"-{s}"]))
        {
            var whole = Codes(await _owner.GetAsync($"{Rows}?sort={sort}"));
            var parts = new List<string>();
            string? cursor = null;
            do
            {
                var page = await _owner.GetAsync($"{Rows}?sort={sort}&limit=2&cursor={cursor}".Replace("&cursor=", cursor is null ? "" : "&cursor=", StringComparison.Ordinal));
                Assert.Equal(cursor is null ? "7" : null, Header(page, ListCalls.TotalCount));
                parts.Add(Codes(page));
                cursor = Header(page, ListCalls.NextCursor);
            }
            while (cursor is not null);
            Assert.Equal((sort, whole), (sort, string.Join(' ', parts)));
            Assert.Equal(4, parts.Count);
        }
    }

    [Fact]
    public async Task A_new_row_does_not_move_the_next_page()
    {
        var first = await _owner.GetAsync($"{Rows}?limit=3");
        await AddAsync(TestDatabase.Volt, Make("A8", 1, 1, null, Noon));
        var cursor = Header(first, ListCalls.NextCursor);
        Assert.Equal("A4 A3 A2", Codes(await _owner.GetAsync($"{Rows}?limit=3&cursor={cursor}")));
        var other = await _owner.GetAsync($"{Rows}?sort=code&cursor={cursor}");
        Assert.Equal((422, "other_sort"), (other.Status, other.Body.GetProperty("fields").GetProperty("cursor").GetString()));
    }

    [Fact]
    public async Task The_list_tells_the_screen_what_this_person_has()
    {
        var info = (await _owner.GetAsync(List)).Body;
        var columns = info.GetProperty("columns").EnumerateArray().ToDictionary(c => c.GetProperty("key").GetString()!, c => c.GetProperty("kind").GetString());
        Assert.Equal(["code", "note", "cod", "pieces", "due", "booked", "fragile", "state"], columns.Keys);
        Assert.Equal(("text", "number", "date", "time", "yes_no", "choice"), (columns["code"], columns["cod"], columns["due"], columns["booked"], columns["fragile"], columns["state"]));
        Assert.Equal((2, true), (info.GetProperty("actions").GetArrayLength(), info.GetProperty("canExport").GetBoolean()));

        await WithoutAsync("parcel.close", async () => Assert.Equal(1, (await _owner.GetAsync(List)).Body.GetProperty("actions").GetArrayLength()));
        await WithoutAsync("parcel.export", async () =>
        {
            Assert.False((await _owner.GetAsync(List)).Body.GetProperty("canExport").GetBoolean());
            Assert.Equal((403, "not_allowed"), Result(await _owner.GetAsync($"{List}/export")));
        });
        await WithoutAsync("parcel.view", async () =>
        {
            foreach (var path in new[] { Rows, List, $"{List}/export", Views })
            {
                Assert.Equal((403, "not_allowed"), Result(await _owner.GetAsync(path)));
            }

            Assert.Equal((403, "not_allowed"), Result(await RunAsync("deliver", await IdAsync("A2"))));
        });
        Assert.Equal((404, "not_found"), Result(await _owner.GetAsync("/api/app/lists/no_such_list")));
    }

    [Fact]
    public async Task A_personal_field_is_nowhere_even_when_the_module_forgot_it()
    {
        Assert.Equal("", Codes(await _owner.GetAsync($"{Rows}?q={Uri.EscapeDataString(Secret)}")));
        var asked = await _owner.GetAsync($"{List}/export?format=csv&columns=code,customer");
        Assert.Equal((422, "unknown_column"), (asked.Status, asked.Body.GetProperty("fields").GetProperty("columns").GetString()));
        Assert.DoesNotContain(Secret, await TextAsync(await _owner.GetAsync($"{List}/export?format=csv")), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_csv_file_has_the_same_rows_and_runs_no_formula()
    {
        var answer = await _owner.GetAsync($"{List}/export?format=csv&sort=code&columns=code,note,cod,due,booked,fragile,state");
        var bytes = await answer.Raw.Content.ReadAsByteArrayAsync();
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        Assert.Matches(@"^test_parcels-\d{4}-\d\d-\d\d\.csv$", answer.Raw.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal(
            [
                "الكود,ملحوظة,المبلغ,الميعاد,اتسجلت,قابلة للكسر,الحالة",
                "A1,'=1+1,10,2026-03-05,2026-03-01 12:00,لأ,جديدة",
                "A2,,,,2026-03-01 00:00,لأ,في الطريق",
                "A3,فيها 100% خصم,10,2026-03-06,2026-02-28 23:59,أيوه,جديدة",
                "A4,,250.5,,2026-03-02 00:00,لأ,اتسلمت",
                "A5,\"a, \"\"b\"\"\",,2026-03-05,2026-04-24 01:00,لأ,في الطريق",
                "A6,,-5,2026-01-01,2026-04-23 23:59,لأ,جديدة",
                "A7,a_b,0,,2026-03-01 12:00,لأ,في الطريق",
                "",
            ],
            Encoding.UTF8.GetString(bytes[3..]).Split("\r\n"));
        Assert.Equal("7 · csv", await LastExportAsync());

        var english = await _owner.SendAsync(new HttpRequestMessage(HttpMethod.Get, $"{List}/export?format=csv&code=A2&columns=state,fragile") { Headers = { { "Accept-Language", "en" } } });
        Assert.Equal("State,Fragile\r\nOn the way,No\r\n", await TextAsync(english));
        Assert.Equal((422, "not_valid"), Result(await _owner.GetAsync($"{List}/export?format=pdf")));
    }

    [Fact]
    public async Task An_excel_file_has_real_numbers_and_dates()
    {
        var answer = await _owner.GetAsync($"{List}/export?sort=code&cod.filled");
        Assert.Equal(200, answer.Status);
        using var book = new XLWorkbook(await answer.Raw.Content.ReadAsStreamAsync());
        var sheet = book.Worksheet(1);
        Assert.Equal(("شحنات", true, 6), (sheet.Name, sheet.RightToLeft, sheet.LastRowUsed()!.RowNumber()));
        // «fragile» is not shown at the start, so it is not in the file.
        Assert.Equal(["الكود", "ملحوظة", "المبلغ", "القطع", "الميعاد", "اتسجلت", "الحالة"], sheet.Row(1).CellsUsed().Select(c => c.GetString()));
        Assert.Equal(("=1+1", false, 10d), (sheet.Cell("B2").GetString(), sheet.Cell("B2").HasFormula, sheet.Cell("C2").GetDouble()));
        Assert.Equal((new DateTime(2026, 3, 5), new DateTime(2026, 3, 1, 12, 0, 0)), (sheet.Cell("E2").GetDateTime(), sheet.Cell("F2").GetDateTime()));
        Assert.Equal("5 · xlsx", await LastExportAsync());
    }

    [Fact]
    public async Task A_file_that_is_too_large_is_refused_and_never_cut()
    {
        var api = await database.StartApiAsync(Routes, s =>
        {
            ParcelList.AddTo(s);
            s.Configure<ListSettings>(l => (l.MaxExportRows, l.MaxPageSize, l.MaxBulkRecords) = (6, 3, 1));
        });
        var owner = await api.SignInAsync(database.User(TestDatabase.Volt));
        owner.Company = TestDatabase.Volt;
        Assert.Equal((422, "too_many_rows"), Result(await owner.GetAsync($"{List}/export")));
        Assert.Equal(200, (await owner.GetAsync($"{List}/export?code.ne=A1")).Status);
        Assert.Equal("A7 A6 A5", Codes(await owner.GetAsync($"{Rows}?limit=100")));
        Assert.Equal((422, "not_valid"), Result(await owner.PostAsync($"{List}/actions/deliver", new { ids = new[] { "1", "2" } })));
    }

    [Fact]
    public async Task One_refused_record_does_not_stop_the_others_and_leaves_nothing_half_done()
    {
        var (way, done, old) = (await IdAsync("A2"), await IdAsync("A4"), await IdAsync("A5"));
        var neighbour = await IdAsync("N1", TestDatabase.Neighbour);
        var answer = await RunAsync("deliver", way, done, neighbour, old, way);
        Assert.Equal(["done", "refused not_valid", "refused not_found", "done"], Lines(answer));
        Assert.Equal("A5 A4 A2", Codes(await _owner.GetAsync($"{Rows}?state=delivered")));
        Assert.Equal("A5 A2", Codes(await _owner.GetAsync($"{Rows}?note=bulk")));

        // Again: nothing happens twice.
        Assert.Equal(["refused not_valid", "refused not_valid"], Lines(await RunAsync("deliver", way, old)));
        Assert.Equal((404, "not_found"), Result(await RunAsync("no_such_action", way)));
        Assert.Equal((422, "not_valid"), Result(await RunAsync("deliver")));
        await WithoutAsync("parcel.deliver", async () => Assert.Equal((403, "not_allowed"), Result(await RunAsync("deliver", way))));
    }

    [Fact]
    public async Task A_fault_stops_the_work_and_says_what_was_done()
    {
        var (fine, fault, after) = (await IdAsync("A2"), await IdAsync("A3"), await IdAsync("A5"));
        Assert.Equal(["done", "refused unexpected", "not_run"], Lines(await RunAsync("deliver", fine, fault, after)));
        Assert.Equal("A2", Codes(await _owner.GetAsync($"{Rows}?note=bulk")));
    }

    [Fact]
    public async Task A_read_only_visit_runs_no_action_and_saves_no_view()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt, _services, new RecordId(77), readOnly: true);
        var lists = scope.ServiceProvider.GetRequiredService<ListService>();
        var id = await IdAsync("A2");
        Assert.Empty((await lists.InfoAsync(ParcelList.ListKey, default)).Actions);
        await Assert.ThrowsAsync<Kernel.Errors.DomainException>(() => lists.RunAsync(ParcelList.ListKey, "deliver", [id], null, default));
        await Assert.ThrowsAsync<Kernel.Errors.DomainException>(() => lists.SaveViewAsync(ParcelList.ListKey, null, new SavedViewInput("x", false, null, null, null), default));
    }

    [Fact]
    public async Task A_saved_view_opens_with_its_filters_order_and_columns()
    {
        var saved = await _owner.PostAsync(Views, new { name = " للتحصيل ", filters = new Dictionary<string, object> { ["state"] = new[] { "on_the_way", "new" }, ["cod.gte"] = 0 }, columns = new[] { "cod", "code" }, sort = "-cod" });
        Assert.Equal((201, "للتحصيل", false, true), (saved.Status, Text(saved, "name"), saved.Body.GetProperty("shared").GetBoolean(), saved.Body.GetProperty("canChange").GetBoolean()));
        var id = Text(saved, "id");
        Assert.Equal("A3 A1 A7", Codes(await _owner.GetAsync($"{Rows}?view={id}")));
        // What is in the address wins.
        Assert.Equal("A1 A3", Codes(await _owner.GetAsync($"{Rows}?view={id}&sort=code&cod.gte=1")));
        Assert.Equal("المبلغ,الكود\r\n10,A3\r\n10,A1\r\n0,A7\r\n", await TextAsync(await _owner.GetAsync($"{List}/export?format=csv&view={id}")));

        Assert.Equal((422, "name_used"), Result(await _owner.PostAsync(Views, new { name = "للتحصيل", filters = new { } })));
        var changed = await PutAsync(_owner, id, new { name = "جديد", filters = new { } });
        Assert.Equal((200, "جديد", JsonValueKind.Null), (changed.Status, Text(changed, "name"), changed.Body.GetProperty("sort").ValueKind));
        Assert.Equal(204, (await DeleteAsync(_owner, id)).Status);
        Assert.DoesNotContain((await _owner.GetAsync(Views)).Body.EnumerateArray(), v => v.GetProperty("id").GetString() == id);
        Assert.Equal((404, "not_found"), Result(await _owner.GetAsync($"{Rows}?view={id}")));
    }

    [Fact]
    public async Task A_view_that_would_not_open_is_not_saved()
    {
        async Task RefusedAsync(string field, object body)
        {
            var answer = await _owner.PostAsync(Views, body);
            Assert.Equal(422, answer.Status);
            Assert.True(answer.Body.GetProperty("fields").TryGetProperty(field, out _), answer.Body.GetRawText());
        }

        await RefusedAsync("name", new { name = " ", filters = new { } });
        await RefusedAsync("name", new { name = new string('x', 101), filters = new { } });
        await RefusedAsync("nope", new { name = "x", filters = new { nope = "1" } });
        await RefusedAsync("state", new { name = "x", filters = new { state = "lost" } });
        await RefusedAsync("state", new { name = "x", filters = new { state = new { a = 1 } } });
        await RefusedAsync("columns", new { name = "x", filters = new { }, columns = new[] { "customer" } });
        await RefusedAsync("sort", new { name = "x", filters = new { }, sort = "nope" });
    }

    [Fact]
    public async Task A_person_sees_their_own_views_and_the_shared_ones()
    {
        var ids = new List<string>();
        var stranger = new RecordId(77);
        await using (var scope = await database.InAsync(TestDatabase.Volt, _services, stranger))
        {
            var lists = scope.ServiceProvider.GetRequiredService<ListService>();
            foreach (var (name, shared) in new[] { ("private", false), ("shared", true) })
            {
                ids.Add((await lists.SaveViewAsync(ParcelList.ListKey, null, new SavedViewInput(name, shared, null, null, null), default)).Id.ToString());
            }
        }

        Assert.Equal((404, "not_found"), Result(await _owner.GetAsync($"{Rows}?view={ids[0]}")));
        Assert.Equal((404, "not_found"), Result(await PutAsync(_owner, ids[0], new { name = "x", filters = new { } })));
        Assert.Equal((404, "not_found"), Result(await DeleteAsync(_owner, ids[0])));
        await WithoutAsync("saved_view.share", async () =>
        {
            var seen = Assert.Single((await _owner.GetAsync(Views)).Body.EnumerateArray());
            Assert.Equal(("shared", false), (seen.GetProperty("name").GetString(), seen.GetProperty("canChange").GetBoolean()));
            Assert.Equal((403, "not_allowed"), Result(await PutAsync(_owner, ids[1], new { name = "x", shared = true, filters = new { } })));
            Assert.Equal((403, "not_allowed"), Result(await DeleteAsync(_owner, ids[1])));
            Assert.Equal((403, "not_allowed"), Result(await _owner.PostAsync(Views, new { name = "mine", shared = true, filters = new { } })));
        });

        // The right to share changes it. It stays the view of its owner.
        Assert.Equal(200, (await PutAsync(_owner, ids[1], new { name = "better", shared = true, filters = new { } })).Status);
        await using var neighbour = await database.InAsync(TestDatabase.Neighbour, _services, stranger);
        Assert.Empty(await neighbour.ServiceProvider.GetRequiredService<ListService>().ViewsAsync(ParcelList.ListKey, default));
    }

    [Fact]
    public void A_list_with_a_mistake_never_opens()
    {
        static ListColumn Make<TValue>(System.Linq.Expressions.Expression<Func<Parcel, TValue>> value) => Reach<TValue>.Make(value);
        Assert.Throws<InvalidOperationException>(() => new ListColumnRules(Make(p => p.State)));
        Assert.Throws<InvalidOperationException>(() => new ListColumnRules(Make(p => p.RowVersion)));
        Assert.True(new ListColumnRules(Make(p => (p.Customer ?? "") + p.Code)).IsPersonal);
    }

    private abstract class Reach<TValue> : ListSource<Parcel>
    {
        public static ListColumn Make(System.Linq.Expressions.Expression<Func<Parcel, TValue>> value) => Column("x", new Text2("x", "x"), value);
    }

    private static void Routes(IEndpointRouteBuilder routes) => routes.MapGet(Rows, async (HttpRequest request, ILists lists, CancellationToken ct) =>
        (await lists.PageAsync<Parcel>(ParcelList.ListKey, request.ReadListQuery(), ct)).ToAnswer(request.HttpContext.Response));

    private static Parcel Make(string code, decimal? cod, int pieces, DateOnly? due, DateTime booked, string? note = null, bool fragile = false, ParcelState state = ParcelState.New) =>
        new() { Code = code, Cod = cod, Pieces = pieces, DueOn = due, BookedAt = booked, Note = note, IsFragile = fragile, State = state, Customer = Secret };

    private async Task AddAsync(string company, params Parcel[] parcels)
    {
        await using var scope = await database.InAsync(company, _services);
        var db = scope.ServiceProvider.GetRequiredService<ParcelContext>();
        var ids = scope.ServiceProvider.GetRequiredService<IRecordIdMaker>();
        foreach (var p in parcels)
        {
            db.Add(new Parcel { Id = ids.Next(), Code = p.Code, Cod = p.Cod, Pieces = p.Pieces, DueOn = p.DueOn, BookedAt = p.BookedAt, Note = p.Note, IsFragile = p.IsFragile, State = p.State, Customer = p.Customer });
        }

        await db.SaveChangesAsync();
    }

    private async Task<RecordId> IdAsync(string code, string company = TestDatabase.Volt)
    {
        await using var scope = await database.InAsync(company, _services);
        return (await scope.ServiceProvider.GetRequiredService<ParcelContext>().Parcels.SingleAsync(p => p.Code == code)).Id;
    }

    private async Task WithoutAsync(string permission, Func<Task> work)
    {
        database.Permissions.Deny(permission);
        try
        {
            await work();
        }
        finally
        {
            database.Permissions.Allow(permission);
        }
    }

    private async Task<string?> LastExportAsync()
    {
        await using var db = await database.AsAppAsync("shared");
        await db.EnterAsync(await database.TenantIdAsync(TestDatabase.Volt));
        return (string?)await db.AskAsync($"select top 1 RecordLabel from aud.AuditEntry where Action = 'export' and RecordKind = '{ParcelList.ListKey}' order by Id desc");
    }

    private Task<Answer> RunAsync(string action, params RecordId[] ids) => _owner.PostAsync($"{List}/actions/{action}", new { ids, input = new { note = "bulk" } });

    private static Task<Answer> PutAsync(Browser browser, string id, object body) =>
        browser.SendAsync(new HttpRequestMessage(HttpMethod.Put, $"{Views}/{id}") { Content = JsonContent.Create(body) });

    private static Task<Answer> DeleteAsync(Browser browser, string id) => browser.SendAsync(new HttpRequestMessage(HttpMethod.Delete, $"{Views}/{id}"));

    private static string Codes(Answer answer) => answer.Status == 200
        ? string.Join(' ', answer.Body.EnumerateArray().Select(p => p.GetProperty("code").GetString()))
        : $"{answer.Status} {answer.Body}";

    private static string[] Lines(Answer answer) => [.. answer.Body.EnumerateArray().Select(l => $"{l.GetProperty("state").GetString()} {l.GetProperty("code").GetString()}".Trim())];

    private static string? Header(Answer answer, string name) => answer.Raw.Headers.TryGetValues(name, out var values) ? values.Single() : null;

    private static string Text(Answer answer, string name) => answer.Body.GetProperty(name).GetString()!;

    private static async Task<string> TextAsync(Answer answer) => (await answer.Raw.Content.ReadAsStringAsync()).TrimStart('\uFEFF');

    private static (int, string?) Result(Answer answer) => (answer.Status, answer.Code);
}
