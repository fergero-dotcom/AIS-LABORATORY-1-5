using System.Collections.Generic;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    public interface IStandingsCalculator
    {
        List<DriverStanding> BuildDrivers(IEnumerable<Driver> drivers, IEnumerable<RaceResult> results);

        List<TeamStanding> BuildTeams(IEnumerable<Driver> drivers, IEnumerable<RaceResult> results);
    }
}
