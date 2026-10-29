using MediatR;

namespace YojanaMitra.Application.Households.DeleteHousehold;

/// <summary>Soft delete: the family is hidden everywhere, but the rows stay for history and audit.</summary>
public sealed record DeleteHouseholdCommand(int Id) : IRequest;
