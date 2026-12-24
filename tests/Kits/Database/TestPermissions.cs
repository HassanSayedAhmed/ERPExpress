using System.Collections.Concurrent;
using Erp.Platform.Context;

namespace Erp.TestKits;

/// <summary>A stand-in for roles, which come in stage 3. Everything is allowed except what a test takes away.</summary>
public sealed class TestPermissions : IPermissions
{
    private readonly ConcurrentDictionary<string, byte> _denied = new();

    public void Deny(string permission) => _denied[permission] = 0;

    public void Allow(string permission) => _denied.TryRemove(permission, out _);

    public ValueTask<bool> CanAsync(string permission, CancellationToken ct = default) => ValueTask.FromResult(!_denied.ContainsKey(permission));
}
