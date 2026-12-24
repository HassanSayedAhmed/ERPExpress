using System.Linq.Expressions;
using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.TestKits;
using Erp.Workspace.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Workspace.IntegrationTests;

public enum ParcelState
{
    New,
    OnTheWay,
    Delivered,
}

/// <summary>A table with one column of each kind, as a module would have it.</summary>
[Audited("parcel")]
public sealed class Parcel : CompanyRow
{
    public RecordId Id { get; init; }
    public required string Code { get; init; }
    public string? Note { get; set; }
    [Personal] public string? Customer { get; init; }
    public decimal? Cod { get; init; }
    public int Pieces { get; init; }
    public DateOnly? DueOn { get; init; }
    public DateTime BookedAt { get; init; }
    public bool IsFragile { get; init; }
    public ParcelState State { get; set; }
}

public sealed class ParcelContext(DbContextOptions<ParcelContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override string Schema => "parcel";

    protected override void Shape(ModelBuilder model) => model.Entity<Parcel>(e =>
    {
        e.ToTable("Parcel").HasKey(x => new { x.TenantId, x.Id });
        e.Property(x => x.Code).HasMaxLength(50);
        e.Property(x => x.Note).HasMaxLength(200);
        e.Property(x => x.Customer).HasMaxLength(200);
        e.Property(x => x.Cod).HasPrecision(18, 2);
    });
}

public sealed class ParcelList(ParcelContext db) : ListSource<Parcel>
{
    public const string ListKey = "test_parcels";

    public override string Key => ListKey;
    public override Text2 Name => new("شحنات", "Parcels");
    public override string Permission => "parcel";
    public override IQueryable<Parcel> Rows() => db.Parcels;
    public override Expression<Func<Parcel, RecordId>> Id => p => p.Id;

    public override IReadOnlyList<ListColumn> Columns =>
    [
        Column("code", new Text2("الكود", "Code"), p => p.Code, inSearch: true),
        Column("note", new Text2("ملحوظة", "Note"), p => p.Note, inSearch: true),
        Column("customer", new Text2("العميل", "Customer"), p => p.Customer, inSearch: true),
        Column("cod", new Text2("المبلغ", "Amount"), p => p.Cod),
        Column("pieces", new Text2("القطع", "Pieces"), p => p.Pieces),
        Column("due", new Text2("الميعاد", "Due"), p => p.DueOn),
        Column("booked", new Text2("اتسجلت", "Booked"), p => p.BookedAt),
        Column("fragile", new Text2("قابلة للكسر", "Fragile"), p => p.IsFragile, shownAtStart: false),
        Column("state", new Text2("الحالة", "State"), p => p.State, options:
        [
            new ListOption("new", new Text2("جديدة", "New")),
            new ListOption("on_the_way", new Text2("في الطريق", "On the way")),
            new ListOption("delivered", new Text2("اتسلمت", "Delivered")),
        ]),
    ];

    public override IReadOnlyList<BulkAction> Actions =>
    [
        new BulkAction("deliver", new Text2("سلّم", "Deliver"), "parcel.deliver", DeliverAsync),
        new BulkAction("close", new Text2("اقفل", "Close"), "parcel.close", DeliverAsync),
    ];

    private async Task DeliverAsync(RecordId id, JsonElement? input, CancellationToken ct)
    {
        var parcel = await db.Parcels.SingleAsync(p => p.Id == id, ct);
        parcel.Note = input?.GetProperty("note").GetString();
        await db.SaveChangesAsync(ct);
        switch (parcel.State)
        {
            case ParcelState.Delivered: throw new DomainException(ErrorCode.NotValid);
            case ParcelState.New when parcel.IsFragile: throw new InvalidOperationException("a fault in the step");
            default: parcel.State = ParcelState.Delivered; break;
        }

        await db.SaveChangesAsync(ct);
    }

    public static void AddTo(IServiceCollection services) => services.AddCompanyContext<ParcelContext>().AddScoped<IListSource, ParcelList>();

    /// <summary>Makes the table in the shared store, with the wall and the rights that the migrator gives.</summary>
    public static async Task BuildTableAsync(TestDatabase database, IServiceProvider services)
    {
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var db = scope.ServiceProvider.GetRequiredService<ParcelContext>();
        await using var admin = await database.AsAdminAsync("shared");
        if (await admin.AskAsync("select object_id('parcel.Parcel')") is not DBNull)
        {
            return;
        }

        foreach (var part in db.Database.GenerateCreateScript().Split("GO\r\n", StringSplitOptions.RemoveEmptyEntries).Where(p => p.Trim().Length > 0))
        {
            await admin.AskAsync(part);
        }

        await CompanyWall.BuildAsync(admin, [db], isCompany: true, CancellationToken.None);
    }
}
