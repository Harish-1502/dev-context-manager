using DevContextManager.Domain;

namespace DevContextManager.Domain.Tests;

public sealed class DependencyRulesTests
{
    [Fact]
    public void DomainDoesNotReferenceOuterLayers()
    {
        string[] forbiddenAssemblies =
        [
            "DevContextManager.Application",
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