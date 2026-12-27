using System;
using System.Collections.Generic;

namespace F1DriverSystem.Core
{
    public interface ILogic
    {
        event EventHandler DriversChanged;

        bool AddDriver(string name, string team, int points);

        List<Driver> GetAllDrivers();

        Driver FindById(int id);

        bool DeleteDriver(int id);

        bool UpdateDriver(int id, string name, string team, int points);

        List<Driver> GetDriversByTeam(string team);

        double CalculateAveragePoints();
    }
}
