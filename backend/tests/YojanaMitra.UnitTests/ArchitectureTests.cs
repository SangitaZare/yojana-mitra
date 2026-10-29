using System.Reflection;

namespace YojanaMitra.UnitTests;

// Clean Architecture: dependencies point inward. These tests fail the build if a layer
// starts referencing an outer layer by mistake.
public class ArchitectureTests
{
    private static string[] ProjectReferencesOf(string assemblyName) =>
        Assembly.Load(assemblyName)
            .GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(name => name.StartsWith("YojanaMitra."))
            .ToArray();

    [Fact]
    public void Domain_DependsOnNoOtherProject()
    {
        Assert.Empty(ProjectReferencesOf("YojanaMitra.Domain"));
    }

    [Fact]
    public void Application_DependsOnlyOnDomain()
    {
        var references = ProjectReferencesOf("YojanaMitra.Application");

        Assert.All(references, name => Assert.Equal("YojanaMitra.Domain", name));
    }
}
