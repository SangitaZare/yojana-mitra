namespace YojanaMitra.Infrastructure.Files;

/// <summary>Bound from the "FileStorage" section of appsettings.</summary>
public class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    /// <summary>Folder for uploaded files. A relative path is taken from the API's content root, never wwwroot.</summary>
    public string RootPath { get; set; } = "App_Data/documents";
}
