using System;
using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.DataAccessLayer;
using Ninject;

namespace F1DriverSystem.Core
{
    public class Logic : ILogic
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<Driver> repository;
        private readonly IDriverAnalyticsService analytics;
        private readonly IRaceResultRemover resultRemover;

        public event EventHandler DriversChanged;

        [Inject]
        public Logic(IRepository<Driver> repository, IUnitOfWork unitOfWork,
            IDriverAnalyticsService analytics, IRaceResultRemover resultRemover)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            this.analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
            this.resultRemover = resultRemover ?? throw new ArgumentNullException(nameof(resultRemover));
            if (!ReferenceEquals(repository, unitOfWork.Drivers))
                throw new ArgumentException("Репозиторий должен принадлежать переданной единице работы.", nameof(repository));
        }

        public Logic(IUnitOfWork unitOfWork, IDriverAnalyticsService analytics)
            : this((unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork))).Drivers,
                unitOfWork, analytics, new RaceResultRemover(unitOfWork))
        {
        }

        public Logic(IUnitOfWork unitOfWork) : this(unitOfWork, new DriverAnalyticsService())
        {
        }

        private int GetNextAvailableId()
        {
            var used = new HashSet<int>(repository.ReadAll().Select(x => x.Id));
            int id = 1;
            while (used.Contains(id)) id++;
            return id;
        }

        private bool IsValid(string name, string team, int points)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   !string.IsNullOrWhiteSpace(team) && points >= 0;
        }

        private void OnDriversChanged()
        {
            DriversChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool AddDriver(string name, string team, int points)
        {
            if (!IsValid(name, team, points)) return false;
            repository.Add(new Driver(GetNextAvailableId(), name.Trim(), team.Trim(), points));
            unitOfWork.Save();
            OnDriversChanged();
            return true;
        }

        public List<Driver> GetAllDrivers()
        {
            return repository.ReadAll().OrderBy(x => x.Id).ToList();
        }

        public Driver FindById(int id)
        {
            return repository.ReadById(id);
        }

        public bool DeleteDriver(int id)
        {
            if (repository.ReadById(id) == null) return false;
            resultRemover.RemoveByDriver(id);
            bool deleted = repository.Delete(id);
            if (deleted)
            {
                unitOfWork.Save();
                OnDriversChanged();
            }
            return deleted;
        }

        public bool UpdateDriver(int id, string name, string team, int points)
        {
            if (!IsValid(name, team, points) || id <= 0) return false;
            bool updated = repository.Update(new Driver(id, name.Trim(), team.Trim(), points));
            if (updated)
            {
                unitOfWork.Save();
                OnDriversChanged();
            }
            return updated;
        }

        public List<Driver> GetDriversByTeam(string team)
        {
            return analytics.FilterByTeam(repository.ReadAll(), team);
        }

        public double CalculateAveragePoints()
        {
            return analytics.CalculateAveragePoints(repository.ReadAll());
        }
    }
}
