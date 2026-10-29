namespace YojanaMitra.Application.Abstractions;

public interface IRefreshTokenGenerator
{
    /// <summary>A new random token (sent to the browser) and its hash (stored in the database).</summary>
    (string Token, string Hash) Generate();

    /// <summary>Hashes a token received from the browser so it can be looked up.</summary>
    string Hash(string token);
}
