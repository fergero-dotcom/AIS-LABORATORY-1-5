namespace F1DriverSystem.Core
{
    /// <summary>Итог операции с результатом гонки.</summary>
    public enum ResultStatus
    {
        /// <summary>Операция выполнена и сохранена.</summary>
        Success,
        /// <summary>Этап не найден.</summary>
        RaceNotFound,
        /// <summary>Гонщик не найден.</summary>
        DriverNotFound,
        /// <summary>Результат не найден.</summary>
        ResultNotFound,
        /// <summary>Место меньше 1.</summary>
        InvalidPosition,
        /// <summary>Место уже занято другим гонщиком.</summary>
        PositionTaken,
        /// <summary>У гонщика уже есть результат на этом этапе.</summary>
        DriverAlreadyInRace
    }
}
