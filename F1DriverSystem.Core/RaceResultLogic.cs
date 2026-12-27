using System;
using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;
using Ninject;

namespace F1DriverSystem.Core
{
    public class RaceResultLogic : IRaceResultLogic
    {
        private readonly ITransactionalUnitOfWork unitOfWork;
        private readonly IPointsSystem pointsSystem;
        private readonly IDriverPointsLedger ledger;

        public event EventHandler ResultsChanged;

        [Inject]
        public RaceResultLogic(ITransactionalUnitOfWork unitOfWork, IPointsSystem pointsSystem,
            IDriverPointsLedger ledger)
        {
            this.unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            this.pointsSystem = pointsSystem ?? throw new ArgumentNullException(nameof(pointsSystem));
            this.ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        }

        public RaceResultLogic(ITransactionalUnitOfWork unitOfWork, IPointsSystem pointsSystem)
            : this(unitOfWork, pointsSystem, new DriverPointsLedger(
                (unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork))).Drivers))
        {
        }

        public List<RaceResult> GetResults(int raceId)
        {
            return unitOfWork.Results.ReadAll().Where(x => x.RaceId == raceId)
                .OrderBy(x => x.Position).ToList();
        }

        public ResultStatus AddResult(int raceId, int driverId, int position)
        {
            if (position < 1) return ResultStatus.InvalidPosition;
            if (unitOfWork.Races.ReadById(raceId) == null) return ResultStatus.RaceNotFound;
            if (unitOfWork.Drivers.ReadById(driverId) == null) return ResultStatus.DriverNotFound;

            List<RaceResult> raceResults = GetResults(raceId);
            if (raceResults.Any(x => x.DriverId == driverId)) return ResultStatus.DriverAlreadyInRace;
            if (raceResults.Any(x => x.Position == position)) return ResultStatus.PositionTaken;

            int points = pointsSystem.GetPoints(position);
            return Execute(() =>
            {
                unitOfWork.Results.Add(new RaceResult(GetNextAvailableId(), raceId, driverId, position, points));
                return ledger.Change(driverId, points) ? ResultStatus.Success : ResultStatus.DriverNotFound;
            });
        }

        public ResultStatus ChangePosition(int resultId, int position)
        {
            if (position < 1) return ResultStatus.InvalidPosition;
            RaceResult result = unitOfWork.Results.ReadById(resultId);
            if (result == null) return ResultStatus.ResultNotFound;
            if (GetResults(result.RaceId).Any(x => x.Id != resultId && x.Position == position))
                return ResultStatus.PositionTaken;

            int points = pointsSystem.GetPoints(position);
            int delta = points - result.Points;
            result.Position = position;
            result.Points = points;
            return Execute(() =>
            {
                if (!unitOfWork.Results.Update(result)) return ResultStatus.ResultNotFound;
                return ledger.Change(result.DriverId, delta) ? ResultStatus.Success : ResultStatus.DriverNotFound;
            });
        }

        public ResultStatus DeleteResult(int resultId)
        {
            RaceResult result = unitOfWork.Results.ReadById(resultId);
            if (result == null) return ResultStatus.ResultNotFound;
            return Execute(() =>
            {
                if (!unitOfWork.Results.Delete(resultId)) return ResultStatus.ResultNotFound;
                return ledger.Change(result.DriverId, -result.Points)
                    ? ResultStatus.Success : ResultStatus.DriverNotFound;
            });
        }

        private ResultStatus Execute(Func<ResultStatus> work)
        {
            ResultStatus status;
            try
            {
                status = work();
                if (status == ResultStatus.Success) unitOfWork.Save();
                else unitOfWork.Rollback();
            }
            catch
            {
                try { unitOfWork.Rollback(); } catch { }
                throw;
            }
            if (status == ResultStatus.Success) ResultsChanged?.Invoke(this, EventArgs.Empty);
            return status;
        }

        private int GetNextAvailableId()
        {
            var used = new HashSet<int>(unitOfWork.Results.ReadAll().Select(x => x.Id));
            int id = 1;
            while (used.Contains(id)) id++;
            return id;
        }
    }
}
