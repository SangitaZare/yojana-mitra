using System.Text;
using YojanaMitra.Application.Documents;

namespace YojanaMitra.UnitTests.Documents;

public class FileSignaturesTests
{
    [Theory]
    [InlineData(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37 }, "application/pdf", ".pdf")] // %PDF-1.7
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 }, "image/jpeg", ".jpg")]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 }, "image/png", ".png")]
    public void AllowedFiles_AreRecognisedFromTheirContent(byte[] header, string contentType, string extension)
    {
        var type = FileSignatures.Detect(header);

        Assert.Equal(new DetectedFileType(contentType, extension), type);
    }

    [Theory]
    [InlineData("MZ\u0090\u0000")] // a Windows .exe, even when renamed to aadhaar.pdf
    [InlineData("<html><script>")] // HTML could run script if served back to a browser
    [InlineData("%PD")] // too short to be a PDF
    [InlineData("")]
    public void OtherFiles_AreRefused(string content)
    {
        Assert.Null(FileSignatures.Detect(Encoding.Latin1.GetBytes(content)));
    }
}
