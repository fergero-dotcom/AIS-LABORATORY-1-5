namespace F1DriverSystem.Shared
{
    public interface IViewFactory
    {
        IEditDriverView CreateEditDriverView();
        IRacesView CreateRacesView();
        IRaceEditView CreateRaceEditView();
        IResultsView CreateResultsView();
        IResultEditView CreateResultEditView();
        IStandingsView CreateStandingsView();
    }
}
