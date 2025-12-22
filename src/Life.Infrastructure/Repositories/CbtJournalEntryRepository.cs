using Life.Domain.Interfaces;
using Life.Domain.Psychology;
using Life.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Life.Infrastructure.Repositories
{
    public class CbtJournalEntryRepository : ICbtJournalEntryRepository
    {
        private readonly LifeDbContext _context;
        public IUnitOfWork UnitOfWork => _context;

        public CbtJournalEntryRepository(LifeDbContext context)
        {
            _context = context;
        }

        public async Task<CbtJournalEntry> GetByIdAsync(Guid id)
        {
            return await _context.CbtJournalEntries.FindAsync(id);
        }

        public async Task<IEnumerable<CbtJournalEntry>> GetAllAsync()
        {
            return await _context.CbtJournalEntries.ToListAsync();
        }

        public async Task AddAsync(CbtJournalEntry entry)
        {
            await _context.CbtJournalEntries.AddAsync(entry);
        }

        public void Update(CbtJournalEntry entry)
        {
            _context.CbtJournalEntries.Update(entry);
        }

        public void Delete(CbtJournalEntry entry)
        {
            _context.CbtJournalEntries.Remove(entry);
        }
    }
}
