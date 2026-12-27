using System.Collections.Generic;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    /// <summary>Рассчитывает таблицы чемпионата по переданным данным, не обращаясь к хранилищу.</summary>
    public interface IStandingsCalculator
    {
        /// <summary>Строит личный зачёт.</summary>
        List<DriverStanding> BuildDrivers(IEnumerable<Driver> drivers, IEnumerable<RaceResult> results);

        /// <summary>Строит командный зачёт.</summary>
        List<TeamStanding> BuildTeams(IEnumerable<Driver> drivers, IEnumerable<RaceResult> results);
    }
}
