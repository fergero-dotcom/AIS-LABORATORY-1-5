using F1DriverSystem.Core;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;

namespace F1DriverSystem.Tests
{
    /// <summary>
    /// Единица работы в памяти: считает вызовы Save и умеет откатывать несохранённые изменения.
    /// </summary>
    internal sealed class MemoryUnitOfWork : ITransactionalUnitOfWork
    {
        private readonly MemoryRepository<Driver> drivers = new MemoryRepository<Driver>();
        private readonly MemoryRepository<Race> races = new MemoryRepository<Race>();
        private readonly MemoryRepository<RaceResult> results = new MemoryRepository<RaceResult>();

        /// <summary>Репозиторий гонщиков в памяти.</summary>
        public IRepository<Driver> Drivers { get { return drivers; } }
        /// <summary>Репозиторий этапов в памяти.</summary>
        public IRepository<Race> Races { get { return races; } }
        /// <summary>Репозиторий результатов в памяти.</summary>
        public IRepository<RaceResult> Results { get { return results; } }
        /// <summary>Сколько раз была зафиксирована единица работы.</summary>
        public int SaveCount { get; private set; }

        /// <summary>Фиксирует изменения.</summary>
        public void Save()
        {
            drivers.Commit();
            races.Commit();
            results.Commit();
            SaveCount++;
        }

        /// <summary>Возвращает данные к последнему сохранению.</summary>
        public void Rollback()
        {
            drivers.Rollback();
            races.Rollback();
            results.Rollback();
        }

        /// <summary>Освобождать нечего.</summary>
        public void Dispose()
        {
        }
    }
}
