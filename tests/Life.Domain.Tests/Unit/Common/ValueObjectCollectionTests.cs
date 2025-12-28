using FluentAssertions;
using Life.Domain.Common;
using System.Collections.Generic;
using Xunit;

namespace Life.Domain.Tests.Unit.Common
{
    public class ValueObjectCollectionTests
    {
        private class TestValueObject : ValueObject
        {
            public string Name { get; }
            public int Number { get; }

            public TestValueObject(string name, int number)
            {
                Name = name;
                Number = number;
            }

            protected override IEnumerable<object> GetEqualityComponents()
            {
                yield return Name;
                yield return Number;
            }
        }

        [Fact]
        public void Equals_WithSameCollection_ReturnsTrue()
        {
            // Arrange
            var list1 = new List<TestValueObject>
            {
                new("Test1", 1),
                new("Test2", 2)
            };

            var list2 = new List<TestValueObject>
            {
                new("Test1", 1),
                new("Test2", 2)
            };

            // Act & Assert
            list1.Should().BeEquivalentTo(list2);
        }
    }
}
