using System;
using F1DriverSystem.DataAccessLayer;

namespace F1DriverSystem.Core
{
    public class DriverPointsLedger : IDriverPointsLedger
    {
        private readonly IRepository<Driver> drivers;

        public DriverPointsLedger(IRepository<Driver> drivers)
        {
            this.drivers = drivers ?? throw new ArgumentNullException(nameof(drivers));
        }

        public bool Change(int driverId, int delta)
        {
            Driver driver = drivers.ReadById(driverId);
            if (driver == null) return false;
            if (delta == 0) return true;
            driver.Points = Math.Max(0, driver.Points + delta);
            return drivers.Update(driver);
        }
    }
}
