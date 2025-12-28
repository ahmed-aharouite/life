using Life.Domain.Physiology;
using System;
using System.Threading.Tasks;

namespace Life.Domain.Interfaces
{
    public interface IBiometricRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<BiometricSnapshot?> GetByIdAsync(Guid id);
        Task AddAsync(BiometricSnapshot biometric);
        void Update(BiometricSnapshot biometric);
        void Delete(BiometricSnapshot biometric);
    }
}
