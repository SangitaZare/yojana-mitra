using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Api.Contracts.Households;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Application.Households.RegisterHousehold;
using YojanaMitra.Domain.Enums;
using YojanaMitra.Infrastructure.Persistence.Seed;
using YojanaMitra.IntegrationTests.Auth;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Households;

[Collection(DatabaseCollection.Name)]
public sealed class HouseholdsTests(DatabaseFixture fixture) : IDisposable
{
    private readonly ApiFactory _factory = new(fixture.ConnectionString);

    [Fact]
    public async Task Register_WithConsent_Returns201_WithPatraNumber_AndSavesConsentFirst()
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId);

        var response = await client.PostAsJsonAsync("/api/households", NewFamily("Laxmibai Test"), AuthTestClient.Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<RegisteredHouseholdDto>(AuthTestClient.Json);
        Assert.Matches(@"^YM-\d{2}-\d{5}$", created!.YojanaPatraNo);

        await using var db = fixture.CreateContext();
        var head = await db.People.Include(p => p.Consents).SingleAsync(p => p.HouseholdId == created.Id);
        Assert.True(head.IsHead);
        Assert.Single(head.Consents);
    }

    [Fact]
    public async Task Register_WithoutConsent_Returns400_AndSavesNothing()
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var name = "NoConsent " + Guid.NewGuid().ToString("N")[..8];

        var response = await client.PostAsJsonAsync("/api/households",
            NewFamily(name) with { Consent = new ConsentInput(false, ConsentMethod.Verbal) }, AuthTestClient.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Consent.Given", problem!.Errors.Keys);
        await using var db = fixture.CreateContext();
        Assert.False(await db.People.AnyAsync(p => p.FullNameEn == name));
    }

    [Theory]
    [InlineData("123456789012")] // full Aadhaar number
    [InlineData("12a4")]
    public async Task Register_WithFullAadhaar_Returns400(string aadhaar)
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var family = NewFamily("Aadhaar Test");

        var response = await client.PostAsJsonAsync("/api/households",
            family with { Head = family.Head with { AadhaarLast4 = aadhaar } }, AuthTestClient.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_InAnotherVillage_Returns403()
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId); // works in Shivapur only
        var family = NewFamily("Other Village");

        var response = await client.PostAsJsonAsync("/api/households",
            family with { Household = family.Household with { VillageId = LocationSeed.PimpalgaonId } }, AuthTestClient.Json);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_FamilyFromAnotherVillage_Returns404ForSahayak_200ForAdmin()
    {
        var pimpalgaonSahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId, LocationSeed.PimpalgaonId);
        var family = NewFamily("Pimpalgaon Family");
        var created = await RegisterAsync(pimpalgaonSahayak,
            family with { Household = family.Household with { VillageId = LocationSeed.PimpalgaonId } });

        var shivapurSahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId, LocationSeed.ShivapurId);
        var admin = await SignedInClientAsync(IdentitySeed.AdminRoleId);

        Assert.Equal(HttpStatusCode.NotFound, (await shivapurSahayak.GetAsync($"/api/households/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/households/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Detail_SendsOnlyLastFourMobileDigits()
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var family = NewFamily("Mobile Privacy");
        var created = await RegisterAsync(client, family with { Head = family.Head with { Mobile = "9123456789" } });

        var json = await client.GetStringAsync($"/api/households/{created.Id}");

        Assert.DoesNotContain("9123456789", json);
        var detail = System.Text.Json.JsonSerializer.Deserialize<HouseholdDetailDto>(json, AuthTestClient.Json);
        Assert.Equal("6789", detail!.Members.Single().MobileLast4);
    }

    [Fact]
    public async Task List_SearchesByName_AndPages()
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var token = "Srch" + Guid.NewGuid().ToString("N")[..6];
        for (var i = 1; i <= 3; i++)
        {
            await RegisterAsync(client, NewFamily($"{token} Person{i}"));
        }

        var page1 = await client.GetFromJsonAsync<PagedResult<HouseholdListItemDto>>(
            $"/api/households?search={token}&page=1&pageSize=2", AuthTestClient.Json);
        var page2 = await client.GetFromJsonAsync<PagedResult<HouseholdListItemDto>>(
            $"/api/households?search={token}&page=2&pageSize=2", AuthTestClient.Json);

        Assert.Equal(3, page1!.TotalCount);
        Assert.Equal(2, page1.Items.Count);
        Assert.Single(page2!.Items);
        Assert.All(page1.Items.Concat(page2.Items), h => Assert.StartsWith(token, h.HeadNameEn));
    }

    [Fact]
    public async Task Delete_NeedsVillagersDelete_AndIsSoft()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var admin = await SignedInClientAsync(IdentitySeed.AdminRoleId);
        var created = await RegisterAsync(sahayak, NewFamily("To Delete"));

        Assert.Equal(HttpStatusCode.Forbidden, (await sahayak.DeleteAsync($"/api/households/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/households/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/households/{created.Id}")).StatusCode);

        await using var db = fixture.CreateContext();
        Assert.True((await db.Households.IgnoreQueryFilters().SingleAsync(h => h.Id == created.Id)).IsDeleted);
    }

    [Fact]
    public async Task AddMember_ThenEdit_KeepsMobileWhenLeftEmpty()
    {
        var client = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var created = await RegisterAsync(client, NewFamily("Family Head"));
        var member = Person("Ganesh Test") with { Mobile = "9876501234" };

        var add = await client.PostAsJsonAsync($"/api/households/{created.Id}/members",
            new AddMemberRequest(member, RelationToHead.Son, new ConsentInput(true, ConsentMethod.Verbal)), AuthTestClient.Json);
        Assert.Equal(HttpStatusCode.Created, add.StatusCode);
        var personId = await add.Content.ReadFromJsonAsync<int>();

        var edit = await client.PutAsJsonAsync($"/api/people/{personId}",
            new UpdatePersonRequest(member with { Occupation = "Farmer", Mobile = null }, RelationToHead.Son), AuthTestClient.Json);
        Assert.Equal(HttpStatusCode.NoContent, edit.StatusCode);

        await using var db = fixture.CreateContext();
        var saved = await db.People.SingleAsync(p => p.Id == personId);
        Assert.Equal("Farmer", saved.Occupation);
        Assert.Equal("9876501234", saved.Mobile);
    }

    [Fact]
    public async Task Villages_SahayakSeesOnlyOwn_AdminSeesAll()
    {
        var sahayak = await SignedInClientAsync(IdentitySeed.SahayakRoleId);
        var admin = await SignedInClientAsync(IdentitySeed.AdminRoleId);

        var own = await sahayak.GetFromJsonAsync<List<YojanaMitra.Application.Villages.VillageDto>>("/api/villages", AuthTestClient.Json);
        var all = await admin.GetFromJsonAsync<List<YojanaMitra.Application.Villages.VillageDto>>("/api/villages", AuthTestClient.Json);

        Assert.Equal("Shivapur", Assert.Single(own!).NameEn);
        Assert.True(all!.Count >= 5);
    }

    private async Task<HttpClient> SignedInClientAsync(int roleId, params int[] villageIds)
    {
        var user = await TestUsers.CreateAsync(fixture, roleId, villageIds);
        var client = _factory.CreateClient();
        var token = await client.LoginForAccessTokenAsync(user.Mobile, TestUsers.Password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private static async Task<RegisteredHouseholdDto> RegisterAsync(HttpClient client, RegisterHouseholdCommand family)
    {
        var response = await client.PostAsJsonAsync("/api/households", family, AuthTestClient.Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<RegisteredHouseholdDto>(AuthTestClient.Json))!;
    }

    private static RegisterHouseholdCommand NewFamily(string headName) => new(
        new HouseholdDetailsInput(LocationSeed.ShivapurId, RationCardType.Yellow, HouseType.Pucca, CookingFuel.Firewood, false, null),
        Person(headName),
        new ConsentInput(true, ConsentMethod.Verbal));

    private static PersonDetailsInput Person(string name) => new(
        name, null, Gender.Female, new DateOnly(1964, 3, 15), MaritalStatus.Widowed, "Farm labourer", "4821", null, false);

    public void Dispose() => _factory.Dispose();
}
