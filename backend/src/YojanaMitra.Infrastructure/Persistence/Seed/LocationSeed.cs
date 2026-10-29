using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

/// <summary>Sample pilot area. Replace names and add real LGD codes when the pilot area is chosen.</summary>
public static class LocationSeed
{
    public const int ShivapurId = 1;
    public const int PimpalgaonId = 2;
    public const int SonwadiId = 3;
    public const int WadgaonId = 4;
    public const int RajurId = 5;

    public static readonly District[] Districts =
    [
        new() { Id = 1, NameEn = "[Pilot district]", NameMr = "[पायलट जिल्हा]" },
    ];

    public static readonly Taluka[] Talukas =
    [
        new() { Id = 1, DistrictId = 1, NameEn = "[Pilot taluka]", NameMr = "[पायलट तालुका]" },
    ];

    public static readonly Village[] Villages =
    [
        new() { Id = ShivapurId, TalukaId = 1, NameEn = "Shivapur", NameMr = "शिवापूर" },
        new() { Id = PimpalgaonId, TalukaId = 1, NameEn = "Pimpalgaon", NameMr = "पिंपळगाव" },
        new() { Id = SonwadiId, TalukaId = 1, NameEn = "Sonwadi", NameMr = "सोनवाडी" },
        new() { Id = WadgaonId, TalukaId = 1, NameEn = "Wadgaon", NameMr = "वडगाव" },
        new() { Id = RajurId, TalukaId = 1, NameEn = "Rajur", NameMr = "राजूर" },
    ];
}
