using System.Globalization;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.ViewModels
{
    /// <summary>Переводит данные между моделью гонщика и DTO экрана.</summary>
    internal static class EditableDriverMapper
    {
        /// <summary>Создаёт DTO с копией данных гонщика.</summary>
        public static EditableDriverDto ToDto(Driver driver)
        {
            return new EditableDriverDto(driver.Id)
            {
                Name = driver.Name,
                Team = driver.Team,
                PointsText = driver.Points.ToString(CultureInfo.CurrentCulture)
            };
        }

        /// <summary>Читает очки из текста DTO.</summary>
        /// <returns>true, если введено целое неотрицательное число.</returns>
        public static bool TryGetPoints(EditableDriverDto dto, out int points)
        {
            return int.TryParse(dto.PointsText, NumberStyles.Integer,
                CultureInfo.CurrentCulture, out points) && points >= 0;
        }
    }
}
