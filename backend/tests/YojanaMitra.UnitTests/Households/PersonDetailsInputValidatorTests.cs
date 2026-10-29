using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.UnitTests.Households;

public class PersonDetailsInputValidatorTests
{
    /// <summary>A fixed "today" so the tests give the same result every day.</summary>
    private sealed class FixedTime() : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 10, 29, 6, 0, 0, TimeSpan.Zero);
    }

    private static readonly PersonDetailsInputValidator Validator = new(new FixedTime());

    private static PersonDetailsInput Valid() => new(
        "Laxmibai Shinde", "लक्ष्मीबाई शिंदे", Gender.Female, new DateOnly(1964, 3, 15),
        MaritalStatus.Widowed, "Farm labourer", "4821", "9000003410", false);

    [Fact]
    public void ValidPerson_Passes() => Assert.True(Validator.Validate(Valid()).IsValid);

    [Theory]
    [InlineData("123456789012", false)] // a full Aadhaar number is never accepted
    [InlineData("482", false)]
    [InlineData("48a1", false)]
    [InlineData("4821", true)]
    [InlineData(null, true)] // optional
    public void AadhaarLast4_OnlyFourDigits(string? aadhaar, bool valid) =>
        Assert.Equal(valid, Validator.Validate(Valid() with { AadhaarLast4 = aadhaar }).IsValid);

    [Fact]
    public void DateOfBirth_InTheFuture_Fails() =>
        Assert.False(Validator.Validate(Valid() with { DateOfBirth = new DateOnly(2026, 10, 30) }).IsValid);

    [Fact]
    public void DateOfBirth_Today_Passes() =>
        Assert.True(Validator.Validate(Valid() with { DateOfBirth = new DateOnly(2026, 10, 29) }).IsValid);

    [Fact]
    public void DateOfBirth_MoreThan120YearsAgo_Fails() =>
        Assert.False(Validator.Validate(Valid() with { DateOfBirth = new DateOnly(1900, 1, 1) }).IsValid);

    [Theory]
    [InlineData("12345", false)]
    [InlineData("5123456789", false)]
    [InlineData("9123456789", true)]
    [InlineData(null, true)]
    public void Mobile_TenDigitIndianNumber(string? mobile, bool valid) =>
        Assert.Equal(valid, Validator.Validate(Valid() with { Mobile = mobile }).IsValid);
}
