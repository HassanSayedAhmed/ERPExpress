using System.Security.Cryptography;
using Erp.Access.SignIn;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Tenancy.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Migrator;

/// <summary>A person of the test data. The second factor is the text that an authenticator app takes.</summary>
public sealed record TestUser(string Company, string Login, string Password, string? SecondFactor);

public sealed record FirstCompany(string Code, string NameAr, string NameEn, string Market, string Country, string Currency, string TimeZone);

/// <summary>Writes starting data through the same services that the app uses.</summary>
public sealed class Seeder(IServiceProvider provider)
{
    /// <summary>The companies of quickstart "Prepare".</summary>
    public async Task<IReadOnlyList<TestUser>> SeedTestAsync(CancellationToken ct = default)
    {
        await AddStoreAsync(DatabaseSet.SharedStore, DataStoreKind.Shared, ct);
        await AddStoreAsync(DatabaseSet.DedicatedStore, DataStoreKind.Dedicated, ct);
        await AddCompanyAsync(new("platform", "المنصة", "Platform", "eg", "EG", "EGP", "Africa/Cairo"), TenantKind.Platform, DatabaseSet.SharedStore, ct);
        await AddCompanyAsync(new("volt", "فولت", "Volt", "eg", "EG", "EGP", "Africa/Cairo"), TenantKind.Client, DatabaseSet.SharedStore, ct);
        await AddCompanyAsync(new("stylecorner", "ستايل كورنر", "Style Corner", "sa", "SA", "SAR", "Asia/Riyadh"), TenantKind.Client, DatabaseSet.DedicatedStore, ct);
        return
        [
            await AddUserAsync("platform", "مدير المنصة", "admin@platform.test", ct),
            await AddUserAsync("volt", "صاحب فولت", "owner@volt.test", ct),
            await AddUserAsync("stylecorner", "صاحب ستايل كورنر", "owner@stylecorner.test", ct),
        ];
    }

    /// <summary>
    /// For a new server: the platform's own company and one admin. Gives the code of the invitation. The admin sets the
    /// password with it, and the second factor at the first sign-in, so no password is ever printed.
    /// </summary>
    public async Task<string> AddFirstAdminAsync(FirstCompany company, string store, NewPerson admin, TimeSpan validFor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(company);
        await using (var scope = provider.CreateAsyncScope())
        {
            if (await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindPlatformAsync(ct) is { } there && there.Place.Code != company.Code)
            {
                throw new InvalidOperationException($"The platform's own company is here already: {there.Place.Code}.");
            }
        }

        await AddStoreAsync(store, DataStoreKind.Shared, ct);
        await AddCompanyAsync(company, TenantKind.Platform, store, ct);
        return await InviteAsync(company.Code, admin, validFor, onlyFirst: true, ct);
    }

    private async Task AddStoreAsync(string name, DataStoreKind kind, CancellationToken ct)
    {
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TenancyContext>();
        if (!await db.DataStores.AnyAsync(s => s.Name == name, ct))
        {
            db.DataStores.Add(new DataStore { Id = scope.ServiceProvider.GetRequiredService<IRecordIdMaker>().Next(), Name = name, Kind = kind });
            await db.SaveChangesAsync(ct);
        }
    }

    private async Task AddCompanyAsync(FirstCompany company, TenantKind kind, string store, CancellationToken ct)
    {
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TenancyContext>();
        if (await db.Tenants.AnyAsync(t => t.Code == company.Code, ct))
        {
            return;
        }

        await db.Tenants.AddAsync(
            new Tenant
            {
                Code = company.Code, NameAr = company.NameAr, NameEn = company.NameEn, Kind = kind, MarketCode = company.Market,
                Country = company.Country, BaseCurrency = company.Currency, TimeZone = company.TimeZone, DefaultLanguage = "ar",
                Status = TenantStatus.Active, DataStoreId = (await db.DataStores.SingleAsync(s => s.Name == store, ct)).Id,
            },
            ct);
        await db.SaveChangesAsync(ct);
    }

    private async Task<TestUser> AddUserAsync(string company, string name, string email, CancellationToken ct)
    {
        var password = RandomNumberGenerator.GetHexString(24, lowercase: true);
        var code = await InviteAsync(company, new NewPerson(name, email, null), TimeSpan.FromHours(1), onlyFirst: false, ct);
        await using (var scope = provider.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<InvitationService>().AcceptAsync(code, password, ct);
        }

        await using var signInScope = provider.CreateAsyncScope();
        var signIn = signInScope.ServiceProvider.GetRequiredService<SignInService>();
        var done = await signIn.SignInAsync(email, password, null, ct);
        if (done.Next != SignInNext.SetSecondFactor)
        {
            return new TestUser(company, email, password, null);
        }

        var session = await signInScope.ServiceProvider.GetRequiredService<ISessionReader>().FindAsync(done.Key, ct);
        signInScope.ServiceProvider.GetRequiredService<CallContext>().SetPerson(new CallPerson(session!.UserId, session.SessionId));
        var setup = await signIn.SetUpSecondFactorAsync(ct);
        // The code of the step before: it still works, and the next code stays free for the first real sign-in.
        var clock = signInScope.ServiceProvider.GetRequiredService<Erp.Kernel.Time.IClock>();
        string EarlierCode() => OneTimeCode.At(OneTimeCode.Bytes(setup.Secret), clock.UtcNow.AddSeconds(-30));
        var typed = EarlierCode();
        try
        {
            await signIn.SecondFactorAsync(typed, ct);
        }
        catch (DomainException refusal) when (refusal.Code == ErrorCode.SignInFailed)
        {
            // A new step of 30 seconds began between the code and its check, so the code was two steps old.
            await signIn.SecondFactorAsync(EarlierCode(), ct);
        }

        return new TestUser(company, email, password, setup.Secret);
    }

    private async Task<string> InviteAsync(string company, NewPerson person, TimeSpan validFor, bool onlyFirst, CancellationToken ct)
    {
        await using var scope = provider.CreateAsyncScope();
        var tenant = (await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindAsync(company, ct))!.Place.TenantId;
        var invitations = scope.ServiceProvider.GetRequiredService<InvitationService>();
        if (onlyFirst && await invitations.HasActiveMemberAsync(tenant, ct))
        {
            throw new InvalidOperationException("The platform has an active admin already. That admin invites the others.");
        }

        return await invitations.InviteAsync(person, tenant, "owner", validFor, ct);
    }
}
