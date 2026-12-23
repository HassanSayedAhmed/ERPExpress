using Microsoft.Extensions.Options;

namespace Erp.Platform.Data;

/// <summary>Companies directory, users and sessions, catalogue, partners. It never holds a company's own records.</summary>
public sealed class PlatformStore(IOptions<StoreSettings> settings, StoreGuard guard) : StoreSession(guard)
{
    protected override string ConnectionString => settings.Value.Platform;

    protected override string Name => "platform";
}
