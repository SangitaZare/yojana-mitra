using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Api.Contracts.Households;

public sealed record UpdatePersonRequest(PersonDetailsInput Person, RelationToHead RelationToHead);
