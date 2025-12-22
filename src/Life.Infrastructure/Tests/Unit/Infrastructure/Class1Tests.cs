using FluentAssertions;
using Life.Infrastructure;
using Xunit;

namespace Life.Infrastructure.Tests.Unit.Infrastructure
{
    public class Class1Tests
    {
        [Fact]
        public void Class1_CanBeInstantiated()
        {
            // Act
            var instance = new Class1();

            // Assert
            instance.Should().NotBeNull();
            instance.Should().BeOfType<Class1>();
        }

        [Fact]
        public void Class1_IsPublicClass()
        {
            // Arrange
            var type = typeof(Class1);

            // Act & Assert
            type.IsPublic.Should().BeTrue();
            type.Name.Should().Be("Class1");
            type.Namespace.Should().Be("Life.Infrastructure");
        }

        [Fact]
        public void Class1_HasDefaultConstructor()
        {
            // Act
            var constructor = typeof(Class1).GetConstructor(System.Type.EmptyTypes);

            // Assert
            constructor.Should().NotBeNull();
            constructor.IsPublic.Should().BeTrue();
        }

        [Fact]
        public void Class1_InheritsFromObject()
        {
            // Act & Assert
            typeof(Class1).BaseType.Should().Be(typeof(object));
        }
    }
}
