using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Api.Contracts.Documents;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Application.Households.RegisterHousehold;
using YojanaMitra.Domain.Enums;
using YojanaMitra.Infrastructure.Persistence.Seed;
using YojanaMitra.IntegrationTests.Auth;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Documents;

[Collection(DatabaseCollection.Name)]
public sealed class DocumentsTests(DatabaseFixture fixture) : IDisposable
{
    private static readonly byte[] Pdf = "%PDF-1.7\n% test document\n"u8.ToArray();

    private readonly ApiFactory _factory = new(fixture.ConnectionString);

    [Fact]
    public async Task Upload_Pdf_IsListedOnTheFamily_AndDownloadsUnchanged()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var (householdId, personId) = await RegisterFamilyAsync(sahayak);

        var upload = await UploadAsync(sahayak, personId, DocumentTypeSeed.AadhaarId, Pdf, "aadhaar.pdf");

        Assert.Equal(HttpStatusCode.Created, upload.StatusCode);
        var documentId = await upload.Content.ReadFromJsonAsync<int>();
        var documents = await sahayak.GetFromJsonAsync<List<PersonDocumentDto>>($"/api/households/{householdId}/documents", AuthTestClient.Json);
        var document = Assert.Single(documents!);
        Assert.Equal((documentId, personId, DocumentStatus.Uploaded, "application/pdf"),
            (document.Id, document.PersonId, document.Status, document.ContentType));

        var file = await sahayak.GetAsync($"/api/documents/{documentId}/file");
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal(Pdf, await file.Content.ReadAsByteArrayAsync());
        Assert.Equal("application/pdf", file.Content.Headers.ContentType!.MediaType);
        Assert.True(file.Headers.CacheControl!.NoStore);

