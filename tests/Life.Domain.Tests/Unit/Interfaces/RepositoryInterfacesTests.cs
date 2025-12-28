using FluentAssertions;
using Life.Domain.Interfaces;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Life.Domain.Tests.Unit.Interfaces
{
    public class RepositoryInterfacesTests
    {
        [Fact]
        public void IBiometricRepository_ShouldHaveExpectedMembers()
        {
            // Arrange
            var mock = new Mock<IBiometricRepository>();
            
            // Act & Assert
            mock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).Verifiable();
            mock.Setup(r => r.AddAsync(It.IsAny<object>())).Verifiable();
            mock.VerifyAll();
        }

        [Fact]
        public void IUnitOfWork_ShouldHaveExpectedMembers()
        {
            // Arrange
            var mock = new Mock<IUnitOfWork>();
            
            // Act & Assert
            mock.Setup(u => u.SaveChangesAsync(default)).Verifiable();
            mock.VerifyAll();
        }
    }
}
