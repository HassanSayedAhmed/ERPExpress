namespace Erp.Platform.Email;

public enum EmailSecurity
{
    /// <summary>The connection starts open and becomes encrypted before anything is sent. Usually port 587.</summary>
    StartTls,

    /// <summary>Encrypted from the start. Usually port 465.</summary>
    Tls,

    /// <summary>Only for a mail server on this machine. It is refused together with a password.</summary>
    None,
}

/// <summary>How emails leave. They are read from the server's settings file until the settings core of 010 is there (stage 2).</summary>
public sealed class EmailSettings
{
    public const string Section = "Email";

    /// <summary>For a developer's machine and for tests: each email becomes a file here, and nothing is sent.</summary>
    public string Folder { get; set; } = "";

    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public EmailSecurity Security { get; set; } = EmailSecurity.StartTls;
    public string User { get; set; } = "";
    public string Password { get; set; } = "";

    /// <summary>The address that people see as the sender.</summary>
    public string From { get; set; } = "";

    public string FromName { get; set; } = "ERP";

    /// <summary>After this many tries the email is given up. The wait doubles each time, from one minute to one hour.</summary>
    public int MaxTries { get; set; } = 8;

    /// <summary>For one email, from the connection to the end. Never more than 50: the next try can start after a minute.</summary>
    public int TimeoutSeconds { get; set; } = 30;
}
