using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;

namespace Erp.Kernel.UnitTests;

public sealed class IdTests
{
    private sealed class FixedClock : IClock
    {
        public DateTime UtcNow { get; set; } = new(2026, 12, 23, 10, 0, 0, DateTimeKind.Utc);
    }

    [Fact]
    public void Ids_always_grow_also_in_one_millisecond_and_when_the_clock_goes_back()
    {
        var clock = new FixedClock();
        var maker = new RecordIdMaker(clock, 1);
        var ids = Enumerable.Range(0, 10_000).Select(_ => maker.Next()).ToList();
        clock.UtcNow = clock.UtcNow.AddHours(-1);
        ids.Add(maker.Next());
        clock.UtcNow = clock.UtcNow.AddHours(3);
        ids.Add(maker.Next());
        Assert.True(ids.Zip(ids.Skip(1)).All(p => p.First < p.Second));
    }

    [Fact]
    public async Task Many_threads_never_get_the_same_id()
    {
        var maker = new RecordIdMaker(new SystemClock(), 1);
        var all = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => Enumerable.Range(0, 5_000).Select(_ => maker.Next()).ToList())));
        Assert.Equal(40_000, all.SelectMany(i => i).Distinct().Count());
    }

    [Fact]
    public void Two_servers_never_make_the_same_id()
    {
        var clock = new FixedClock();
        Assert.NotEqual(new RecordIdMaker(clock, 1).Next(), new RecordIdMaker(clock, 2).Next());
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecordIdMaker(clock, RecordIdMaker.MaxServer + 1));
    }

    [Fact]
    public void Json_carries_an_id_as_text()
    {
        var id = new RecordId(129148431913463808);
        Assert.Equal("\"129148431913463808\"", JsonSerializer.Serialize(id));
        Assert.Equal(id, JsonSerializer.Deserialize<RecordId>("\"129148431913463808\""));
        Assert.All(["129148431913463808", "\"x\"", "\"-5\"", "\"0\""], json => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<RecordId>(json)));
    }

    [Fact]
    public void A_business_date_is_in_the_companys_time_zone()
    {
        var clock = new FixedClock { UtcNow = new DateTime(2026, 12, 31, 22, 30, 0, DateTimeKind.Utc) };
        Assert.Equal(new DateOnly(2027, 1, 1), clock.Today(TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo")));
        Assert.Equal(new DateOnly(2026, 12, 31), clock.Today(TimeZoneInfo.Utc));
    }
}
