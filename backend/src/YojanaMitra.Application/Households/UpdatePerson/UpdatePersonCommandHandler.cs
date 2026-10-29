using FluentValidation;
using FluentValidation.Results;
using MediatR;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.UpdatePerson;

public class UpdatePersonCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<UpdatePersonCommand>
{
    public async Task Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        var person = await db.FindPersonAsync(access, request.Id, cancellationToken);

        if (!person.IsHead)
        {
            if (request.RelationToHead == RelationToHead.Self)
            {
                throw new ValidationException([new ValidationFailure(nameof(request.RelationToHead), "Only the head of the family can be 'Self'.")]);
            }
            person.RelationToHead = request.RelationToHead;
        }

        request.Person.ApplyTo(person);
        db.AddAudit(currentUser.UserId, "PersonUpdated", nameof(Person), person.Id, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);
    }
}
