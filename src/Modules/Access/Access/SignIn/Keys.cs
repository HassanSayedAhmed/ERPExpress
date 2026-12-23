using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Erp.Access.SignIn;

/// <summary>Random keys for sessions and invitations. The database keeps only the hash.</summary>
public static class Keys
{
    public static string New() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    /// <summary>A plain hash is enough: the key is random and long, so nobody can guess it from the hash.</summary>
    public static string Hash(string key) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
}
