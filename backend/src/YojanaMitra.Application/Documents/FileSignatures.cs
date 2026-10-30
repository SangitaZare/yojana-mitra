namespace YojanaMitra.Application.Documents;

/// <summary>An allowed upload type, recognised from the file's first bytes.</summary>
public sealed record DetectedFileType(string ContentType, string Extension);

/// <summary>
/// Decides the file type from its content ("magic numbers"), never from the file name or the
/// Content-Type the browser sends: both are chosen by the client and easy to fake.
/// </summary>
public static class FileSignatures
{
    public const long MaxSizeBytes = 5 * 1024 * 1024;

    private static readonly (byte[] Signature, DetectedFileType Type)[] Allowed =
    [
        ("%PDF-"u8.ToArray(), new DetectedFileType("application/pdf", ".pdf")),
        ([0xFF, 0xD8, 0xFF], new DetectedFileType("image/jpeg", ".jpg")),
        ([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], new DetectedFileType("image/png", ".png")),
    ];

    /// <summary>The type of the file, or null when it is not a PDF, JPG or PNG.</summary>
    public static DetectedFileType? Detect(ReadOnlySpan<byte> header)
    {
        foreach (var (signature, type) in Allowed)
        {
            if (header.StartsWith(signature))
            {
                return type;
            }
        }
        return null;
    }
}
