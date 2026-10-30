using AutoMapper;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Documents;

public class DocumentMappingProfile : Profile
{
    public DocumentMappingProfile()
    {
        CreateMap<DocumentType, DocumentTypeDto>();

        CreateMap<PersonDocument, PersonDocumentDto>()
            .ForCtorParam(nameof(PersonDocumentDto.UploadedByName), o => o.MapFrom(d => d.UploadedByUser.FullName))
            .ForCtorParam(nameof(PersonDocumentDto.VerifiedByName), o => o.MapFrom(d =>
                d.VerifiedByUser == null ? null : d.VerifiedByUser.FullName));
    }
}
