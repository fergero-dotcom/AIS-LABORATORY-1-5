using System;
using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    /// <summary>
    /// Сортирует участников по очкам, затем по победам; в личном зачёте учитываются ещё и подиумы.
    /// </summary>
    public class StandingsCalculator : IStandingsCalculator
    {
        /// <inheritdoc />
        public List<DriverStanding> BuildDrivers(IEnumerable<Driver> drivers, IEnumerable<RaceResult> results)
        {
            if (drivers == null) throw new ArgumentNullException(nameof(drivers));
            if (results == null) throw new ArgumentNullException(nameof(results));
            ILookup<int, RaceResult> byDriver = results.ToLookup(x => x.DriverId);
            List<DriverStanding> rows = drivers.Select(x => new DriverStanding
                {
                    Name = x.Name,
                    Team = x.Team,
                    Points = x.Points,
                    Wins = byDriver[x.Id].Count(r => r.Position == 1),
                    Podiums = byDriver[x.Id].Count(r => r.Position <= 3)
                })
                .OrderByDescending(x => x.Points).ThenByDescending(x => x.Wins)
                .ThenByDescending(x => x.Podiums).ThenBy(x => x.Name).ToList();
            for (int i = 0; i < rows.Count; i++) rows[i].Place = i + 1;
            return rows;
        }

        /// <inheritdoc />
        public List<TeamStanding> BuildTeams(IEnumerable<Driver> drivers, IEnumerable<RaceResult> results)
        {
            List<TeamStanding> rows = BuildDrivers(drivers, results)
                .GroupBy(x => x.Team, StringComparer.OrdinalIgnoreCase)
                .Select(x => new TeamStanding
                {
                    Team = x.Key,
                    Drivers = x.Count(),
                    Points = x.Sum(d => d.Points),
                    Wins = x.Sum(d => d.Wins)
                })
                .OrderByDescending(x => x.Points).ThenByDescending(x => x.Wins)
                .ThenBy(x => x.Team).ToList();
            for (int i = 0; i < rows.Count; i++) rows[i].Place = i + 1;
            return rows;
        }
    }
}
