namespace F1DriverSystem.Core
{
    /// <summary>
    /// Изменяет сумму очков гонщика. Не сохраняет изменения: это делает единица работы вызывающего кода.
    /// </summary>
    public interface IDriverPointsLedger
    {
        /// <summary>Прибавляет очки гонщику; отрицательное значение снимает очки.</summary>
        /// <returns>false, если гонщик не найден.</returns>
        bool Change(int driverId, int delta);
    }
}
