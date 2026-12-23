namespace Erp.Platform.Data;

/// <summary>
/// Connections (T-04). The platform store and the company stores are different databases in development and tests,
/// so a mistake that mixes them fails at once.
/// </summary>
public sealed class StoreSettings
{
    public const string Section = "Stores";

    public string Platform { get; set; } = "";

    /// <summary>Name in <c>DataStore</c> → connection. The secret stays outside the database.</summary>
    public Dictionary<string, string> Company { get; init; } = [];

    /// <summary>The same databases with the separate read-only user, for the named cross-company queries only.</summary>
    public Dictionary<string, string> Reader { get; init; } = [];

    public string CompanyStore(string name) => Company.TryGetValue(name, out var connection)
        ? connection
        : throw new InvalidOperationException($"No connection is set for the company store '{name}'.");
}
