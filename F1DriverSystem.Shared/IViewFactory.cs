namespace F1DriverSystem.Shared
{
    /// <summary>
    /// Создаёт окна. Благодаря фабрике Presenter открывает формы, ничего не зная о WinForms.
    /// </summary>
    public interface IViewFactory
    {
        IRacesView CreateRacesView();
        IRaceEditView CreateRaceEditView();
        IResultsView CreateResultsView();
        IResultEditView CreateResultEditView();
        IStandingsView CreateStandingsView();
    }
}
