using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Schemes.Import;
using YojanaMitra.Domain.Enums;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Auth;

[Collection(DatabaseCollection.Name)]
public sealed class ImportSchemesTests(DatabaseFixture fixture) : IDisposable
{
    private readonly ApiFactory _factory = new(fixture.ConnectionString);

    [Fact]
    public async Task Import_WithoutCredentials_Returns401WithBasicChallenge()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/import/schemes", Body("TEST_NO_AUTH"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Basic", response.Headers.WwwAuthenticate.ToString());
    }

    [Fact]
    public async Task Import_WithWrongPassword_Returns401()
    {
        var response = await Send("TEST_WRONG_PW", ApiFactory.ImportUsername, "wrong");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Import_CreatesNewSchemeInactive_AndNeverTouchesVerifiedPmKisan()
    {
        var newCode = "TEST_" + Random.Shared.Next(100000, 999999);
        var body = new
        {
            schemes = new[]
            {
                Item(newCode),
                Item("PM_KISAN") with { NameEn = "Changed by import" },
            },
        };

        var response = await Send(body, ApiFactory.ImportUsername, ApiFactory.ImportPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ImportSchemesResult>(AuthTestClient.Json);
        Assert.Equal(1, result!.Created);
        Assert.Equal(["PM_KISAN"], result.Skipped);

        await using var db = fixture.CreateContext();
        var created = await db.Schemes.SingleAsync(s => s.Code == newCode);
        Assert.False(created.IsActive);
        Assert.True(created.NeedsVerification);
        var pmKisan = await db.Schemes.SingleAsync(s => s.Code == "PM_KISAN");
        Assert.NotEqual("Changed by import", pmKisan.NameEn);
        Assert.True(pmKisan.IsActive);
    }

    private Task<HttpResponseMessage> Send(object body, string username, string password)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
        return client.PostAsJsonAsync("/api/import/schemes", body, AuthTestClient.Json);
    }

    private Task<HttpResponseMessage> Send(string code, string username, string password) =>
        Send(Body(code), username, password);

    private static object Body(string code) => new { schemes = new[] { Item(code) } };

    private static ImportSchemeItem Item(string code) => new(
        code, "Test scheme", "चाचणी योजना", "परीक्षण योजना", SchemeLevel.State, SchemeCategory.Other,
        null, null, null, "https://example.gov.in", null);

    public void Dispose() => _factory.Dispose();
}
