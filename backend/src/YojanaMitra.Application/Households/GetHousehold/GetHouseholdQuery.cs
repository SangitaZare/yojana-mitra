using MediatR;
using YojanaMitra.Application.Households.Dtos;

namespace YojanaMitra.Application.Households.GetHousehold;

public sealed record GetHouseholdQuery(int Id) : IRequest<HouseholdDetailDto>;
