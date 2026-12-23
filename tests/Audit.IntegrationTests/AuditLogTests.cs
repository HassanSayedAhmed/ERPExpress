using Erp.Access.Data.Platform;
using Erp.Access.SignIn;
using Erp.Audit.Data;
using Erp.Customization.Contracts;
using Erp.Customization.Items;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Auditing;
using Erp.Platform.Data;
using Erp.TestKits;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Erp.Audit.IntegrationTests;

/// <summary>T014, quickstart 17 to 19.</summary>
public sealed class AuditLogTests(TestDatabase database)
{
    private sealed class BrokenRecorder : IChangeRecorder
    {
        public Task RecordAsync(StoreContext context, IReadOnlyList<EntityEntry> changes, CancellationToken ct) => throw new IOException("The log cannot be written.");
    }

    [Fact]
    public async Task If_the_line_fails_the_change_fails()
    {
        await using var broken = database.NewServices(s => s.Replace(ServiceDescriptor.Scoped<IChangeRecorder, BrokenRecorder>())).BuildServiceProvider();
        await using (var scope = await database.InAsync(TestDatabase.Volt, broken))
        {
            await Assert.ThrowsAsync<IOException>(() => Items(scope).SaveDraftAsync(NoteType.Kind, "no-log", NoteType.Body("x"), null));
        }

        await using var after = await database.InAsync(TestDatabase.Volt);
        Assert.False(await after.ServiceProvider.GetRequiredService<CustomizationContext>().Items.AnyAsync(i => i.Key == "no-log"));
    }

    [Fact]
    public async Task A_change_leaves_who_what_before_after_and_why()
    {
        var user = new RecordId(4242);
        await using var scope = await database.InAsync(TestDatabase.Volt, userId: user);
        await Items(scope).ApplyAsync(NoteType.Kind, "who", NoteType.Body("القديم"), "أول نسخة");
        await Items(scope).ArchiveAsync(NoteType.Kind, "who", "مبقاش مستخدم");

        var lines = await scope.ServiceProvider.GetRequiredService<AuditContext>().Entries
            .Where(e => e.RecordKind == "config_item" && e.RecordLabel == "who").OrderBy(e => e.Id).ToListAsync();
        Assert.Equal(["create", "change"], lines.Select(l => l.Action));
        Assert.All(lines, l => Assert.Equal(user, l.ActorId));
        Assert.Equal("مبقاش مستخدم", lines[1].Reason);
        Assert.Contains("\"State\":{\"before\":\"Active\",\"after\":\"Archived\"}", lines[1].Changes!.Replace(" ", "", StringComparison.Ordinal), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("shared", "AuditEntry")]
    [InlineData("shared", "AuditSeal")]
    [InlineData("platform", "AuditEntry")]
    [InlineData("platform", "AuditSeal")]
    public async Task The_database_refuses_to_change_or_delete_a_line(string store, string table)
    {
        await using var db = await database.AsAppAsync(store);
        const int NoPermission = 229;
        Assert.Equal(NoPermission, (await Assert.ThrowsAsync<SqlException>(() => db.AskAsync($"delete aud.{table}"))).Number);
        var column = table == "AuditEntry" ? "Action" : "Hash";
        Assert.Equal(NoPermission, (await Assert.ThrowsAsync<SqlException>(() => db.AskAsync($"update aud.{table} set {column} = 'x'"))).Number);
        await Assert.ThrowsAsync<SqlException>(() => db.AskAsync($"truncate table aud.{table}"));
        Assert.Equal(NoPermission, (await Assert.ThrowsAsync<SqlException>(() => db.AskAsync(store == "platform" ? "update aud.RecordHistory set Field = 'x'" : "update evt.BusinessEvent set Type = 'x'"))).Number);
    }

    [Fact]
    public async Task A_personal_field_leaves_only_its_name_and_a_reference()
    {
        const string Phone = "01012345678";
        const string Name = "منى التجريبية";
        await using var scope = database.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<InvitationService>()
            .InviteAsync(new NewPerson(Name, "mona@example.test", Phone), await database.TenantIdAsync(TestDatabase.Volt), null, TimeSpan.FromHours(1));
        var user = await scope.ServiceProvider.GetRequiredService<PeopleContext>().Users.SingleAsync(u => u.Phone == "201012345678");
        user.Phone = "201099999999";
        await scope.ServiceProvider.GetRequiredService<PeopleContext>().SaveChangesAsync();

        // The raw table, as the administrator sees it: every column of every line.
        await using var admin = await database.AsAdminAsync("platform");
        foreach (var secret in new[] { "1012345678", "1099999999", Name, "mona@" })
        {
            Assert.Equal(0, await admin.AskAsync($"select count(*) from (select (select e.* for json path) j from aud.AuditEntry e) x where j like N'%{secret}%'"));
        }

        var log = scope.ServiceProvider.GetRequiredService<PlatformAuditContext>();
        var line = await log.Entries.SingleAsync(e => e.RecordKind == "user" && e.RecordId == user.Id && e.Action == "change");
        Assert.Contains("\"Phone\"", line.Changes, StringComparison.Ordinal);
        var history = await log.History.SingleAsync(h => h.AuditEntryId == line.Id);
        Assert.Equal(("Phone", "201012345678", "201099999999"), (history.Field, history.OldValue, history.NewValue));
        Assert.Contains(history.Id.ToString(), line.Changes, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_reason_with_a_phone_number_is_refused_and_nothing_is_saved()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var refusal = await Assert.ThrowsAsync<DomainException>(() => Items(scope).ApplyAsync(NoteType.Kind, "phone", NoteType.Body("x"), "العميل طلب، رقمه ٠١٠ ١٢٣٤ ٥٦٧٨"));
        Assert.Equal(ErrorCode.PhoneInReason, refusal.Code);
        Assert.False(await scope.ServiceProvider.GetRequiredService<CustomizationContext>().Items.AnyAsync(i => i.Key == "phone"));
    }

    [Theory]
    [InlineData("01012345678")]
    [InlineData("كلمه على 010-1234-5678 النهارده")]
    [InlineData("+20 10 1234 5678")]
    [InlineData("0020 1012345678")]
    [InlineData("٠١٢٣٤٥٦٧٨٩٠")]
    [InlineData("+966 50 123 4567")]
    [InlineData("966501234567")]
    [InlineData("0501234567")]
    [InlineData("(02) 2345 6789")]
    [InlineData("+1 (212) 555-0100")]
    [InlineData("1012345678")]
    public void These_are_phone_numbers(string text) => Assert.True(ReasonCheck.HasPhone(text));

    [Theory]
    [InlineData("تعديل بتاريخ 2026-12-23")]
    [InlineData("من 01-12-2026 لـ 31/12/2026")]
    [InlineData("المبلغ 1,250,000 ج.م")]
    [InlineData("فاتورة رقم 100045")]
    [InlineData("اتفاق مع المالك على 15 % خصم")]
    [InlineData("SO-2026-000123")]
    public void These_are_not(string text) => Assert.False(ReasonCheck.HasPhone(text));

    private static IConfigItems Items(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<IConfigItems>();
}
