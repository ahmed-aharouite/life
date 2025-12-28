using FluentAssertions;
using Life.Domain.Common;

namespace Life.Domain.Tests.Unit.Common;

public class ValueObjectTests
{
    private class TestAddress : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public string Country { get; }

        public TestAddress(string street, string city, string country)
        {
            Street = street;
            City = city;
            Country = country;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return Country;
        }
    }

    [Fact]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        // Arrange
        var address1 = new TestAddress("123 Main St", "Springfield", "USA");
        var address2 = new TestAddress("123 Main St", "Springfield", "USA");

        // Act & Assert
        address1.Should().Be(address2);
        (address1 == address2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValues_ReturnsFalse()
    {
        // Arrange
        var address1 = new TestAddress("123 Main St", "Springfield", "USA");
        var address2 = new TestAddress("456 Oak Ave", "Shelbyville", "USA");

        // Act & Assert
        address1.Should().NotBe(address2);
        (address1 != address2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_ForSameValues_ReturnsSameValue()
    {
        // Arrange
        var address1 = new TestAddress("123 Main St", "Springfield", "USA");
        var address2 = new TestAddress("123 Main St", "Springfield", "USA");

        // Act & Assert
        address1.GetHashCode().Should().Be(address2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ForDifferentValues_ReturnsDifferentValues()
    {
        // Arrange
        var address1 = new TestAddress("123 Main St", "Springfield", "USA");
        var address2 = new TestAddress("456 Oak Ave", "Shelbyville", "USA");

        // Act & Assert
        address1.GetHashCode().Should().NotBe(address2.GetHashCode());
    }
}
