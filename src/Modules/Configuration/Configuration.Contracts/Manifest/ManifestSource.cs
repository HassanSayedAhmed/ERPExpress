namespace Erp.Configuration.Contracts.Manifest;

/// <summary>The settings.json of one module, as every host finds it: a service for each module.</summary>
public sealed class ManifestSource(string name, string json)
{
    private readonly Lazy<ModuleManifest> _manifest = new(() => ModuleManifest.Read(json));

    /// <summary>For a message when the file is wrong.</summary>
    public string Name => name;

    public ModuleManifest Manifest => _manifest.Value;
}
