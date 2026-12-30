using System.Security.Cryptography;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Microsoft.AspNetCore.DataProtection;

namespace Erp.Configuration.Changes;

/// <summary>What the person saw in the preview. The save uses this and nothing else, so nobody can save what was not shown.</summary>
/// <param name="Input">The change.</param>
/// <param name="ActorId">Who asked.</param>
/// <param name="ActorCompany">And where.</param>
/// <param name="Fingerprint">The rows that say what the settings were.</param>
/// <param name="Outside">The values of companies that the new range leaves outside.</param>
internal sealed record PreviewedChange(ChangeInput Input, RecordId ActorId, int ActorCompany, string Fingerprint, string Outside);

internal sealed class ChangeTokens(IDataProtectionProvider protection)
{
    private readonly IDataProtector _protector = protection.CreateProtector("Erp.Configuration.ChangePreview");

    public string Make(PreviewedChange change) => _protector.Protect(JsonSerializer.Serialize(change, SettingJson.Options));

    public PreviewedChange Read(string token)
    {
        try
        {
            return JsonSerializer.Deserialize<PreviewedChange>(_protector.Unprotect(token), SettingJson.Options)!;
        }
        catch (CryptographicException)
        {
            throw new DomainException(ErrorCode.NotValid);
        }
    }
}
