using System;
using System.Collections.Generic;
using F1DriverSystem.Models;

namespace F1DriverSystem.Core
{
    public interface IRaceLogic
    {
        event EventHandler RacesChanged;

        List<Race> GetAllRaces();

        Race FindById(int id);

        bool AddRace(string name, string country, int laps);

        bool UpdateRace(int id, string name, string country, int laps);

        bool DeleteRace(int id);
    }
}
