using System;
using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;
using Ninject;

namespace F1DriverSystem.Core
{
    public class RaceLogic : IRaceLogic
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<Race> repository;
        private readonly IRaceResultRemover resultRemover;

        public event EventHandler RacesChanged;

        [Inject]
        public RaceLogic(IRepository<Race> repository, IUnitOfWork unitOfWork,
            IRaceResultRemover resultRemover)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            this.resultRemover = resultRemover ?? throw new ArgumentNullException(nameof(resultRemover));
            if (!ReferenceEquals(repository, unitOfWork.Races))
                throw new ArgumentException("Репозиторий должен принадлежать переданной единице работы.", nameof(repository));
        }

        public RaceLogic(IUnitOfWork unitOfWork)
            : this((unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork))).Races,
                unitOfWork, new RaceResultRemover(unitOfWork))
        {
        }

        private int GetNextAvailableId()
        {
            var used = new HashSet<int>(repository.ReadAll().Select(x => x.Id));
            int id = 1;
            while (used.Contains(id)) id++;
            return id;
        }

        public List<Race> GetAllRaces()
        {
            return repository.ReadAll().OrderBy(x => x.Id).ToList();
        }

        public Race FindById(int id)
        {
            return repository.ReadById(id);
        }

        public bool AddRace(string name, string country, int laps)
        {
            if (!IsValid(name, country, laps)) return false;
            repository.Add(new Race(GetNextAvailableId(), name.Trim(), country.Trim(), laps));
            SaveAndNotify();
            return true;
        }

        public bool UpdateRace(int id, string name, string country, int laps)
        {
            if (!IsValid(name, country, laps) || id <= 0) return false;
            bool updated = repository.Update(new Race(id, name.Trim(), country.Trim(), laps));
            if (updated) SaveAndNotify();
            return updated;
        }

        public bool DeleteRace(int id)
        {
            if (repository.ReadById(id) == null) return false;
            resultRemover.RemoveByRace(id);
            bool deleted = repository.Delete(id);
            if (deleted) SaveAndNotify();
            return deleted;
        }

        private void SaveAndNotify()
        {
            unitOfWork.Save();
            RacesChanged?.Invoke(this, EventArgs.Empty);
        }

        private static bool IsValid(string name, string country, int laps)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   !string.IsNullOrWhiteSpace(country) && laps > 0;
        }
    }
}
