using System;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>Presenter таблиц чемпионата.</summary>
    public sealed class StandingsPresenter : PresenterBase<IStandingsView>
    {
        private readonly IStandingsLogic logic;

        public StandingsPresenter(IStandingsView view, IStandingsLogic logic) : base(view)
        {
            this.logic = logic ?? throw new ArgumentNullException(nameof(logic));
            View.RefreshRequested += OnRefresh;
            Load();
        }

        private void Load()
        {
            Run(() =>
            {
                View.ShowDriverStandings(logic.GetDriverStandings().Select(x => new DriverStandingDto
                {
                    Place = x.Place, Name = x.Name, Team = x.Team,
                    Points = x.Points, Wins = x.Wins, Podiums = x.Podiums
                }).ToList());
                View.ShowTeamStandings(logic.GetTeamStandings().Select(x => new TeamStandingDto
                {
                    Place = x.Place, Team = x.Team, Drivers = x.Drivers, Points = x.Points, Wins = x.Wins
                }).ToList());
            });
        }

        private void OnRefresh(object sender, EventArgs e) { Load(); }

        protected override void Unsubscribe() { View.RefreshRequested -= OnRefresh; }
    }
}
