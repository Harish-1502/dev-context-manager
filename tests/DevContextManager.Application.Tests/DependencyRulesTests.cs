using DevContextManager.Application;

namespace DevContextManager.Application.Tests;

public sealed class DependencyRulesTests
{
    [Fact]
    public void ApplicationDoesNotReferenceInfrastructureOrUi()
    {
        string[] forbiddenAssemblies =
        [
            "DevContextManager.Infrastructure",
            "DevContextManager.App",
            "PresentationFramework"
        ];

        string?[] referencedAssemblies = typeof(AssemblyMarker)
            .Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToArray();

        Assert.DoesNotContain(
            referencedAssemblies,
            forbiddenAssemblies.Contains);
    }
}