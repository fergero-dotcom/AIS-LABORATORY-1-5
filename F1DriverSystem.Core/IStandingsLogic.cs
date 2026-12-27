using System.Collections.Generic;

namespace F1DriverSystem.Core
{
    public interface IStandingsLogic
    {
        List<DriverStanding> GetDriverStandings();

        List<TeamStanding> GetTeamStandings();
    }
}
