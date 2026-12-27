using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Создаёт окна WinForms для презентеров.</summary>
    internal sealed class WinFormsViewFactory : IViewFactory
    {
        public IEditDriverView CreateEditDriverView() { return new EditDriverForm(); }
        public IRacesView CreateRacesView() { return new RacesForm(); }
        public IRaceEditView CreateRaceEditView() { return new RaceEditForm(); }
        public IResultsView CreateResultsView() { return new ResultsForm(); }
        public IResultEditView CreateResultEditView() { return new ResultEditForm(); }
        public IStandingsView CreateStandingsView() { return new StandingsForm(); }
    }
}
