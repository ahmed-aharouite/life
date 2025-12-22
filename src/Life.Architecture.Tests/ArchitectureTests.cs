using System.Reflection;
using FluentAssertions;
using Life.API;
using Life.Application;
using Life.Domain;
using Life.Infrastructure;
using Life.Domain.Common;
using Life.Application.Common;
using Life.Infrastructure.Repositories;
using Life.Domain.Interfaces;
using NetArchTest.Rules;
using Xunit;

namespace Life.Architecture.Tests
{
    public class ArchitectureTests
    {
        private const string DomainNamespace = "Life.Domain";
        private const string ApplicationNamespace = "Life.Application";
        private const string InfrastructureNamespace = "Life.Infrastructure";
        private const string ApiNamespace = "Life.API";

        [Fact]
        public void Domain_Should_Not_HaveDependencyOnOtherProjects()
        {
            // Arrange
            var assembly = typeof(Entity).Assembly;

            var otherProjects = new[]
            {
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace
            };

            // Act
            var testResult = Types
                .InAssembly(assembly)
                .ShouldNot()
                .HaveDependencyOnAny(otherProjects)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue(GetFailingTypes(testResult));
        }

        [Fact]
        public void Application_Should_Not_HaveDependencyOnInfrastructureOrApi()
        {
            // Arrange
            var assembly = typeof(ServiceResult).Assembly;

            // Act
            var testResult = Types
                .InAssembly(assembly)
                .Should()
                .NotHaveDependencyOnAny(InfrastructureNamespace, ApiNamespace)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue(GetFailingTypes(testResult));
        }

        [Fact]
        public void Handlers_Should_HaveDependencyOnDomain()
        {
            // Arrange
            var assembly = typeof(ServiceResult).Assembly;

            // Act
            var testResult = Types
                .InAssembly(assembly)
                .That()
                .HaveNameEndingWith("Handler")
                .Should()
                .HaveDependencyOn(DomainNamespace)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue(GetFailingTypes(testResult));
        }

        [Fact]
        public void Controllers_Should_HaveDependencyOnApplication()
        {
            // Arrange
            var assembly = typeof(Life.API.Controllers.BiometricController).Assembly;

            // Act
            var testResult = Types
                .InAssembly(assembly)
                .That()
                .HaveNameEndingWith("Controller")
                .Should()
                .HaveDependencyOn(ApplicationNamespace)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue(GetFailingTypes(testResult));
        }

        [Fact]
        public void Repositories_Should_ImplementDomainInterfaces()
        {
            // Arrange
            var assembly = typeof(BiometricRepository).Assembly;

            // Act
            var testResult = Types
                .InAssembly(assembly)
                .That()
                .HaveNameEndingWith("Repository")
                .Should()
                .HaveDependencyOn(DomainNamespace)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue(GetFailingTypes(testResult));
        }

        private static string GetFailingTypes(TestResult result)
        {
            return result.FailingTypeNames != null 
                ? string.Join(", ", result.FailingTypeNames) 
                : string.Empty;
        }
    }
}
