using System;
using System.Collections.Generic;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Окно с личным и командным зачётом.</summary>
    public partial class StandingsForm : DialogFormBase, IStandingsView
    {
        public event EventHandler RefreshRequested;

        private IReadOnlyList<DriverStandingDto> driverRows = new List<DriverStandingDto>();
        private IReadOnlyList<TeamStandingDto> teamRows = new List<TeamStandingDto>();

        public StandingsForm()
        {
            InitializeComponent();
            // Таблица на скрытой вкладке создаёт столбцы только после показа, поэтому заполняем её повторно.
            tabs.SelectedIndexChanged += (sender, e) => FillTables();
        }

        public void ShowDriverStandings(IReadOnlyList<DriverStandingDto> rows)
        {
            driverRows = rows;
            FillTables();
        }

        public void ShowTeamStandings(IReadOnlyList<TeamStandingDto> rows)
        {
            teamRows = rows;
            FillTables();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FillTables();
        }

        private void FillTables()
        {
            Fill(gridDrivers, driverRows, new Dictionary<string, string>
            {
                { "Place", "Место" }, { "Name", "Гонщик" }, { "Team", "Команда" },
                { "Points", "Очки" }, { "Wins", "Победы" }, { "Podiums", "Подиумы" }
            });
            Fill(gridTeams, teamRows, new Dictionary<string, string>
            {
                { "Place", "Место" }, { "Team", "Команда" }, { "Drivers", "Гонщиков" },
                { "Points", "Очки" }, { "Wins", "Победы" }
            });
        }

        private void btnRefresh_Click(object sender, EventArgs e) { RefreshRequested?.Invoke(this, EventArgs.Empty); }
    }
}
