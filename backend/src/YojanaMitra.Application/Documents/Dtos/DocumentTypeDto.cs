namespace YojanaMitra.Application.Documents.Dtos;

public sealed record DocumentTypeDto(
    int Id,
    string Code,
    string NameEn,
    string NameMr,
    string NameHi,
    string HowToGetEn,
    string HowToGetMr,
    string HowToGetHi,
    string? HelpUrl);
