using System;
using System.Collections.Generic;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Окно с результатами одного этапа.</summary>
    public partial class ResultsForm : DialogFormBase, IResultsView
    {
        public event EventHandler AddRequested;
        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;

        public ResultsForm() { InitializeComponent(); }

        public RaceResultDto SelectedResult
        {
            get { return gridResults.CurrentRow == null ? null : gridResults.CurrentRow.DataBoundItem as RaceResultDto; }
        }

        public void SetRaceTitle(string title) { lblRace.Text = title; }

        public void ShowResults(IReadOnlyList<RaceResultDto> results)
        {
            Fill(gridResults, results, new Dictionary<string, string>
            {
                { "Position", "Место" }, { "Driver", "Гонщик" }, { "Team", "Команда" }, { "Points", "Очки" }
            });
        }

        private void btnAdd_Click(object sender, EventArgs e) { AddRequested?.Invoke(this, EventArgs.Empty); }
        private void btnEdit_Click(object sender, EventArgs e) { EditRequested?.Invoke(this, EventArgs.Empty); }
        private void btnDelete_Click(object sender, EventArgs e) { DeleteRequested?.Invoke(this, EventArgs.Empty); }
    }
}
