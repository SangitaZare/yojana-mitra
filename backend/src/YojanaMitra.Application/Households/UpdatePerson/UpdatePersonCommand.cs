using MediatR;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.UpdatePerson;

/// <param name="RelationToHead">Ignored for the head of the family (always Self).</param>
public sealed record UpdatePersonCommand(int Id, PersonDetailsInput Person, RelationToHead RelationToHead) : IRequest;
