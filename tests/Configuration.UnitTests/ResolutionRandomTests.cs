using System.Collections.Frozen;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Ids;

namespace Erp.Configuration.UnitTests;

/// <summary>
/// T205: thousands of random companies. The fast snapshot gives the same answer as a slow, simple version of the algorithm,
/// written again here from the text of settings-resolution §2 and with nothing from the product.
/// </summary>
public sealed class ResolutionRandomTests
{
    private const int Tenant = 7, OtherTenant = 8;
    private const int Companies = 3_000;
    private const int Days = 12;

    private static readonly DateTime Start = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly string[] Keys = ["a", "b", "c"];

    /// <summary>One row anywhere, as the store has it.</summary>
    private sealed record Plain(long Id, string Key, SettingLevel Level, string Scope, int? Value, bool Locked, DateTime From);

    /// <summary>A company goes on a version of a set.</summary>
    private sealed record PlainSet(long Id, int Tenant, SettingLevel Level, long Version, DateTime From);

    private sealed record PlainKey(string Key, SettingLevel From, SettingLevel To, bool LegalEntity, bool Record);

    private sealed record World(IReadOnlyList<PlainKey> Keys, IReadOnlyList<Plain> Rows, IReadOnlyList<PlainSet> Sets);

    [Fact]
    public void The_fast_snapshot_and_the_slow_algorithm_agree()
    {
        // A fixed seed, so a fault can be found again. The message has the round.
        var random = new Random(20261228);
        var (compared, locked, ofRecords) = (0, 0, 0);
        for (var round = 0; round < Companies; round++)
        {
            var world = Make(random);
            var (platform, company) = Load(world);
            var at = Start.AddDays(random.Next(-1, Days + 1));
            var snapshot = new SettingsSnapshot(platform, company, new CompanyFacts(Tenant, "eg"), at);
            foreach (var key in world.Keys)
            {
                foreach (var (entity, branch, record) in Places())
                {
                    var slow = Slow(world, key, entity, branch, record, at);
                    var place = new SettingPlace
                    {
                        TenantId = Tenant, LegalEntityId = Id(entity), BranchId = Id(branch), Record = record is { } r ? new SettingRecord("product", new RecordId(r)) : null,
                    };
                    var fast = record is null ? snapshot.Find(key.Key, place) : snapshot.FindAt(key.Key, place, at, OfRecord(world, key.Key, record.Value));
                    var fastAnswer = (fast.Value.GetInt32(), fast.Source, fast.LockedBy);
                    Assert.True(slow == fastAnswer, $"Round {round}, {key}, {place}, {at:s}: slow {slow}, fast {fastAnswer}.");
                    compared++;
                    locked += slow.LockedBy is null ? 0 : 1;
                    ofRecords += slow.Source == SettingLevel.Record ? 1 : 0;
                }
            }

            // Until the moment it names, the snapshot stays right.
            if (snapshot.ValidUntil != DateTime.MaxValue)
            {
                var last = snapshot.ValidUntil.AddMilliseconds(-1);
                Assert.All(world.Keys, k => Assert.Equal(Slow(world, k, null, null, null, last).Value, snapshot.Find(k.Key, SettingPlace.Of(Tenant)).Value.GetInt32()));
            }
        }

        // The random companies reach the hard cases, or this test would prove little.
        Assert.True(compared > 30_000 && locked > 3_000 && ofRecords > 1_000, $"{compared} compared, {locked} locked, {ofRecords} of records.");
    }

    private static (int Value, SettingLevel Source, SettingLevel? LockedBy) Slow(World world, PlainKey key, long? entity, long? branch, long? record, DateTime at)
    {
        var (value, source) = (-1, SettingLevel.Default);
        foreach (var level in Enum.GetValues<SettingLevel>().Order().Skip(1))
        {
            var allowed = level switch
            {
                SettingLevel.LegalEntity => key.LegalEntity,
                SettingLevel.Record => key.Record,
                _ => key.From <= level && level <= key.To,
            };
            var scope = level switch
            {
                SettingLevel.Platform => "",
                SettingLevel.Market => "eg",
                SettingLevel.BusinessType or SettingLevel.Profile => world.Sets.Where(s => s.Tenant == Tenant && s.Level == level && s.From <= at)
                    .OrderByDescending(s => s.From).ThenByDescending(s => s.Id).FirstOrDefault()?.Version.ToString(System.Globalization.CultureInfo.InvariantCulture),
                SettingLevel.Company => "7",
                SettingLevel.LegalEntity => entity?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                SettingLevel.Branch => branch?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                _ => record?.ToString(System.Globalization.CultureInfo.InvariantCulture),
            };
            if (!allowed || scope is null)
            {
                continue;
            }

            var row = world.Rows.Where(r => r.Key == key.Key && r.Level == level && r.Scope == scope && r.From <= at)
                .OrderByDescending(r => r.From).ThenByDescending(r => r.Id).FirstOrDefault();
            if (row?.Value is null)
            {
                continue;
            }

            (value, source) = (row.Value.Value, level);
            if (row.Locked)
            {
                return (value, source, level);
            }
        }

        return (value, source, null);
    }

