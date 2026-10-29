using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.Dtos;

public sealed record ConsentDto(DateTime GivenAtUtc, ConsentMethod Method);
