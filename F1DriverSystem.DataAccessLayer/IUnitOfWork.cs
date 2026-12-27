using System;
using F1DriverSystem.Core;
using F1DriverSystem.Models;

namespace F1DriverSystem.DataAccessLayer
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Driver> Drivers { get; }

        IRepository<Race> Races { get; }

        IRepository<RaceResult> Results { get; }

        void Save();
    }
}
