using MediatR;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.UpdateHousehold;

public sealed record UpdateHouseholdCommand(int Id, HouseholdDetailsInput Household) : IRequest;
