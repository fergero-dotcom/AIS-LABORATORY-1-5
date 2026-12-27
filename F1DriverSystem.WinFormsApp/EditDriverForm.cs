using System;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Окно добавления и изменения гонщика.</summary>
    public partial class EditDriverForm : DialogFormBase, IEditDriverView
    {
        public event EventHandler SaveRequested;

        public EditDriverForm()
        {
            InitializeComponent();
            cmbTeamUnused.Visible = false;
            label3.Visible = false;
        }

        public string DriverName { get { return txtName.Text; } set { txtName.Text = value; } }
        public string TeamName { get { return txtTeam.Text; } set { txtTeam.Text = value; } }
        public string PointsText { get { return txtPoints.Text; } set { txtPoints.Text = value; } }

        private void btnSave_Click(object sender, EventArgs e) { SaveRequested?.Invoke(this, EventArgs.Empty); }
    }
}
