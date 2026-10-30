using System.Text.RegularExpressions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using YojanaMitra.Application.Abstractions;

namespace YojanaMitra.Infrastructure.Files;

/// <summary>
/// Keeps files on the server's disk as "yyyy/MM/{random}.ext". The name never comes from the user,
/// so a file name cannot overwrite another file or climb out of the folder ("../../web.config").
/// Azure Blob Storage can replace this class later without touching the handlers.
/// </summary>
public partial class LocalFileStorage(IOptions<FileStorageOptions> options, IHostEnvironment environment, TimeProvider timeProvider)
    : IFileStorage
{
    private readonly string _root = Path.GetFullPath(options.Value.RootPath, environment.ContentRootPath);

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var key = $"{now:yyyy}/{now:MM}/{Guid.NewGuid():N}{extension}";
        var path = FullPath(key);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        // CreateNew: never overwrite an existing file.
        await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await content.CopyToAsync(file, cancellationToken);
        return key;
    }

    public Task<Stream> OpenReadAsync(string key, CancellationToken cancellationToken) =>
        Task.FromResult<Stream>(new FileStream(FullPath(key), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true));

    public Task DeleteAsync(string key, CancellationToken cancellationToken)
    {
        File.Delete(FullPath(key)); // no error when the file is already gone
        return Task.CompletedTask;
    }

    /// <summary>Defence in depth: only keys this class creates are accepted.</summary>
    private string FullPath(string key)
    {
        if (!KeyPattern().IsMatch(key))
        {
            throw new ArgumentException("Invalid file key.", nameof(key));
        }
        return Path.Combine(_root, key);
    }

    [GeneratedRegex(@"^\d{4}/\d{2}/[0-9a-f]{32}\.(pdf|jpg|png)$")]
    private static partial Regex KeyPattern();
}
