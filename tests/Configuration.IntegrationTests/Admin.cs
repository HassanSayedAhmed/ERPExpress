using System.Text.Json;
using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.TestKits;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.IntegrationTests;

/// <summary>What people do with settings, each time in a call of its own, as from a browser.</summary>
internal sealed class Person(TestDatabase db, string company = TestDatabase.PlatformCompany, long userId = 501, IServiceProvider? services = null)
{
    public const string Reason = "طلب من العميل";

    public Task<ChangePreview> PreviewAsync(ChangeInput input) => InCallAsync(s => s.PreviewAsync(input));

    public Task<SavedChange> SaveAsync(string token, string reason = Reason, OutOfRangeChoice? outOfRange = null) =>
        InCallAsync(s => s.SaveAsync(token, reason, outOfRange));

    public Task<SavedChange> CancelAsync(SavedChange change, int? tenantId, string reason = Reason) => InCallAsync(s => s.CancelAsync(change.Id, tenantId, reason));

    public async Task<SavedChange> ChangeAsync(ChangeInput input) => await SaveAsync((await PreviewAsync(input)).PreviewToken);

    public Task<SavedChange> SetAsync<T>(SettingKey<T> key, SettingLevel level, T value, int? tenantId = null, string? scopeId = null, DateTime? from = null) =>
        ChangeAsync(new ChangeInput([ChangeItem.Set(key, level, value) with { ScopeId = scopeId }], tenantId, from));

    /// <summary>«ارجع للموروث», «قفل» and «فك القفل», with a value or without.</summary>
    public Task<SavedChange> DoAsync<T>(ChangeOp op, SettingKey<T> key, SettingLevel level, int? tenantId = null, string? scopeId = null, object? value = null, DateTime? from = null) =>
        ChangeAsync(new ChangeInput([new ChangeItem(op, key.Key, level) { ScopeId = scopeId, Value = value is null ? null : SettingJson.Write(value) }], tenantId, from));

    private async Task<T> InCallAsync<T>(Func<ChangeService, Task<T>> work)
    {
        await using var scope = await db.InAsync(company, services, new RecordId(userId));
        return await work(scope.ServiceProvider.GetRequiredService<ChangeService>());
    }
}

internal static class Asking
{
    /// <summary>What the admin sees about one setting at one place.</summary>
    public static async Task<ValueExplained> ExplainAsync<T>(this TestDatabase db, SettingKey<T> key, AskedPlace place)
    {
        await using var scope = await db.InAsync(TestDatabase.PlatformCompany, userId: new RecordId(501));
        return await scope.ServiceProvider.GetRequiredService<ExplainValue>().FindAsync(key.Key, place);
    }

    /// <summary>Puts a company on a contract profile or a business type with this one value, or with none.</summary>
    public static async Task PutOnAsync<T>(this TestDatabase db, int tenantId, SetKind kind, SettingKey<T> key, T? value, bool isLocked = false)
    {
        await using var scope = await db.InAsync(TestDatabase.PlatformCompany);
        await scope.ServiceProvider.PutOnAsync(tenantId, kind, key.Key, value is null ? null : SettingJson.Write(value).GetRawText(), isLocked, db.Clock.UtcNow.AddSeconds(-1));
        await scope.ServiceProvider.GetRequiredService<SettingsCache>().ReadAgainAsync(null);
    }

    /// <summary>The value for a company, asked as a job of that company asks.</summary>
    public static async Task<T> ValueAsync<T>(this TestDatabase db, string company, SettingKey<T> key, IServiceProvider? services = null)
    {
        await using var scope = await db.InAsync(company, services);
        return await scope.ServiceProvider.GetRequiredService<ISettings>().GetAsync(key);
    }

    public static async Task<IReadOnlyList<Option>> OptionsAsync(this TestDatabase db, string company, string list, IServiceProvider? services = null)
    {
        await using var scope = await db.InAsync(company, services);
        return await scope.ServiceProvider.GetRequiredService<ISettings>().GetOptionsAsync(list);
    }

    public static async Task<DomainException> RefusedAsync(ErrorCode code, Func<Task> work)
    {
        var refusal = await Assert.ThrowsAsync<DomainException>(work);
        Assert.Equal(code.Code, refusal.Code.Code);
        return refusal;
    }

    /// <summary>Asks the platform store.</summary>
    public static async Task<long> CountAsync(this TestDatabase db, string sql)
    {
        await using var admin = await db.AsAdminAsync("platform");
        return Convert.ToInt64(await admin.AskAsync(sql), System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Asks the shared store as one company. The wall hides every row from a question without a company, also from the owner of the database.</summary>
    public static async Task<long> CountInAsync(this TestDatabase db, int company, string sql)
    {
        await using var admin = await db.AsAdminAsync("shared");
        await admin.EnterAsync(company);
        return Convert.ToInt64(await admin.AskAsync(sql), System.Globalization.CultureInfo.InvariantCulture);
    }

    public static string Raw(this JsonElement? value) => value!.Value.GetRawText();
}
