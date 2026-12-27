using System;
using System.Collections.Generic;
using System.Linq;

namespace F1DriverSystem.Core
{
    public class DriverAnalyticsService : IDriverAnalyticsService
    {
        public List<Driver> FilterByTeam(IEnumerable<Driver> drivers, string team)
        {
            if (drivers == null) throw new ArgumentNullException(nameof(drivers));
            if (string.IsNullOrWhiteSpace(team)) return new List<Driver>();
            string wanted = team.Trim();
            return drivers.Where(x =>
                string.Equals(x.Team, wanted, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public double CalculateAveragePoints(IEnumerable<Driver> drivers)
        {
            if (drivers == null) throw new ArgumentNullException(nameof(drivers));
            var list = drivers.ToList();
            return list.Count == 0 ? 0 : list.Average(x => (double)x.Points);
        }
    }
}
