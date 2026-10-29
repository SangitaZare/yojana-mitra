using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using YojanaMitra.Application.Households;

namespace YojanaMitra.UnitTests.Households;

public class MappingConfigurationTests
{
    [Fact]
    public void AllAutoMapperProfiles_AreValid()
    {
        // Fails if a DTO gets a property that no mapping fills (a classic AutoMapper bug).
        var configuration = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(HouseholdMappingProfile).Assembly),
            NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }
}
