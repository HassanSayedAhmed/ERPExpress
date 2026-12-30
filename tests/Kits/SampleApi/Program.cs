using Erp.Api;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Data;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Platform.Context;
using Erp.Platform.Http;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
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
// It also has the settings of the sample module: one of them can be set at every level, which no real module needs yet.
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
        new SampleModule().AddServices(builder.Services, builder.Configuration);
        builder.Services.Replace(ServiceDescriptor.Scoped<IPermissions>(_ => new TestPermissions()));
    },
    routes =>
    {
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

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<ManifestLoader>().LoadAsync();
    var companies = scope.ServiceProvider.GetRequiredService<ICompanyDirectory>();
    scope.ServiceProvider.GetRequiredService<CallContext>().Enter((await companies.FindPlatformAsync())!.Place, ActorKind.System);
    // Both have a business type and a contract with a value, so the drawer shows five levels.
    if (!await scope.ServiceProvider.GetRequiredService<PlatformSettingsContext>().Sets.AnyAsync())
    {
        foreach (var code in new[] { TestDatabase.Volt, TestDatabase.StyleCorner })
        {
            var tenant = (await companies.FindAsync(code))!.Place.TenantId;
            var from = DateTime.UtcNow.AddMinutes(-1);
            await scope.ServiceProvider.PutOnAsync(tenant, SetKind.BusinessType, SampleSettings.MaxNotes.Key, "13", false, from);
            await scope.ServiceProvider.PutOnAsync(tenant, SetKind.Profile, SampleSettings.MaxNotes.Key, "14", false, from);
        }
    }
}

await app.RunAsync();
