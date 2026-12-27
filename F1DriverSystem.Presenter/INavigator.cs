using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    public interface INavigator
    {
        void OpenDriverEditor(DriverDto driver);
        void OpenRaces();
        void OpenRaceEditor(RaceDto race);
        void OpenResults(RaceDto race);
        void OpenResultEditor(int raceId, RaceResultDto result);
        void OpenStandings();
    }
}
