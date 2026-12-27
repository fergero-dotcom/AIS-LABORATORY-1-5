using System;
using System.Collections.Generic;
using F1DriverSystem.DataAccessLayer;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    public class StandingsLogic : IStandingsLogic
    {
        private readonly IReadOnlyRepository<Driver> drivers;
        private readonly IReadOnlyRepository<RaceResult> results;
        private readonly IStandingsCalculator calculator;

        public StandingsLogic(IReadOnlyRepository<Driver> drivers, IReadOnlyRepository<RaceResult> results,
            IStandingsCalculator calculator)
        {
            this.drivers = drivers ?? throw new ArgumentNullException(nameof(drivers));
            this.results = results ?? throw new ArgumentNullException(nameof(results));
            this.calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        }

        public List<DriverStanding> GetDriverStandings()
        {
            return calculator.BuildDrivers(drivers.ReadAll(), results.ReadAll());
        }

        public List<TeamStanding> GetTeamStandings()
        {
            return calculator.BuildTeams(drivers.ReadAll(), results.ReadAll());
        }
    }
}
