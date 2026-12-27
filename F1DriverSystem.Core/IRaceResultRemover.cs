namespace F1DriverSystem.Core
{
    /// <summary>
    /// Удаляет результаты, связанные с этапом или гонщиком. Не сохраняет изменения:
    /// это делает единица работы вызывающего кода, чтобы удаление было одной операцией.
    /// </summary>
    public interface IRaceResultRemover
    {
        /// <summary>Удаляет результаты этапа и снимает начисленные за них очки.</summary>
        void RemoveByRace(int raceId);

        /// <summary>Удаляет результаты гонщика перед удалением самого гонщика.</summary>
        void RemoveByDriver(int driverId);
    }
}
