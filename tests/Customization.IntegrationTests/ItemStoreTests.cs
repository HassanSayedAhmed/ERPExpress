using System.Text.Json;
using Erp.Customization.Contracts;
using Erp.Customization.Items;
using Erp.Kernel.Errors;
using Erp.TestKits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Customization.IntegrationTests;

/// <summary>T038: draft, publish, and a published version that never changes.</summary>
public sealed class ItemStoreTests(TestDatabase database)
{
    [Fact]
    public async Task A_draft_is_not_seen_until_it_is_published_and_old_records_keep_the_old_version()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var items = Items(scope);
        await items.SaveDraftAsync(NoteType.Kind, "life", NoteType.Body("1"), null);
        Assert.Null(await items.FindAsync(NoteType.Kind, "life"));
        Assert.DoesNotContain(await items.ListAsync(NoteType.Kind), i => i.Key == "life");

        var first = await items.PublishAsync(NoteType.Kind, "life", "أول نشر");
        var then = database.Clock.UtcNow;
        database.Clock.Add(TimeSpan.FromHours(1));
        await items.SaveDraftAsync(NoteType.Kind, "life", NoteType.Body("2"), null);
        Assert.Equal("1", Text(await items.FindAsync(NoteType.Kind, "life")));

        var second = await items.PublishAsync(NoteType.Kind, "life", "تعديل");
        Assert.Equal((1, 2), (first.VersionNo, second.VersionNo));
        Assert.Equal("2", Text(await items.FindAsync(NoteType.Kind, "life")));
        Assert.Equal("1", Text(await items.FindAsync(NoteType.Kind, "life", then)));
        Assert.Equal("2", Text(Assert.Single(await items.ListAsync(NoteType.Kind), i => i.Key == "life")));
        Assert.Null(await items.FindDraftAsync(NoteType.Kind, "life"));
    }

    [Fact]
    public async Task A_published_version_never_changes()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var saved = await Items(scope).ApplyAsync(NoteType.Kind, "fixed", NoteType.Body("1"), "تجربة");
        await using var other = await database.InAsync(TestDatabase.Volt);
        var db = other.ServiceProvider.GetRequiredService<CustomizationContext>();
        var version = await db.Versions.SingleAsync(v => v.Id == saved.VersionId);
        version.Body = "{}";
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
        db.Remove(await db.Versions.SingleAsync(v => v.Id == saved.VersionId));
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task The_second_of_two_people_is_refused()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var seen = await Items(scope).SaveDraftAsync(NoteType.Kind, "two", NoteType.Body("1"), null);
        await Items(scope).SaveDraftAsync(NoteType.Kind, "two", NoteType.Body("2"), seen.RowVersion);
        var refusal = await Assert.ThrowsAsync<DomainException>(() => Items(scope).SaveDraftAsync(NoteType.Kind, "two", NoteType.Body("3"), seen.RowVersion));
        Assert.Equal(ErrorCode.ChangedByOther, refusal.Code);
        Assert.NotNull(refusal.ChangedAt);
    }

    /// <summary>A key sent as nvarchar locked every item of the company, and then two saves could stop each other (SqlCode).</summary>
    [Fact]
    public async Task A_person_who_saves_one_item_does_not_stop_the_others()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        foreach (var key in new[] { "wait-1", "wait-2", "wait-3" })
        {
            await Items(scope).SaveDraftAsync(NoteType.Kind, key, NoteType.Body("1"), null);
        }

        await scope.ServiceProvider.GetRequiredService<CustomizationContext>().Session.InTransactionAsync(async ct =>
        {
            var seen = await Items(scope).FindDraftAsync(NoteType.Kind, "wait-2", ct);
            await Items(scope).SaveDraftAsync(NoteType.Kind, "wait-2", NoteType.Body("2"), seen!.RowVersion, ct);
            foreach (var key in new[] { "wait-1", "wait-3" })
            {
                await using var other = await database.InAsync(TestDatabase.Volt);
                var before = await Items(other).FindDraftAsync(NoteType.Kind, key, ct);
                await Items(other).SaveDraftAsync(NoteType.Kind, key, NoteType.Body("2"), before!.RowVersion, ct).WaitAsync(TimeSpan.FromSeconds(10), ct);
            }
        });
    }

    [Fact]
    public async Task Wrong_data_an_unknown_type_an_archived_key_and_a_missing_reason_are_refused()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var items = Items(scope);
        async Task<ErrorCode> RefusedAsync(Func<Task> call) => (await Assert.ThrowsAsync<DomainException>(call)).Code;

        Assert.Equal(ErrorCode.NotValid, await RefusedAsync(() => items.SaveDraftAsync(NoteType.Kind, "bad", NoteType.Body(""), null)));
        Assert.Equal(ErrorCode.NotValid, await RefusedAsync(() => items.SaveDraftAsync(NoteType.Kind, "bad", JsonSerializer.SerializeToElement(5), null)));
        Assert.Equal(ErrorCode.NotFound, await RefusedAsync(() => items.ListAsync("no_such_type")));
        Assert.Equal(ErrorCode.ReasonNeeded, await RefusedAsync(() => items.ApplyAsync(NoteType.Kind, "bad", NoteType.Body("1"), " ")));

        await items.ApplyAsync(NoteType.Kind, "gone", NoteType.Body("1"), "تجربة");
        await items.ArchiveAsync(NoteType.Kind, "gone", "تجربة");
        Assert.Equal(ErrorCode.NotValid, await RefusedAsync(() => items.SaveDraftAsync(NoteType.Kind, "gone", NoteType.Body("2"), null)));
        Assert.Equal("1", Text(await items.FindAsync(NoteType.Kind, "gone"))); // An old record still reads it.
    }

    [Fact]
    public async Task The_same_meaning_has_the_same_hash()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var a = await Items(scope).ApplyAsync(NoteType.Kind, "hash-a", JsonDocument.Parse("""{ "text": "x", "more": [1, 2] }""").RootElement, "تجربة");
        var b = await Items(scope).ApplyAsync(NoteType.Kind, "hash-b", JsonDocument.Parse("""{"more":[1,2],"text":"x"}""").RootElement, "تجربة");
        Assert.Equal(a.BodyHash, b.BodyHash);
    }

    [Fact]
    public async Task Each_company_has_its_own_items_with_the_same_key()
    {
        foreach (var company in new[] { TestDatabase.Volt, TestDatabase.Neighbour, TestDatabase.StyleCorner })
        {
            await using var scope = await database.InAsync(company);
            await Items(scope).ApplyAsync(NoteType.Kind, "same-key", NoteType.Body(company), "تجربة");
        }

        await using var volt = await database.InAsync(TestDatabase.Volt);
        Assert.Equal(TestDatabase.Volt, Text(await Items(volt).FindAsync(NoteType.Kind, "same-key")));
    }

    private static IConfigItems Items(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<IConfigItems>();

    private static string? Text(ConfigItemInfo? item) => item?.Body.GetProperty("text").GetString();
}
