using System.Collections.Concurrent;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Data;
using Erp.Platform.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.TestKits.SampleModule;

/// <summary>
/// Stands in for the modules that are not built (010 T203): one feature, one list, one limit, one record, and open work with
/// money and without. Its settings.json also has test copies of ST-016, ST-022, ST-063 and ST-092, which load in tests only.
/// </summary>
public sealed class SampleModule : IModule
{
    public const string Code = "sample";

    public string Name => "Sample";

    /// <summary>The text of its settings.json.</summary>
    public static string Manifest()
    {
        using var reader = new StreamReader(typeof(SampleModule).Assembly.GetManifestResourceStream("sample.settings.json")!);
        return reader.ReadToEnd();
    }

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddCompanyContext<SampleContext>();
        services.AddSingleton(new ManifestSource(Code, Manifest()));
        services.AddSingleton<SampleWork>();
        services.AddScoped<IModuleAnswers, SampleAnswers>();
    }

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/app/sample-notes", async (SampleContext db, CancellationToken ct) =>
            TypedResults.Ok(await db.Notes.AsNoTracking().OrderBy(n => n.Id).Select(n => new { n.Id, n.Text }).ToListAsync(ct)));
        routes.MapPost("/api/app/sample-notes", async (NoteInput input, SampleContext db, ISettings settings, IRecordIdMaker ids, CancellationToken ct) =>
        {
            var most = await settings.GetAsync(SampleSettings.MaxNotes, ct: ct);
            if (!most.Allows(await db.Notes.CountAsync(ct) + 1))
            {
                throw new DomainException(ErrorCode.NotValid);
            }

            var note = new SampleNote { Id = ids.Next(), Text = input.Text };
            db.Notes.Add(note);
            await db.SaveChangesAsync(ct);
            return TypedResults.Ok(new { note.Id });
        });
    }

    public sealed record NoteInput(string Text);
}

public static class SampleSettings
{
    public static readonly SettingKey<bool> Enabled = new("module.sample.enabled");
    public static readonly SettingKey<bool> Notes = new("sample.notes.enabled");
    public static readonly SettingKey<bool> Colors = new("sample.colors.enabled");
    public static readonly SettingKey<Limit> MaxNotes = new("sample.max_notes");
    public static readonly SettingKey<Limit> KeepDays = new("sample.keep_days");
    public static readonly SettingKey<bool> WhatsApp = new("confirmation.whatsapp");
    public static readonly SettingKey<bool> ByHand = new("confirmation.by_hand");
    public static readonly SettingKey<Limit> MaxAttempts = new("delivery.max_attempts");
    public static readonly SettingKey<string> Tracking = new("product.tracking");

    public const string ColorList = "sample.color_list";
    public const string NotesFeature = "sample.notes";
}

[Audited("sample_note")]
public sealed class SampleNote : CompanyRow
{
    public RecordId Id { get; init; }
    public required string Text { get; init; }
}

public sealed class SampleContext(DbContextOptions<SampleContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public DbSet<SampleNote> Notes => Set<SampleNote>();

    protected override string Schema => "sample";

    protected override void Shape(ModelBuilder model) => model!.Entity<SampleNote>(e => e.ToTable("SampleNote").HasKey(x => new { x.TenantId, x.Id }));
}

/// <summary>What the sample module says when it is asked. A test fills it.</summary>
public sealed class SampleWork
{
    /// <summary>Open orders of a company.</summary>
    public ConcurrentDictionary<int, int> Orders { get; } = new();

    public ConcurrentBag<OpenWork> Open { get; } = [];

    public ConcurrentDictionary<RecordId, int> OptionUse { get; } = new();

    /// <summary>The module is too slow, or its database is down.</summary>
    public Func<CancellationToken, Task>? Trouble { get; set; }

    /// <summary>Work that must be settled before the feature closes, or work that is only shown.</summary>
    public void Add(int tenantId, bool isMoney) => Open.Add(new OpenWork(
        tenantId, isMoney ? "unpaid_note" : "unread_note", isMoney ? new Text2("ملاحظات عليها فلوس", "Notes with money") : new Text2("ملاحظات ما اتقرتش", "Unread notes"),
        2, "/sample/notes", isMoney));
}

public sealed class SampleAnswers(SampleWork work) : IModuleAnswers
{
    public string Module => SampleModule.Code;

    public async Task<Impact> ImpactAsync(ImpactQuestion question, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(question);
        if (work.Trouble is { } trouble)
        {
            await trouble(ct);
        }

        var stops = question.Keys.Contains(SampleSettings.Enabled.Key) || question.Keys.Contains(SampleSettings.Notes.Key)
            ? new[] { new StoppedPart("menu", new Text2("الملاحظات", "Notes"), 1) }
            : [];
        return new Impact(question.TenantIds.Sum(t => work.Orders.GetValueOrDefault(t)), question.TenantIds.Count, stops);
    }

    public Task<IReadOnlyList<OpenWork>> OpenWorkAsync(string feature, IReadOnlyCollection<int> tenantIds, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<OpenWork>>([.. work.Open.Where(o => tenantIds.Contains(o.TenantId))]);

    public Task<int> OptionUseAsync(string listKey, RecordId optionId, CancellationToken ct) => Task.FromResult(work.OptionUse.GetValueOrDefault(optionId));
}
