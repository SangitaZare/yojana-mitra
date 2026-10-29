using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.Inputs;

/// <param name="Given">Must be true: details are never saved without the villager's consent.</param>
public sealed record ConsentInput(bool Given, ConsentMethod Method);
