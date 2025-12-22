using Life.Domain.Psychology;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Life.Domain.Interfaces
{
    public interface ICbtJournalEntryRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<CbtJournalEntry> GetByIdAsync(Guid id);
        Task<IEnumerable<CbtJournalEntry>> GetAllAsync();
        Task AddAsync(CbtJournalEntry entry);
        void Update(CbtJournalEntry entry);
        void Delete(CbtJournalEntry entry);
    }
}
