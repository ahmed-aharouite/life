using FluentAssertions;
using Life.API.Controllers;
using Life.Application;
using Life.Domain;
using Life.Infrastructure;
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
            var assembly = typeof(Domain.AssemblyReference).Assembly;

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
                .HaveDependencyOnAll(otherProjects)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Controllers_Should_Not_HaveDependencyOnInfrastructure()
        {
            // Arrange
            var assembly = typeof(BiometricController).Assembly;

            // Act
            var testResult = Types
                .InAssembly(assembly)
                .That()
                .Inherit(typeof(ControllerBase))
                .ShouldNot()
                .HaveDependencyOn(InfrastructureNamespace)
                .GetResult();

            // Assert
            testResult.IsSuccessful.Should().BeTrue();
        }
    }
}
