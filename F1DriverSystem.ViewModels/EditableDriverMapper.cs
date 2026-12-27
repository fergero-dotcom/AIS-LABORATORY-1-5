using System.Globalization;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.ViewModels
{
    internal static class EditableDriverMapper
    {
        public static EditableDriverDto ToDto(Driver driver)
        {
            return new EditableDriverDto(driver.Id)
            {
                Name = driver.Name,
                Team = driver.Team,
                PointsText = driver.Points.ToString(CultureInfo.CurrentCulture)
            };
        }

        public static bool TryGetPoints(EditableDriverDto dto, out int points)
        {
            return int.TryParse(dto.PointsText, NumberStyles.Integer,
                CultureInfo.CurrentCulture, out points) && points >= 0;
        }
    }
}
