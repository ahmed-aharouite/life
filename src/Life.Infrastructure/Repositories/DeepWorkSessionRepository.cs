using Life.Domain.Interfaces;
using Life.Domain.Professional;
using Life.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Life.Infrastructure.Repositories
{
    public class DeepWorkSessionRepository : IDeepWorkSessionRepository
    {
        private readonly LifeDbContext _context;
        public IUnitOfWork UnitOfWork => _context;

        public DeepWorkSessionRepository(LifeDbContext context)
        {
            _context = context;
        }

        public async Task<DeepWorkSession> GetByIdAsync(Guid id)
        {
            return await _context.DeepWorkSessions.FindAsync(id);
        }

        public async Task AddAsync(DeepWorkSession session)
        {
            await _context.DeepWorkSessions.AddAsync(session);
        }

        public void Update(DeepWorkSession session)
        {
            _context.DeepWorkSessions.Update(session);
        }

        public void Delete(DeepWorkSession session)
        {
            _context.DeepWorkSessions.Remove(session);
        }
    }
}
