using FluentValidation;

namespace YojanaMitra.Application.Documents.GetVerificationQueue;

public class GetVerificationQueueQueryValidator : AbstractValidator<GetVerificationQueueQuery>
{
    public GetVerificationQueueQueryValidator()
    {
        RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}
