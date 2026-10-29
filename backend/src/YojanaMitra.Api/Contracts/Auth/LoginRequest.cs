namespace YojanaMitra.Api.Contracts.Auth;

/// <param name="Mobile">10-digit mobile number, e.g. 9000000003.</param>
public sealed record LoginRequest(string Mobile, string Password);
