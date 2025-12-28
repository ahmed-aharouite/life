using Life.Domain.Interfaces;
using Life.Domain.Physiology;
using Life.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Life.Infrastructure.Repositories
{
    public class BiometricRepository : IBiometricRepository
    {
        private readonly LifeDbContext _context;
        public IUnitOfWork UnitOfWork => _context;

        public BiometricRepository(LifeDbContext context)
        {
            _context = context;
        }

        public async Task<BiometricSnapshot?> GetByIdAsync(Guid id)
        {
            return await _context.BiometricSnapshots.FindAsync(id);
        }

        public async Task AddAsync(BiometricSnapshot biometric)
        {
            await _context.BiometricSnapshots.AddAsync(biometric);
        }

        public void Update(BiometricSnapshot biometric)
        {
            _context.BiometricSnapshots.Update(biometric);
        }

        public void Delete(BiometricSnapshot biometric)
        {
            _context.BiometricSnapshots.Remove(biometric);
        }
    }
}
