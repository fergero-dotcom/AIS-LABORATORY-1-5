using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Открывает экраны приложения вместе с их презентерами.</summary>
    public interface INavigator
    {
        /// <summary>Открывает карточку гонщика; null означает нового гонщика.</summary>
        void OpenDriverEditor(DriverDto driver);
        void OpenRaces();
        /// <summary>Открывает карточку этапа; null означает новый этап.</summary>
        void OpenRaceEditor(RaceDto race);
        void OpenResults(RaceDto race);
        /// <summary>Открывает карточку результата; null означает новый результат.</summary>
        void OpenResultEditor(int raceId, RaceResultDto result);
        void OpenStandings();
    }
}
