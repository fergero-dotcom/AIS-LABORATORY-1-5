using System;
using F1DriverSystem.DataAccessLayer;

namespace F1DriverSystem.Core
{
    /// <summary>Изменяет сумму очков гонщика через репозиторий.</summary>
    public class DriverPointsLedger : IDriverPointsLedger
    {
        private readonly IRepository<Driver> drivers;

        /// <summary>Получает репозиторий гонщиков, которым владеет единица работы.</summary>
        public DriverPointsLedger(IRepository<Driver> drivers)
        {
            this.drivers = drivers ?? throw new ArgumentNullException(nameof(drivers));
        }

        /// <inheritdoc />
        public bool Change(int driverId, int delta)
        {
            Driver driver = drivers.ReadById(driverId);
            if (driver == null) return false;
            if (delta == 0) return true;
            // Очки можно исправить вручную, поэтому сумма не должна уйти ниже нуля.
            driver.Points = Math.Max(0, driver.Points + delta);
            return drivers.Update(driver);
        }
    }
}
