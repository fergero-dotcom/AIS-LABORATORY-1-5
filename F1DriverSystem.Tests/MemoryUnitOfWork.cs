using F1DriverSystem.Core;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;

namespace F1DriverSystem.Tests
{
    internal sealed class MemoryUnitOfWork : ITransactionalUnitOfWork
    {
        private readonly MemoryRepository<Driver> drivers = new MemoryRepository<Driver>();
        private readonly MemoryRepository<Race> races = new MemoryRepository<Race>();
        private readonly MemoryRepository<RaceResult> results = new MemoryRepository<RaceResult>();

        public IRepository<Driver> Drivers { get { return drivers; } }
        public IRepository<Race> Races { get { return races; } }
        public IRepository<RaceResult> Results { get { return results; } }
        public int SaveCount { get; private set; }

        public void Save()
        {
            drivers.Commit();
            races.Commit();
            results.Commit();
            SaveCount++;
        }

        public void Rollback()
        {
            drivers.Rollback();
            races.Rollback();
            results.Rollback();
        }

        public void Dispose()
        {
        }
    }
}
