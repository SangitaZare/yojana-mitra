using MediatR;
using YojanaMitra.Application.Documents.Dtos;

namespace YojanaMitra.Application.Documents.GetHouseholdDocuments;

/// <summary>All documents of all members of one family (one call for the profile's Documents tab).</summary>
public sealed record GetHouseholdDocumentsQuery(int HouseholdId) : IRequest<IReadOnlyList<PersonDocumentDto>>;
