using MediatR;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.AddMember;

/// <summary>Adds a family member (each member gives their own consent). Returns the new person's id.</summary>
public sealed record AddMemberCommand(
    int HouseholdId,
    PersonDetailsInput Person,
    RelationToHead RelationToHead,
    ConsentInput Consent) : IRequest<int>;