    private static World Make(Random random)
    {
        var id = 0L;
        var keys = Keys.Select(k =>
        {
            var from = (SettingLevel)random.Next(1, 6);
            var to = (SettingLevel)random.Next((int)from, 8);
            return new PlainKey(k, from, to == SettingLevel.LegalEntity ? SettingLevel.Company : to, random.Next(2) == 0, random.Next(2) == 0);
        }).ToList();
        var sets = new List<PlainSet>();
        foreach (var level in new[] { SettingLevel.BusinessType, SettingLevel.Profile })
        {
            for (var i = random.Next(3); i > 0; i--)
            {
                sets.Add(new PlainSet(++id, random.Next(5) == 0 ? OtherTenant : Tenant, level, (level == SettingLevel.Profile ? 300 : 400) + random.Next(3), Day(random)));
            }
        }

        var rows = new List<Plain>();
        for (var i = random.Next(45); i > 0; i--)
        {
            var level = (SettingLevel)random.Next(1, 9);
            var scope = level switch
            {
                SettingLevel.Platform => "",
                SettingLevel.Market => random.Next(4) == 0 ? "sa" : "eg",
                SettingLevel.BusinessType => $"{400 + random.Next(3)}",
                SettingLevel.Profile => $"{300 + random.Next(3)}",
                SettingLevel.Company => "7",
                SettingLevel.LegalEntity => $"{500 + random.Next(2)}",
                SettingLevel.Branch => $"{600 + random.Next(2)}",
                _ => $"{700 + random.Next(2)}",
            };
            var key = Keys[random.Next(Keys.Length)];
            var ofSet = level is SettingLevel.BusinessType or SettingLevel.Profile;
            if (ofSet && rows.Any(r => r.Key == key && r.Scope == scope))
            {
                continue; // A version has one value for a key.
            }

            int? value = !ofSet && random.Next(5) == 0 ? null : random.Next(100);
            // The rows of a version have no start of their own: the company goes on the version at a time.
            rows.Add(new Plain(++id, key, level, scope, value, value is not null && level != SettingLevel.Record && random.Next(4) == 0, ofSet ? DateTime.UnixEpoch : Day(random)));
        }

        return new World(keys, rows, sets);
    }

    private static (PlatformSettings Platform, CompanySettings Company) Load(World world)
    {
        (Slot, TimedValue) Row(Plain r) => (new Slot(r.Key, r.Level, r.Scope), Timed(r));
        var platform = new PlatformSettings
        {
            Definitions = world.Keys.ToFrozenDictionary(k => k.Key, k => new Definition(k.Key, SettingKind.Number, Given.Json(-1), k.From, k.To)
            {
                AllowsLegalEntity = k.LegalEntity, RecordTypes = k.Record ? ["product"] : [],
            }),
            Values = new(world.Rows.Where(r => r.Level is SettingLevel.Platform or SettingLevel.Market).Select(Row)),
            SetValues = world.Rows.Where(r => r.Level is SettingLevel.BusinessType or SettingLevel.Profile).GroupBy(r => r.Scope)
                .ToFrozenDictionary(g => new RecordId(long.Parse(g.Key, System.Globalization.CultureInfo.InvariantCulture)), g => g.ToFrozenDictionary(r => r.Key, Timed)),
            CompanySets = world.Sets.GroupBy(s => (s.Tenant, s.Level == SettingLevel.Profile ? SetKind.Profile : SetKind.BusinessType)).ToFrozenDictionary(
                g => g.Key, g => g.OrderBy(s => s.From).ThenBy(s => s.Id).Select(s => new TimedSet(new RecordId(s.Id), new RecordId(s.Version), s.From, new RecordId(s.Id))).ToArray()),
        };
        var company = new CompanySettings
        {
            Values = new(world.Rows.Where(r => r.Level is SettingLevel.Company or SettingLevel.LegalEntity or SettingLevel.Branch).Select(Row)),
        };
        return (platform, company);
    }

    private static TimedValue Timed(Plain r) =>
        new(new RecordId(r.Id), r.Value is { } value ? JsonSerializer.SerializeToElement(value) : null, r.Locked, r.From, new RecordId(r.Id));

    private static List<TimedValue> OfRecord(World world, string key, long record) =>
        [.. world.Rows.Where(r => r.Key == key && r.Level == SettingLevel.Record && r.Scope == $"{record}").OrderBy(r => r.From).ThenBy(r => r.Id).Select(Timed)];

    private static IEnumerable<(long? Entity, long? Branch, long? Record)> Places() =>
        [(null, null, null), (500, null, null), (null, 600, null), (500, 600, null), (501, 601, 700), (null, null, 701)];

    private static RecordId? Id(long? value) => value is { } v ? new RecordId(v) : null;

    /// <summary>Whole days, so that two rows often start at the same time.</summary>
    private static DateTime Day(Random random) => Start.AddDays(random.Next(Days));
}
