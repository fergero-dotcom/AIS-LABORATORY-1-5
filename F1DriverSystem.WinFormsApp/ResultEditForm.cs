using System;
using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>Окно добавления результата и изменения места.</summary>
    public partial class ResultEditForm : DialogFormBase, IResultEditView
    {
        public event EventHandler SaveRequested;

        public ResultEditForm() { InitializeComponent(); }

        public string PositionText { get { return txtPosition.Text; } set { txtPosition.Text = value; } }

        public DriverDto SelectedDriver { get { return cmbDriver.SelectedItem as DriverDto; } }

        public void SetDrivers(IReadOnlyList<DriverDto> drivers, bool canChoose)
        {
            cmbDriver.DisplayMember = "Name";
            cmbDriver.DataSource = drivers.ToList();
            cmbDriver.Enabled = canChoose;
        }

        private void btnSave_Click(object sender, EventArgs e) { SaveRequested?.Invoke(this, EventArgs.Empty); }
    }
}
