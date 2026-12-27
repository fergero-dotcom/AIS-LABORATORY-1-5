namespace F1DriverSystem.Shared
{
    /// <summary>
    /// Создаёт окна. Благодаря фабрике Presenter открывает формы, ничего не зная о WinForms.
    /// </summary>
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
