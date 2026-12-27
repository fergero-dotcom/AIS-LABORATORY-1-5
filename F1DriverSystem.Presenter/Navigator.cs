using System;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>
    /// Для каждого экрана создаёт View и его Presenter, а после закрытия окна освобождает их.
    /// </summary>
    public sealed class Navigator : INavigator
    {
        private readonly IViewFactory views;
        private readonly ILogic driverLogic;
        private readonly IRaceLogic raceLogic;
        private readonly IRaceResultLogic resultLogic;
        private readonly IStandingsLogic standingsLogic;

        public Navigator(IViewFactory views, ILogic driverLogic, IRaceLogic raceLogic,
            IRaceResultLogic resultLogic, IStandingsLogic standingsLogic)
        {
            this.views = views ?? throw new ArgumentNullException(nameof(views));
            this.driverLogic = driverLogic ?? throw new ArgumentNullException(nameof(driverLogic));
            this.raceLogic = raceLogic ?? throw new ArgumentNullException(nameof(raceLogic));
            this.resultLogic = resultLogic ?? throw new ArgumentNullException(nameof(resultLogic));
            this.standingsLogic = standingsLogic ?? throw new ArgumentNullException(nameof(standingsLogic));
        }

        public void OpenDriverEditor(DriverDto driver)
        {
            Show(views.CreateEditDriverView(), view => new EditDriverPresenter(view, driverLogic, driver));
        }

        public void OpenRaces()
        {
            Show(views.CreateRacesView(), view => new RacesPresenter(view, raceLogic, this));
        }

        public void OpenRaceEditor(RaceDto race)
        {
            Show(views.CreateRaceEditView(), view => new RaceEditPresenter(view, raceLogic, race));
        }

        public void OpenResults(RaceDto race)
        {
            Show(views.CreateResultsView(), view => new ResultsPresenter(view, resultLogic, driverLogic, this, race));
        }

        public void OpenResultEditor(int raceId, RaceResultDto result)
        {
            Show(views.CreateResultEditView(),
                view => new ResultEditPresenter(view, resultLogic, driverLogic, raceId, result));
        }

        public void OpenStandings()
        {
            Show(views.CreateStandingsView(), view => new StandingsPresenter(view, standingsLogic));
        }

        private static void Show<TView>(TView view, Func<TView, IDisposable> createPresenter)
            where TView : IDialogView
        {
            using (view)
            using (createPresenter(view))
                view.ShowDialogView();
        }
    }
}
