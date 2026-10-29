using YojanaMitra.Application.Auth.Login;
using YojanaMitra.Application.Schemes.Import;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.UnitTests.Auth;

public class ValidatorTests
{
    [Theory]
    [InlineData("9000000003", true)]
    [InlineData("6123456789", true)]
    [InlineData("5123456789", false)] // Indian mobiles start with 6-9
    [InlineData("90000000", false)]
    [InlineData("+919000000003", false)]
    [InlineData("", false)]
    public void Login_MobileMustBeTenDigitIndianNumber(string mobile, bool valid)
    {
        var result = new LoginCommandValidator().Validate(new LoginCommand(mobile, "password", null));

        Assert.Equal(valid, result.IsValid);
    }

    [Theory]
    [InlineData("https://pmkisan.gov.in", true)]
    [InlineData("http://pmkisan.gov.in", false)]
    [InlineData("javascript:alert(1)", false)]
    public void Import_OfficialUrlMustBeHttps(string url, bool valid)
    {
        var item = new ImportSchemeItem("TEST", "Test", "चाचणी", "परीक्षण", SchemeLevel.Central, SchemeCategory.Other,
            null, null, null, url, null);

        var result = new ImportSchemesCommandValidator().Validate(new ImportSchemesCommand([item]));

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Import_RejectsDuplicateCodes()
    {
        var item = new ImportSchemeItem("TEST", "Test", "चाचणी", "परीक्षण", SchemeLevel.Central, SchemeCategory.Other,
            null, null, null, null, null);

        var result = new ImportSchemesCommandValidator().Validate(new ImportSchemesCommand([item, item]));

        Assert.False(result.IsValid);
    }
}
