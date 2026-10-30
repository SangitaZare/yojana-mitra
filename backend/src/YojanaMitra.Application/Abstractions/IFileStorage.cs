namespace YojanaMitra.Application.Abstractions;

/// <summary>
/// Where uploaded files are kept: outside wwwroot, so a file can never be opened by its address,
/// only through the API (which checks permissions and the village scope first).
/// </summary>
public interface IFileStorage
{
    /// <summary>Saves the content under a new random name and returns its key, e.g. "2026/10/3f2a….pdf".</summary>
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken);

    Task<Stream> OpenReadAsync(string key, CancellationToken cancellationToken);

    /// <summary>Removes the file; does nothing if it is already gone.</summary>
    Task DeleteAsync(string key, CancellationToken cancellationToken);
}
