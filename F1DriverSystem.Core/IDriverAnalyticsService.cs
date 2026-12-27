using System.Collections.Generic;

namespace F1DriverSystem.Core
{
    public interface IDriverAnalyticsService
    {
        List<Driver> FilterByTeam(IEnumerable<Driver> drivers, string team);

        double CalculateAveragePoints(IEnumerable<Driver> drivers);
    }
}
