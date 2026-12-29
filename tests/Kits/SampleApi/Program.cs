using Erp.Api;
using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Platform.Context;
using Erp.Platform.Http;
using Erp.TestKits;
using Erp.Workspace.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

// The real API with one more list, for the browser tests and the page of the shared parts. No module has a list yet.
// Everything is allowed here, because the roles come in stage 3.
const int Rows = 120;
var app = ApiHost.Create(
    // The settings of the real API are beside this program, where the build puts them.
    ["--contentRoot", AppContext.BaseDirectory, .. args],
    builder =>
    {
        if (!builder.Environment.IsDevelopment())
        {
            throw new InvalidOperationException("This program is for tests on a developer's machine.");
        }

        ParcelList.AddTo(builder.Services);
        builder.Services.Replace(ServiceDescriptor.Scoped<IPermissions>(_ => new TestPermissions()));
    },
    routes =>
    {
        // What the admin does on the settings screen, until there is one (010 T229). It changes how a closed service looks.
        routes.MapPost("/api/app/test-closed-style/{style}", async (string style, CallContext call, IServiceScopeFactory scopes, ICompanyDirectory companies, CancellationToken ct) =>
        {
            var admin = (await companies.FindPlatformAsync(ct))!.Place;
            async Task<T> AsAdminAsync<T>(Func<ChangeService, Task<T>> work)
            {
                await using var scope = scopes.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<CallContext>().SetPerson(call.SignedIn);
                scope.ServiceProvider.GetRequiredService<CallContext>().Enter(admin, ActorKind.User);
                return await work(scope.ServiceProvider.GetRequiredService<ChangeService>());
            }

            var item = ChangeItem.Set(new SettingKey<string>("feature.closed_style"), SettingLevel.Company, style);
            var preview = await AsAdminAsync(c => c.PreviewAsync(new ChangeInput([item], call.Company.TenantId), ct));
            return Results.Ok(await AsAdminAsync(c => c.SaveAsync(preview.PreviewToken, "تجربة من المتصفح", ct)));
        });
        routes.MapGet("/api/app/test-parcels", async (HttpRequest request, ILists lists, CancellationToken ct) =>
        {
            // The names of the fields are the keys of the columns. The shared list of the screens needs this.
            var page = await lists.PageAsync<Parcel>(ParcelList.ListKey, request.ReadListQuery(), ct);
            return new ListPage<object>(
                [.. page.Items.Select(p => new { p.Id, p.Code, p.Note, p.Cod, p.Pieces, Due = p.DueOn, Booked = p.BookedAt, Fragile = p.IsFragile, p.State })],
                page.Next, page.Total).ToAnswer(request.HttpContext.Response);
        });
    });

await using (var scope = app.Services.CreateAsyncScope())
{
    var company = await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindAsync(TestDatabase.Volt)
        ?? throw new InvalidOperationException("Run the migrator with --reset --seed test first.");
    scope.ServiceProvider.GetRequiredService<CallContext>().Enter(company.Place, ActorKind.System);
    var db = scope.ServiceProvider.GetRequiredService<ParcelContext>();
    await using (var admin = new SqlConnection(app.Configuration["Migrator:Company:shared"]))
    {
        await admin.OpenAsync();
        await ParcelList.BuildTableAsync(admin, db);
    }

    if (!await db.Parcels.AnyAsync())
    {
        var ids = scope.ServiceProvider.GetRequiredService<IRecordIdMaker>();
        var start = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);
        db.AddRange(Enumerable.Range(1, Rows).Select(i => new Parcel
        {
            Id = ids.Next(), Code = $"SH-{i:0000}", Note = i % 4 == 0 ? "الدور التالت" : null, Cod = i % 7 == 0 ? null : (i * 137) + 0.5m,
            Pieces = (i % 5) + 1, DueOn = i % 3 == 0 ? null : new DateOnly(2026, 12, 1).AddDays(i % 28), BookedAt = start.AddHours(i),
            IsFragile = i % 10 == 0, State = (ParcelState)(i % 3), Customer = "سر",
        }));
        await db.SaveChangesAsync();
    }
}

await app.RunAsync();
