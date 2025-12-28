using FluentAssertions;
using Life.Domain.Common;

namespace Life.Domain.Tests.Unit.Common;

public class EntityTests
{
    private class TestEntity : Entity
    {
        public TestEntity() { }
        public string Name { get; set; } = string.Empty;
    }

    [Fact]
    public void Constructor_InitializesWithNewId()
    {
        // Act
        var entity = new TestEntity();

        // Assert
        entity.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Equals_WithSameInstance_ReturnsTrue()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };

        // Act & Assert
        entity.Should().Be(entity);
    }

    [Fact]
    public void Equals_WithDifferentInstances_ReturnsFalse()
    {
        // Arrange
        var entity1 = new TestEntity { Name = "Test 1" };
        var entity2 = new TestEntity { Name = "Test 2" };

        // Act & Assert
        entity1.Should().NotBe(entity2);
    }

    [Fact]
    public void GetHashCode_ForSameInstance_ReturnsSameValue()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };
        var expectedHashCode = entity.GetHashCode();

        // Act
        var actualHashCode = entity.GetHashCode();

        // Assert
        actualHashCode.Should().Be(expectedHashCode);
    }
}
