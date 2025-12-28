using Life.Domain.Physiology;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Life.Domain.Interfaces
{
    public interface ISleepArchitectureRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<SleepArchitecture?> GetByIdAsync(Guid id);
        Task<SleepArchitecture?> GetLatestAsync();
        Task<IEnumerable<SleepArchitecture>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<SleepArchitecture>> GetBestRecoverySleepsAsync(int count);
        Task AddAsync(SleepArchitecture sleepArchitecture);
        void Update(SleepArchitecture sleepArchitecture);
        void Delete(SleepArchitecture sleepArchitecture);
    }
}
