using YojanaMitra.Application.Documents;
using YojanaMitra.Application.Documents.ReviewDocument;
using YojanaMitra.Application.Documents.UploadDocument;

namespace YojanaMitra.UnitTests.Documents;

public class DocumentValidatorTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(FileSignatures.MaxSizeBytes, true)]
    [InlineData(0, false)] // no file chosen
    [InlineData(FileSignatures.MaxSizeBytes + 1, false)]
    public void Upload_FileMustBeBetween1ByteAnd5MB(long length, bool valid)
    {
        var result = new UploadDocumentCommandValidator().Validate(new UploadDocumentCommand(1, 1, Stream.Null, length));

        Assert.Equal(valid, result.IsValid);
        if (!valid)
        {
            Assert.Equal("File", Assert.Single(result.Errors).PropertyName);
        }
    }

    [Theory]
    [InlineData(true, null, true)]
    [InlineData(false, "Photo is blurred", true)]
    [InlineData(false, null, false)] // a rejection must say why
    [InlineData(false, "   ", false)]
    public void Review_RejectionNeedsAReason(bool approve, string? reason, bool valid)
    {
        var result = new ReviewDocumentCommandValidator().Validate(new ReviewDocumentCommand(1, approve, reason));

        Assert.Equal(valid, result.IsValid);
    }
}
