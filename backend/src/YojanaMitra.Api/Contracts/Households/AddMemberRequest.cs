using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Api.Contracts.Households;

public sealed record AddMemberRequest(PersonDetailsInput Person, RelationToHead RelationToHead, ConsentInput Consent);
