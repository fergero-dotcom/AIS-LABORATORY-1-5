using System;
using System.Collections.Generic;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Окно со списком этапов.</summary>
    public partial class RacesForm : DialogFormBase, IRacesView
    {
        public event EventHandler AddRequested;
        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler ResultsRequested;

        public RacesForm() { InitializeComponent(); }

        public RaceDto SelectedRace
        {
            get { return gridRaces.CurrentRow == null ? null : gridRaces.CurrentRow.DataBoundItem as RaceDto; }
        }

        public void ShowRaces(IReadOnlyList<RaceDto> races)
        {
            Fill(gridRaces, races, new Dictionary<string, string>
            {
                { "Id", "ID" }, { "Name", "Этап" }, { "Country", "Страна" }, { "Laps", "Круги" }
            });
        }

        private void btnAdd_Click(object sender, EventArgs e) { AddRequested?.Invoke(this, EventArgs.Empty); }
        private void btnEdit_Click(object sender, EventArgs e) { EditRequested?.Invoke(this, EventArgs.Empty); }
        private void btnDelete_Click(object sender, EventArgs e) { DeleteRequested?.Invoke(this, EventArgs.Empty); }
        private void btnResults_Click(object sender, EventArgs e) { ResultsRequested?.Invoke(this, EventArgs.Empty); }
    }
}
