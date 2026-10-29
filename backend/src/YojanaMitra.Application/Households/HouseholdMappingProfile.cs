using AutoMapper;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Application.Villages;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households;

/// <summary>
/// Entity → DTO maps. Used with ProjectTo, so AutoMapper turns them into a SQL SELECT of only the
/// needed columns (no entities are loaded, nothing extra leaves the database).
/// </summary>
public class HouseholdMappingProfile : Profile
{
    public HouseholdMappingProfile()
    {
        CreateMap<Village, VillageDto>();

        CreateMap<Person, PersonDto>()
            .ForCtorParam(nameof(PersonDto.MobileLast4), o => o.MapFrom(p =>
                p.Mobile == null ? null : p.Mobile.Substring(p.Mobile.Length - 4)))
            .ForCtorParam(nameof(PersonDto.LatestConsent), o => o.MapFrom(p => p.Consents
                .OrderByDescending(c => c.GivenAtUtc)
                .Select(c => new ConsentDto(c.GivenAtUtc, c.Method))
                .FirstOrDefault()));

        CreateMap<Household, HouseholdListItemDto>()
            .ForCtorParam(nameof(HouseholdListItemDto.HeadNameEn), o => o.MapFrom(h =>
                h.Members.Where(m => m.IsHead).Select(m => m.FullNameEn).FirstOrDefault() ?? string.Empty))
            .ForCtorParam(nameof(HouseholdListItemDto.HeadNameMr), o => o.MapFrom(h =>
                h.Members.Where(m => m.IsHead).Select(m => m.FullNameMr).FirstOrDefault()))
            .ForCtorParam(nameof(HouseholdListItemDto.MemberCount), o => o.MapFrom(h => h.Members.Count));

        CreateMap<Household, HouseholdDetailDto>()
            .ForCtorParam(nameof(HouseholdDetailDto.Members), o => o.MapFrom(h => h.Members
                .OrderByDescending(m => m.IsHead)
                .ThenBy(m => m.DateOfBirth)));
    }
}
