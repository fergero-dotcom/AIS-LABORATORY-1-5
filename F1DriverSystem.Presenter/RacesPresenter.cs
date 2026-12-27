using System;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Presenter списка этапов.</summary>
    public sealed class RacesPresenter : PresenterBase<IRacesView>
    {
        private readonly IRaceLogic logic;
        private readonly INavigator navigator;

        public RacesPresenter(IRacesView view, IRaceLogic logic, INavigator navigator) : base(view)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            this.navigator = navigator ?? throw new ArgumentNullException(nameof(navigator));
            View.AddRequested += OnAdd;
            View.EditRequested += OnEdit;
            View.DeleteRequested += OnDelete;
            View.ResultsRequested += OnResults;
            logic.RacesChanged += OnRacesChanged;
            Load();
        }

        private void Load()
        {
            Run(() => View.ShowRaces(logic.GetAllRaces().Select(x => new RaceDto
            {
                Id = x.Id, Name = x.Name, Country = x.Country, Laps = x.Laps
            }).ToList()));
        }

        private void OnRacesChanged(object sender, EventArgs e) { Load(); }

        private void OnAdd(object sender, EventArgs e)
        {
            Run(() => navigator.OpenRaceEditor(null));
        }

        private void OnEdit(object sender, EventArgs e)
        {
            WithSelected(navigator.OpenRaceEditor);
        }

        private void OnResults(object sender, EventArgs e)
        {
            WithSelected(navigator.OpenResults);
        }

        private void OnDelete(object sender, EventArgs e)
        {
            WithSelected(race =>
            {
                if (!View.Confirm("Удалить этап «" + race.Name +
                    "»? Его результаты тоже удалятся, а начисленные очки будут сняты.")) return;
                if (!logic.DeleteRace(race.Id)) View.ShowError("Этап не найден.");
            });
        }

        private void WithSelected(Action<RaceDto> action)
        {
            RaceDto race = View.SelectedRace;
            if (race == null) View.ShowMessage("Выберите этап.");
            else Run(() => action(race));
        }

        protected override void Unsubscribe()
        {
            View.AddRequested -= OnAdd;
            View.EditRequested -= OnEdit;
            View.DeleteRequested -= OnDelete;
            View.ResultsRequested -= OnResults;
            logic.RacesChanged -= OnRacesChanged;
        }
    }
}
