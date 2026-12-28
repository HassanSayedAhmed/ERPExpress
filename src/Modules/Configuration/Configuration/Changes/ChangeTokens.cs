using System.Security.Cryptography;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Microsoft.AspNetCore.DataProtection;

namespace Erp.Configuration.Changes;

/// <summary>What the person saw in the preview. The save uses this and nothing else, so nobody can save what was not shown.</summary>
internal sealed record PreviewedChange(ChangeInput Input, RecordId ActorId, int ActorCompany, string Fingerprint);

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
