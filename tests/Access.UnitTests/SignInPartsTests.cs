using System.Text;
using Erp.Access.SignIn;
using Erp.Kernel.Errors;
using Erp.TestKits;
using Microsoft.Extensions.Options;

namespace Erp.Access.UnitTests;

/// <summary>The parts of sign-in that need no database.</summary>
public sealed class SignInPartsTests
{
    private static readonly byte[] Secret = Encoding.ASCII.GetBytes("12345678901234567890");

    /// <summary>The examples of RFC 6238, appendix B, with six digits. An authenticator app gives the same.</summary>
    [Theory]
    [InlineData(59, "287082")]
    [InlineData(1111111109, "081804")]
    [InlineData(1111111111, "050471")]
    [InlineData(1234567890, "005924")]
    [InlineData(2000000000, "279037")]
    [InlineData(20000000000, "353130")]
    public void A_code_is_the_one_of_the_standard(long seconds, string code) => Assert.Equal(code, OneTimeCode.At(Secret, At(seconds)));

    [Fact]
    public void A_code_is_right_one_step_early_or_late_and_works_once()
    {
        var now = At(1234567890);
        var step = OneTimeCode.Find(Secret, "٠٠٥٩٢٤", now, 0);
        Assert.NotNull(step);
        Assert.Equal(step, OneTimeCode.Find(Secret, "005 924", now.AddSeconds(30), 0));
        Assert.Equal(step, OneTimeCode.Find(Secret, "005924", now.AddSeconds(-30), 0));
        Assert.Null(OneTimeCode.Find(Secret, "005924", now.AddSeconds(60), 0));
        Assert.Null(OneTimeCode.Find(Secret, "005924", now, step.Value));
        Assert.Null(OneTimeCode.Find(Secret, "", now, 0));
    }

    [Fact]
    public void The_text_of_a_secret_gives_the_same_secret()
    {
        Assert.Equal("GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ", OneTimeCode.Text(Secret));
        var made = OneTimeCode.NewSecret();
        Assert.Equal(made, OneTimeCode.Bytes(OneTimeCode.Text(made)));
    }

    [Theory]
    [InlineData(" Owner@Volt.test ", "owner@volt.test")]
    [InlineData("01012345678", "201012345678")]
    [InlineData("٠١٠١٢٣٤٥٦٧٨", "201012345678")]
    [InlineData("+20 101 234 5678", "201012345678")]
    [InlineData("0020 101-234-5678", "201012345678")]
    public void One_person_has_one_login_however_it_is_typed(string typed, string login) => Assert.Equal(login, LoginName.Clean(typed, "20"));

    [Fact]
    public void Wrong_tries_wait_until_the_time_passes_and_another_person_does_not()
    {
        var clock = new TestClock();
        var limiter = new TryLimiter(clock, Options.Create(new SignInSettings { MaxTries = 3, TriesTime = TimeSpan.FromMinutes(15) }));
        Assert.Equal([false, false, true], Enumerable.Range(0, 3).Select(_ => limiter.Take("a")));
        Assert.Equal(ErrorCode.TooManyTries, Assert.Throws<DomainException>(() => limiter.Take("a")).Code);
        Assert.False(limiter.Take("b"));
        clock.Add(TimeSpan.FromMinutes(14));
        Assert.Throws<DomainException>(() => limiter.Take("a"));
        clock.Add(TimeSpan.FromMinutes(2));
        Assert.False(limiter.Take("a"));
        limiter.Take("a");
        limiter.Clear("a");
        Assert.False(limiter.Take("a"));
    }

    private static DateTime At(long seconds) => DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
}
