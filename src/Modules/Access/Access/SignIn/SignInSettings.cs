namespace Erp.Access.SignIn;

/// <summary>
/// Security limits of the server. They are read from its settings file until the settings core of 010 is there (stage 2).
/// </summary>
public sealed class SignInSettings
{
    public const string Section = "SignIn";

    /// <summary>A web session ends after this long without use.</summary>
    public TimeSpan WebIdle { get; set; } = TimeSpan.FromHours(12);

    /// <summary>An app session ends after this long without use. An agent can be without a network for days.</summary>
    public TimeSpan AppIdle { get; set; } = TimeSpan.FromDays(30);

    /// <summary>No web session lives longer than this, even in use.</summary>
    public TimeSpan WebLongest { get; set; } = TimeSpan.FromDays(7);

    /// <summary>The time to finish the second factor.</summary>
    public TimeSpan SecondFactorTime { get; set; } = TimeSpan.FromMinutes(10);

    /// <summary>The life of a code for a forgotten password (FR-008).</summary>
    public TimeSpan CodeTime { get; set; } = TimeSpan.FromMinutes(10);

    public int MaxTries { get; set; } = 5;

    /// <summary>After <see cref="MaxTries"/> wrong tries, wait this long. For passwords the lock is in the database.</summary>
    public TimeSpan TriesTime { get; set; } = TimeSpan.FromMinutes(15);

    /// <summary>Calls to the sign-in routes from one address in one minute. An office shares one address.</summary>
    public int CallsPerMinute { get; set; } = 60;

    public int MinPasswordLength { get; set; } = 10;

    /// <summary>For a phone number that a person types without a country code.</summary>
    public string HomeCountryCode { get; set; } = "20";

    /// <summary>The name that an authenticator app shows.</summary>
    public string Issuer { get; set; } = "ERP";
}
