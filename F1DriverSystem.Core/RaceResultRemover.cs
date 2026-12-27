using System;
using System.Linq;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;
using Ninject;

namespace F1DriverSystem.Core
{
    public class RaceResultRemover : IRaceResultRemover
    {
        private readonly IRepository<RaceResult> results;
        private readonly IDriverPointsLedger ledger;

        [Inject]
        public RaceResultRemover(IRepository<RaceResult> results, IDriverPointsLedger ledger)
        {
            this.results = results ?? throw new ArgumentNullException(nameof(results));
            this.ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        }

        public RaceResultRemover(IUnitOfWork unitOfWork)
            : this((unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork))).Results,
                new DriverPointsLedger(unitOfWork.Drivers))
        {
        }

        public void RemoveByRace(int raceId)
        {
            foreach (RaceResult result in results.ReadAll().Where(x => x.RaceId == raceId))
            {
                ledger.Change(result.DriverId, -result.Points);
                results.Delete(result.Id);
            }
        }

        public void RemoveByDriver(int driverId)
        {
            foreach (RaceResult result in results.ReadAll().Where(x => x.DriverId == driverId))
                results.Delete(result.Id);
        }
    }
}
