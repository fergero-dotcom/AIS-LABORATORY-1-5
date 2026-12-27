using System.Collections.Generic;

namespace F1DriverSystem.Core
{
    /// <summary>Возвращает текущие таблицы чемпионата.</summary>
    public interface IStandingsLogic
    {
        /// <summary>Возвращает личный зачёт.</summary>
        List<DriverStanding> GetDriverStandings();

        /// <summary>Возвращает командный зачёт.</summary>
        List<TeamStanding> GetTeamStandings();
    }
}
