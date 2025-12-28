using Life.Domain.Interfaces;
using Life.Domain.Physiology;
using Life.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Life.Infrastructure.Repositories
{
    public class SleepArchitectureRepository : ISleepArchitectureRepository
    {
        private readonly LifeDbContext _context;
        public IUnitOfWork UnitOfWork => _context;

        public SleepArchitectureRepository(LifeDbContext context)
        {
            _context = context;
        }

        public async Task<SleepArchitecture?> GetByIdAsync(Guid id)
        {
            return await _context.SleepArchitectures.FindAsync(id);
        }

        public async Task<SleepArchitecture?> GetLatestAsync()
        {
            return await _context.SleepArchitectures
                .OrderByDescending(s => s.BedTime)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<SleepArchitecture>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.SleepArchitectures
                .Where(s => s.BedTime >= startDate && s.BedTime <= endDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<SleepArchitecture>> GetBestRecoverySleepsAsync(int count)
        {
            return await _context.SleepArchitectures
                .OrderByDescending(s => s.CalculateRecoveryScore())
                .Take(count)
                .ToListAsync();
        }

        public async Task AddAsync(SleepArchitecture sleepArchitecture)
        {
            await _context.SleepArchitectures.AddAsync(sleepArchitecture);
        }

        public void Update(SleepArchitecture sleepArchitecture)
        {
            _context.SleepArchitectures.Update(sleepArchitecture);
        }

        public void Delete(SleepArchitecture sleepArchitecture)
        {
            _context.SleepArchitectures.Remove(sleepArchitecture);
        }
    }
}
