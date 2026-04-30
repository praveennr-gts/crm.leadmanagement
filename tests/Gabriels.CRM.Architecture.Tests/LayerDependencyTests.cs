using NetArchTest.Rules;

namespace Gabriels.CRM.Architecture.Tests;

public sealed class LayerDependencyTests
{
    private static readonly string DomainAssembly = "Gabriels.CRM.Domain";
    private static readonly string ApplicationAssembly = "Gabriels.CRM.Application";
    private static readonly string InfrastructureAssembly = "Gabriels.CRM.Infrastructure";

    [Fact]
    public void Domain_ShouldNot_DependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Domain.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureAssembly)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain should not reference Infrastructure. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_ShouldNot_DependOn_Application()
    {
        var result = Types.InAssembly(typeof(Domain.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApplicationAssembly)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain should not reference Application. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Application_ShouldNot_DependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureAssembly)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application should not reference Infrastructure. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Shared_ShouldNot_DependOn_Domain()
    {
        var result = Types.InAssembly(typeof(Shared.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(DomainAssembly)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Shared should not reference Domain. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Shared_ShouldNot_DependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Shared.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureAssembly)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Shared should not reference Infrastructure. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void MediatR_Handlers_ShouldBe_Sealed()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .That().ImplementInterface(typeof(MediatR.IRequestHandler<,>))
            .Should().BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All handlers should be sealed. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Repositories_ShouldBe_Sealed()
    {
        var result = Types.InAssembly(typeof(Infrastructure.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Repository")
            .Should().BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All repositories should be sealed. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Validators_ShouldBe_Sealed()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Validator")
            .And().AreNotInterfaces()
            .Should().BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All validators should be sealed. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Validators_ShouldLiveIn_Application()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Validator")
            .Should().ResideInNamespaceContaining("Gabriels.CRM.Application")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All validators should reside in Application namespace. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Repositories_ShouldLiveIn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Infrastructure.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Repository")
            .And().AreNotInterfaces()
            .Should().ResideInNamespaceContaining("Gabriels.CRM.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All repository implementations should reside in Infrastructure. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void RepositoryInterfaces_ShouldLiveIn_Domain()
    {
        var result = Types.InAssembly(typeof(Domain.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Repository")
            .And().AreInterfaces()
            .Should().ResideInNamespaceContaining("Gabriels.CRM.Domain")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All repository interfaces should reside in Domain. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void PipelineBehaviors_ShouldBe_Sealed()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Behavior")
            .Should().BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"All pipeline behaviors should be sealed. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
