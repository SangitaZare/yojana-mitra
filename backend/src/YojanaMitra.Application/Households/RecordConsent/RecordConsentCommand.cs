using MediatR;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.RecordConsent;

/// <summary>Records consent again (e.g. signed form collected later). Earlier records are kept as history.</summary>
public sealed record RecordConsentCommand(int PersonId, ConsentInput Consent) : IRequest;
