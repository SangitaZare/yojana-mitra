using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households.Inputs;

public static class PersonDetailsInputExtensions
{
    /// <summary>Copies form values onto the entity. An empty mobile keeps the current number.</summary>
    public static void ApplyTo(this PersonDetailsInput input, Person person)
    {
        person.FullNameEn = input.FullNameEn.Trim();
        person.FullNameMr = string.IsNullOrWhiteSpace(input.FullNameMr) ? null : input.FullNameMr.Trim();
        person.Gender = input.Gender;
        person.DateOfBirth = input.DateOfBirth;
        person.MaritalStatus = input.MaritalStatus;
        person.Occupation = string.IsNullOrWhiteSpace(input.Occupation) ? null : input.Occupation.Trim();
        person.AadhaarLast4 = string.IsNullOrEmpty(input.AadhaarLast4) ? null : input.AadhaarLast4;
        person.IsStudent = input.IsStudent;

        if (!string.IsNullOrEmpty(input.Mobile))
        {
            person.Mobile = input.Mobile;
        }
    }

    public static void ApplyTo(this HouseholdDetailsInput input, Household household)
    {
        household.VillageId = input.VillageId;
        household.RationCardType = input.RationCardType;
        household.HouseType = input.HouseType;
        household.CookingFuel = input.CookingFuel;
        household.HasLpgConnection = input.HasLpgConnection;
        household.AnnualIncomeRupees = input.AnnualIncomeRupees;
    }
}
