namespace YojanaMitra.Application.Documents.Dtos;

/// <summary>A stored file, ready to stream to the browser.</summary>
public sealed record DocumentFile(Stream Content, string ContentType);
