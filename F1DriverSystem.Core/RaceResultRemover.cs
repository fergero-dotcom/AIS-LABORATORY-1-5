using System;
using System.Linq;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;
using Ninject;

namespace F1DriverSystem.Core
{
    /// <summary>Удаляет связанные результаты в рамках текущей единицы работы.</summary>
    public class RaceResultRemover : IRaceResultRemover
    {
        private readonly IRepository<RaceResult> results;
        private readonly IDriverPointsLedger ledger;

        /// <summary>Получает зависимости через конструктор.</summary>
        [Inject]
        public RaceResultRemover(IRepository<RaceResult> results, IDriverPointsLedger ledger)
        {
            this.results = results ?? throw new ArgumentNullException(nameof(results));
            this.ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        }

        /// <summary>Создаёт сервис с репозиториями указанной единицы работы.</summary>
        public RaceResultRemover(IUnitOfWork unitOfWork)
            : this((unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork))).Results,
                new DriverPointsLedger(unitOfWork.Drivers))
        {
        }

        /// <inheritdoc />
        public void RemoveByRace(int raceId)
        {
            foreach (RaceResult result in results.ReadAll().Where(x => x.RaceId == raceId))
            {
                ledger.Change(result.DriverId, -result.Points);
                results.Delete(result.Id);
            }
        }

        /// <inheritdoc />
        public void RemoveByDriver(int driverId)
        {
            foreach (RaceResult result in results.ReadAll().Where(x => x.DriverId == driverId))
                results.Delete(result.Id);
        }
    }
}
