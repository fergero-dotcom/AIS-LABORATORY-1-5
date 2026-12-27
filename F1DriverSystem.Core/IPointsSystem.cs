namespace F1DriverSystem.Core
{
    /// <summary>
    /// Правило начисления очков. Новую систему можно подключить, не меняя остальную логику.
    /// </summary>
    public interface IPointsSystem
    {
        /// <summary>Возвращает очки за место на финише.</summary>
        /// <param name="position">Место, начиная с 1.</param>
        int GetPoints(int position);
    }
}
