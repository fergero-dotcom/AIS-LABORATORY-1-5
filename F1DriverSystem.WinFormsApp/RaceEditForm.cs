using System;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Окно добавления и изменения этапа.</summary>
    public partial class RaceEditForm : DialogFormBase, IRaceEditView
    {
        public event EventHandler SaveRequested;

        public RaceEditForm() { InitializeComponent(); }

        public string RaceName { get { return txtName.Text; } set { txtName.Text = value; } }
        public string Country { get { return txtCountry.Text; } set { txtCountry.Text = value; } }
        public string LapsText { get { return txtLaps.Text; } set { txtLaps.Text = value; } }

        private void btnSave_Click(object sender, EventArgs e) { SaveRequested?.Invoke(this, EventArgs.Empty); }
    }
}
