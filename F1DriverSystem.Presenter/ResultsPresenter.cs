using System;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Presenter результатов выбранного этапа.</summary>
    public sealed class ResultsPresenter : PresenterBase<IResultsView>
    {
        private readonly IRaceResultLogic logic;
        private readonly ILogic driverLogic;
        private readonly INavigator navigator;
        private readonly RaceDto race;

        public ResultsPresenter(IResultsView view, IRaceResultLogic logic, ILogic driverLogic,
            INavigator navigator, RaceDto race) : base(view)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            this.driverLogic = driverLogic ?? throw new ArgumentNullException(nameof(driverLogic));
            this.navigator = navigator ?? throw new ArgumentNullException(nameof(navigator));
            this.race = race ?? throw new ArgumentNullException(nameof(race));
            View.AddRequested += OnAdd;
            View.EditRequested += OnEdit;
            View.DeleteRequested += OnDelete;
            logic.ResultsChanged += OnResultsChanged;
            View.SetRaceTitle(race.Name + ", " + race.Country);
            Load();
        }

        private void Load()
        {
            Run(() =>
            {
                var drivers = driverLogic.GetAllDrivers().ToDictionary(x => x.Id);
                View.ShowResults(logic.GetResults(race.Id).Select(x => new RaceResultDto
                {
                    Id = x.Id,
                    Position = x.Position,
                    DriverId = x.DriverId,
                    Driver = drivers[x.DriverId].Name,
                    Team = drivers[x.DriverId].Team,
                    Points = x.Points
                }).ToList());
            });
        }

        private void OnResultsChanged(object sender, EventArgs e) { Load(); }

        private void OnAdd(object sender, EventArgs e)
        {
            Run(() => navigator.OpenResultEditor(race.Id, null));
        }

        private void OnEdit(object sender, EventArgs e)
        {
            WithSelected(result => navigator.OpenResultEditor(race.Id, result));
        }

        private void OnDelete(object sender, EventArgs e)
        {
            WithSelected(result =>
            {
                if (!View.Confirm("Удалить результат гонщика " + result.Driver + "? Очки за него будут сняты.")) return;
                ResultStatus status = logic.DeleteResult(result.Id);
                if (status != ResultStatus.Success) View.ShowError(ResultMessages.For(status));
            });
        }

        private void WithSelected(Action<RaceResultDto> action)
        {
            RaceResultDto result = View.SelectedResult;
            if (result == null) View.ShowMessage("Выберите результат.");
            else Run(() => action(result));
        }

        protected override void Unsubscribe()
        {
            View.AddRequested -= OnAdd;
            View.EditRequested -= OnEdit;
            View.DeleteRequested -= OnDelete;
            logic.ResultsChanged -= OnResultsChanged;
        }
    }
}
