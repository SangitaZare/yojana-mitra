using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.RegisterHousehold;

public class RegisterHouseholdCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    IYojanaPatraNumberGenerator patraNumbers,
    TimeProvider timeProvider,
    ILogger<RegisterHouseholdCommandHandler> logger) : IRequestHandler<RegisterHouseholdCommand, RegisteredHouseholdDto>
{
    public async Task<RegisteredHouseholdDto> Handle(RegisterHouseholdCommand request, CancellationToken cancellationToken)
    {
        var villageId = request.Household.VillageId;
        if (!await db.Villages.AnyAsync(v => v.Id == villageId, cancellationToken))
        {
            throw new ValidationException([new ValidationFailure("Household.VillageId", "This village does not exist.")]);
        }
        await access.EnsureCanWriteToVillageAsync(villageId, cancellationToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var household = new Household
        {
            YojanaPatraNo = await patraNumbers.NextAsync(cancellationToken),
            CreatedByUserId = currentUser.UserId,
        };
        request.Household.ApplyTo(household);

        var head = new Person { IsHead = true, RelationToHead = RelationToHead.Self };
        request.Head.ApplyTo(head);
        // Consent is part of the same save: details are never stored without it.
        head.Consents.Add(new ConsentRecord { GivenAtUtc = now, CollectedByUserId = currentUser.UserId, Method = request.Consent.Method });
        household.Members.Add(head);

        db.Households.Add(household);
        await db.SaveChangesAsync(cancellationToken);

        db.AddAudit(currentUser.UserId, "HouseholdRegistered", nameof(Household), household.Id, now);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Household {HouseholdId} registered by user {UserId}", household.Id, currentUser.UserId);
        return new RegisteredHouseholdDto(household.Id, household.YojanaPatraNo);
    }
}
