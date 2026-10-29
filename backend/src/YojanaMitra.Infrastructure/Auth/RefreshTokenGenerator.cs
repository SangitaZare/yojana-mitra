using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using YojanaMitra.Application.Abstractions;

namespace YojanaMitra.Infrastructure.Auth;

/// <summary>
/// 64 cryptographically random bytes, URL-safe Base64. Only the SHA-256 hash is stored, so a
/// database leak does not give anyone a working token. (A fast hash is fine here because the
/// token is long and random, unlike a password.)
/// </summary>
public class RefreshTokenGenerator : IRefreshTokenGenerator
{
    public (string Token, string Hash) Generate()
    {
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        return (token, Hash(token));
    }

    public string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