        // Stored outside wwwroot under a random name; the views are audited.
        await using var db = fixture.CreateContext();
        var stored = await db.PersonDocuments.SingleAsync(d => d.Id == documentId);
        Assert.Matches(@"^\d{4}/\d{2}/[0-9a-f]{32}\.pdf$", stored.StoredFileKey);
        Assert.True(File.Exists(Path.Combine(_factory.FilesRoot, stored.StoredFileKey)));
        Assert.True(await db.AuditLogs.AnyAsync(a => a.Action == "DocumentViewed" && a.EntityId == documentId.ToString()));
    }

    [Theory]
    [InlineData("MZ\u0090\u0000 a program renamed to .pdf")]
    [InlineData("<html><script>alert(1)</script></html>")]
    public async Task Upload_FileThatIsNotPdfJpgOrPng_Returns400_EvenWithAPdfName(string content)
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var (_, personId) = await RegisterFamilyAsync(sahayak);

        var response = await UploadAsync(sahayak, personId, DocumentTypeSeed.AadhaarId, System.Text.Encoding.Latin1.GetBytes(content), "aadhaar.pdf");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("File", problem!.Errors.Keys);
        Assert.False(Directory.Exists(_factory.FilesRoot) && Directory.EnumerateFiles(_factory.FilesRoot, "*", SearchOption.AllDirectories).Any());
    }

    [Fact]
    public async Task Upload_LargerThan5MB_Returns400()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var (_, personId) = await RegisterFamilyAsync(sahayak);
        var tooBig = new byte[5 * 1024 * 1024 + 1];
        Pdf.CopyTo(tooBig, 0);

        var response = await UploadAsync(sahayak, personId, DocumentTypeSeed.AadhaarId, tooBig, "big.pdf");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OtherVillage_CannotUpload_List_OrOpenFiles_404()
    {
        var shivapurSahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId, LocationSeed.ShivapurId);
        var (householdId, personId) = await RegisterFamilyAsync(shivapurSahayak);
        var documentId = await UploadOkAsync(shivapurSahayak, personId);
        var pimpalgaonSahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId, LocationSeed.PimpalgaonId);

        Assert.Equal(HttpStatusCode.NotFound, (await UploadAsync(pimpalgaonSahayak, personId, DocumentTypeSeed.AadhaarId, Pdf, "a.pdf")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await pimpalgaonSahayak.GetAsync($"/api/households/{householdId}/documents")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await pimpalgaonSahayak.GetAsync($"/api/documents/{documentId}/file")).StatusCode);
    }

    [Fact]
    public async Task Verify_NeedsPermission_NotOwnUpload_AndOnlyOnce()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var supervisor = await SignedInClientAsync(IdentitySeed.SupervisorRoleId);
        var (_, personId) = await RegisterFamilyAsync(sahayak);
        var sahayakUpload = await UploadOkAsync(sahayak, personId);
        var supervisorUpload = await UploadOkAsync(supervisor, personId);

        // Sahayaks do not have Documents.Verify.
        Assert.Equal(HttpStatusCode.Forbidden, (await sahayak.PostAsync($"/api/documents/{sahayakUpload}/verify", null)).StatusCode);
        // Four-eyes rule: nobody verifies their own upload.
        Assert.Equal(HttpStatusCode.Forbidden, (await supervisor.PostAsync($"/api/documents/{supervisorUpload}/verify", null)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await supervisor.PostAsync($"/api/documents/{sahayakUpload}/verify", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await supervisor.PostAsync($"/api/documents/{sahayakUpload}/verify", null)).StatusCode);
        // A verified document is evidence: it cannot be deleted.
        Assert.Equal(HttpStatusCode.Conflict, (await sahayak.DeleteAsync($"/api/documents/{sahayakUpload}")).StatusCode);

        await using var db = fixture.CreateContext();
        var verified = await db.PersonDocuments.SingleAsync(d => d.Id == sahayakUpload);
        Assert.Equal(DocumentStatus.Verified, verified.Status);
        Assert.NotNull(verified.VerifiedByUserId);
    }

    [Fact]
    public async Task Reject_NeedsReason_ThenTheWrongUploadCanBeDeleted_WithItsFile()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var supervisor = await SignedInClientAsync(IdentitySeed.SupervisorRoleId);
        var (householdId, personId) = await RegisterFamilyAsync(sahayak);
        var documentId = await UploadOkAsync(sahayak, personId);

        var noReason = await supervisor.PostAsJsonAsync($"/api/documents/{documentId}/reject", new RejectDocumentRequest(" "));
        Assert.Equal(HttpStatusCode.BadRequest, noReason.StatusCode);

        var rejected = await supervisor.PostAsJsonAsync($"/api/documents/{documentId}/reject", new RejectDocumentRequest("Photo is blurred"));
        Assert.Equal(HttpStatusCode.NoContent, rejected.StatusCode);
        var documents = await sahayak.GetFromJsonAsync<List<PersonDocumentDto>>($"/api/households/{householdId}/documents", AuthTestClient.Json);
        Assert.Equal((DocumentStatus.Rejected, "Photo is blurred"), (documents![0].Status, documents[0].RejectionReason));

        string key;
        await using (var db = fixture.CreateContext())
        {
            key = (await db.PersonDocuments.SingleAsync(d => d.Id == documentId)).StoredFileKey;
        }

        Assert.Equal(HttpStatusCode.NoContent, (await sahayak.DeleteAsync($"/api/documents/{documentId}")).StatusCode);
        Assert.False(File.Exists(Path.Combine(_factory.FilesRoot, key)));
        Assert.Equal(HttpStatusCode.NotFound, (await sahayak.GetAsync($"/api/documents/{documentId}/file")).StatusCode);
    }

    [Fact]
    public async Task Queue_ShowsWaitingDocumentsInOwnVillages_AndMarksOwnUploads()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId, LocationSeed.ShivapurId);
        var pimpalgaonSahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId, LocationSeed.PimpalgaonId);
        var supervisor = await SignedInClientAsync(IdentitySeed.SupervisorRoleId, LocationSeed.ShivapurId);
        var (_, shivapurPerson) = await RegisterFamilyAsync(sahayak);
        var (_, pimpalgaonPerson) = await RegisterFamilyAsync(pimpalgaonSahayak, LocationSeed.PimpalgaonId);
        var waiting = await UploadOkAsync(sahayak, shivapurPerson);
        var ownUpload = await UploadOkAsync(supervisor, shivapurPerson);
        var otherVillage = await UploadOkAsync(pimpalgaonSahayak, pimpalgaonPerson);

        Assert.Equal(HttpStatusCode.Forbidden, (await sahayak.GetAsync("/api/documents/queue")).StatusCode);

        var queue = await supervisor.GetFromJsonAsync<PagedResult<VerificationQueueItemDto>>("/api/documents/queue?pageSize=100", AuthTestClient.Json);
        var ids = queue!.Items.Select(i => i.Id).ToList();
        Assert.Contains(waiting, ids);
        Assert.DoesNotContain(otherVillage, ids);
        Assert.False(queue.Items.Single(i => i.Id == waiting).UploadedByMe);
        Assert.True(queue.Items.Single(i => i.Id == ownUpload).UploadedByMe);
    }

    private async Task<HttpClient> SignedInClientAsync(int roleId, params int[] villageIds)
    {
        var user = await TestUsers.CreateAsync(fixture, roleId, villageIds);
        var client = _factory.CreateClient();
        var token = await client.LoginForAccessTokenAsync(user.Mobile, TestUsers.Password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /// <summary>Registers a family and returns its id and the head's person id.</summary>
    private static async Task<(int HouseholdId, int PersonId)> RegisterFamilyAsync(HttpClient client, int villageId = LocationSeed.ShivapurId)
    {
        var family = new RegisterHouseholdCommand(
            new HouseholdDetailsInput(villageId, RationCardType.Yellow, HouseType.Pucca, CookingFuel.Firewood, false, null),
            new PersonDetailsInput("Document Test", null, Gender.Female, new DateOnly(1964, 3, 15), MaritalStatus.Widowed, null, "4821", null, false),
            new ConsentInput(true, ConsentMethod.Verbal));
        var response = await client.PostAsJsonAsync("/api/households", family, AuthTestClient.Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<RegisteredHouseholdDto>(AuthTestClient.Json))!;
        var detail = await client.GetFromJsonAsync<HouseholdDetailDto>($"/api/households/{created.Id}", AuthTestClient.Json);
        return (created.Id, detail!.Members.Single().Id);
    }

    private static Task<HttpResponseMessage> UploadAsync(HttpClient client, int personId, int documentTypeId, byte[] content, string fileName)
    {
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf"); // what the browser claims; not trusted
        var form = new MultipartFormDataContent
        {
            { new StringContent(documentTypeId.ToString()), "documentTypeId" },
            { file, "file", fileName },
        };
        return client.PostAsync($"/api/people/{personId}/documents", form);
    }

    private static async Task<int> UploadOkAsync(HttpClient client, int personId)
    {
        var response = await UploadAsync(client, personId, DocumentTypeSeed.AadhaarId, Pdf, "aadhaar.pdf");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<int>();
    }

    public void Dispose() => _factory.Dispose();
}
