using MediatR;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.RegisterHousehold;

/// <summary>Registers a family with its head. Consent must be given; it is saved together with the details.</summary>
public sealed record RegisterHouseholdCommand(
    HouseholdDetailsInput Household,
    PersonDetailsInput Head,
    ConsentInput Consent) : IRequest<RegisteredHouseholdDto>;
