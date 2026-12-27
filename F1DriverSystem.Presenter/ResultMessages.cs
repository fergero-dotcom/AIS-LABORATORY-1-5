using F1DriverSystem.Core;

namespace F1DriverSystem.Presenter
{
    /// <summary>Переводит итог операции с результатом в текст для пользователя.</summary>
    internal static class ResultMessages
    {
        public static string For(ResultStatus status)
        {
            switch (status)
            {
                case ResultStatus.RaceNotFound: return "Этап не найден.";
                case ResultStatus.DriverNotFound: return "Гонщик не найден.";
                case ResultStatus.ResultNotFound: return "Результат не найден.";
                case ResultStatus.InvalidPosition: return "Место должно быть целым числом больше нуля.";
                case ResultStatus.PositionTaken: return "Это место уже занято другим гонщиком.";
                case ResultStatus.DriverAlreadyInRace: return "У гонщика уже есть результат на этом этапе.";
                default: return "Операция не выполнена.";
            }
        }
    }
}
