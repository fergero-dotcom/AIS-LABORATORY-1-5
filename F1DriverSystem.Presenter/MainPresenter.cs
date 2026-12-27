using System;
using System.Collections.Generic;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>
    /// Презентер главного экрана: связывает IMainView и ILogic через события и DTO.
    /// </summary>
    public sealed class MainPresenter : IDisposable
    {
        private static readonly IReadOnlyList<string> DefaultTeams = new[]
        {
            "Mercedes", "Ferrari", "McLaren", "Red Bull Racing", "Racing Bulls",
            "Alpine", "Haas F1 Team", "Audi", "Williams", "Aston Martin", "Cadillac"
        };

        private readonly IMainView view;
        private readonly ILogic logic;
        private readonly IRaceLogic raceLogic;
        private readonly IRaceResultLogic resultLogic;
        private readonly INavigator navigator;
        private bool disposed;

        public MainPresenter(IMainView view, ILogic logic, IRaceLogic raceLogic,
            IRaceResultLogic resultLogic, INavigator navigator)
        {
            this.raceLogic = raceLogic ?? throw new ArgumentNullException(nameof(raceLogic));
            this.resultLogic = resultLogic ?? throw new ArgumentNullException(nameof(resultLogic));
            this.navigator = navigator ?? throw new ArgumentNullException(nameof(navigator));
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));

            this.view.LoadDriversRequested += OnLoadDriversRequested;
            this.view.AddDriverRequested += OnAddDriverRequested;
            this.view.EditDriverRequested += OnEditDriverRequested;
            this.view.DeleteDriverRequested += OnDeleteDriverRequested;
            this.view.FilterByTeamRequested += OnFilterByTeamRequested;
            this.view.ResetFilterRequested += OnResetFilterRequested;
            this.view.CalculateAverageRequested += OnCalculateAverageRequested;
            this.view.RacesRequested += OnRacesRequested;
            this.view.StandingsRequested += OnStandingsRequested;

            this.logic.DriversChanged += OnModelDriversChanged;
            // Результаты и удаление этапа меняют очки гонщиков.
            this.raceLogic.RacesChanged += OnModelDriversChanged;
            this.resultLogic.ResultsChanged += OnModelDriversChanged;

            this.view.SetTeams(DefaultTeams);
            LoadAllDrivers();
        }

        private void LoadAllDrivers()
        {
            view.ShowDrivers(DriverMapper.ToDtoList(logic.GetAllDrivers()));
        }

        private void OnLoadDriversRequested(object sender, EventArgs e)
        {
            LoadAllDrivers();
        }

        private void OnModelDriversChanged(object sender, EventArgs e)
        {
            LoadAllDrivers();
        }

        private void OnAddDriverRequested(object sender, EventArgs e)
        {
            DriverDto input;
            if (!view.RequestDriverInput(null, out input) || input == null) return;

            if (!logic.AddDriver(input.Name, input.Team, input.Points))
                view.ShowError("Не удалось добавить гонщика. Проверьте корректность данных.");
        }

        private void OnEditDriverRequested(object sender, EventArgs e)
        {
            DriverDto selected = view.SelectedDriver;
            if (selected == null)
            {
                view.ShowMessage("Выберите гонщика.");
                return;
            }

            DriverDto input;
            if (!view.RequestDriverInput(selected, out input) || input == null) return;

            if (!logic.UpdateDriver(selected.Id, input.Name, input.Team, input.Points))
                view.ShowError("Не удалось обновить данные гонщика.");
        }

        private void OnDeleteDriverRequested(object sender, EventArgs e)
        {
            DriverDto selected = view.SelectedDriver;
            if (selected == null)
            {
                view.ShowMessage("Выберите гонщика.");
                return;
            }

            if (!logic.DeleteDriver(selected.Id))
                view.ShowError("Гонщик не найден.");
        }

        private void OnFilterByTeamRequested(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(view.FilterTeam))
            {
                view.ShowMessage("Введите название команды.");
                return;
            }

            view.ShowDrivers(DriverMapper.ToDtoList(logic.GetDriversByTeam(view.FilterTeam)));
        }

        private void OnResetFilterRequested(object sender, EventArgs e)
        {
            LoadAllDrivers();
        }

        private void OnCalculateAverageRequested(object sender, EventArgs e)
        {
            view.ShowAveragePoints(logic.CalculateAveragePoints());
        }

        private void OnRacesRequested(object sender, EventArgs e)
        {
            navigator.OpenRaces();
        }

        private void OnStandingsRequested(object sender, EventArgs e)
        {
            navigator.OpenStandings();
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            view.LoadDriversRequested -= OnLoadDriversRequested;
            view.AddDriverRequested -= OnAddDriverRequested;
            view.EditDriverRequested -= OnEditDriverRequested;
            view.DeleteDriverRequested -= OnDeleteDriverRequested;
            view.FilterByTeamRequested -= OnFilterByTeamRequested;
            view.ResetFilterRequested -= OnResetFilterRequested;
            view.CalculateAverageRequested -= OnCalculateAverageRequested;
            view.RacesRequested -= OnRacesRequested;
            view.StandingsRequested -= OnStandingsRequested;

            logic.DriversChanged -= OnModelDriversChanged;
            raceLogic.RacesChanged -= OnModelDriversChanged;
            resultLogic.ResultsChanged -= OnModelDriversChanged;
        }
    }
}
