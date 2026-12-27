using System;
using System.Collections.Generic;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Tests
{
    /// <summary>Окно для тестов: вместо показа выполняет заданный сценарий пользователя.</summary>
    internal abstract class FakeDialog : IDialogView
    {
        public Action Script { get; set; }
        public bool Closed { get; private set; }
        public bool Disposed { get; private set; }
        public bool Agree { get; set; } = true;
        public string LastMessage { get; private set; }
        public string LastError { get; set; }

        public void ShowDialogView() { Script?.Invoke(); }
        public void CloseView() { Closed = true; }
        public void ShowMessage(string message) { LastMessage = message; }
        public void ShowError(string message) { LastError = message; }
        public bool Confirm(string question) { return Agree; }
        public void Dispose() { Disposed = true; }
    }

    internal sealed class FakeEditDriverView : FakeDialog, IEditDriverView
    {
        public event EventHandler SaveRequested;
        public string DriverName { get; set; }
        public string TeamName { get; set; }
        public string PointsText { get; set; }
        public void RaiseSave() { SaveRequested?.Invoke(this, EventArgs.Empty); }
    }

    internal sealed class FakeRacesView : FakeDialog, IRacesView
    {
        public event EventHandler AddRequested;
        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler ResultsRequested;
        public RaceDto SelectedRace { get; set; }
        public IReadOnlyList<RaceDto> Races { get; private set; }
        public void ShowRaces(IReadOnlyList<RaceDto> races) { Races = races; }
        public void RaiseAdd() { AddRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseEdit() { EditRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseDelete() { DeleteRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseResults() { ResultsRequested?.Invoke(this, EventArgs.Empty); }
    }

    internal sealed class FakeRaceEditView : FakeDialog, IRaceEditView
    {
        public event EventHandler SaveRequested;
        public string RaceName { get; set; }
        public string Country { get; set; }
        public string LapsText { get; set; }
        public void RaiseSave() { SaveRequested?.Invoke(this, EventArgs.Empty); }
    }

    internal sealed class FakeResultsView : FakeDialog, IResultsView
    {
        public event EventHandler AddRequested;
        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public RaceResultDto SelectedResult { get; set; }
        public string Title { get; private set; }
        public IReadOnlyList<RaceResultDto> Results { get; private set; }
        public void SetRaceTitle(string title) { Title = title; }
        public void ShowResults(IReadOnlyList<RaceResultDto> results) { Results = results; }
        public void RaiseAdd() { AddRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseEdit() { EditRequested?.Invoke(this, EventArgs.Empty); }
        public void RaiseDelete() { DeleteRequested?.Invoke(this, EventArgs.Empty); }
    }

    internal sealed class FakeResultEditView : FakeDialog, IResultEditView
    {
        public event EventHandler SaveRequested;
        public string PositionText { get; set; }
        public DriverDto SelectedDriver { get; set; }
        public IReadOnlyList<DriverDto> Drivers { get; private set; }
        public bool CanChoose { get; private set; }
        public void SetDrivers(IReadOnlyList<DriverDto> drivers, bool canChoose)
        {
            Drivers = drivers;
            CanChoose = canChoose;
            SelectedDriver = drivers.Count > 0 ? drivers[0] : null;
        }
        public void RaiseSave() { SaveRequested?.Invoke(this, EventArgs.Empty); }
    }

    internal sealed class FakeStandingsView : FakeDialog, IStandingsView
    {
        public event EventHandler RefreshRequested;
        public IReadOnlyList<DriverStandingDto> Drivers { get; private set; }
        public IReadOnlyList<TeamStandingDto> Teams { get; private set; }
        public void ShowDriverStandings(IReadOnlyList<DriverStandingDto> rows) { Drivers = rows; }
        public void ShowTeamStandings(IReadOnlyList<TeamStandingDto> rows) { Teams = rows; }
        public void RaiseRefresh() { RefreshRequested?.Invoke(this, EventArgs.Empty); }
    }

    /// <summary>Выдаёт презентерам тестовые окна и подключает к ним сценарии.</summary>
    internal sealed class FakeViewFactory : IViewFactory
    {
        public Action<FakeEditDriverView> OnDriverEdit { get; set; }
        public Action<FakeRacesView> OnRaces { get; set; }
        public Action<FakeRaceEditView> OnRaceEdit { get; set; }
        public Action<FakeResultsView> OnResults { get; set; }
        public Action<FakeResultEditView> OnResultEdit { get; set; }
        public Action<FakeStandingsView> OnStandings { get; set; }

        public IEditDriverView CreateEditDriverView() { return With(new FakeEditDriverView(), OnDriverEdit); }
        public IRacesView CreateRacesView() { return With(new FakeRacesView(), OnRaces); }
        public IRaceEditView CreateRaceEditView() { return With(new FakeRaceEditView(), OnRaceEdit); }
        public IResultsView CreateResultsView() { return With(new FakeResultsView(), OnResults); }
        public IResultEditView CreateResultEditView() { return With(new FakeResultEditView(), OnResultEdit); }
        public IStandingsView CreateStandingsView() { return With(new FakeStandingsView(), OnStandings); }

        private static T With<T>(T view, Action<T> script) where T : FakeDialog
        {
            view.Script = () => script?.Invoke(view);
            return view;
        }
    }
}
