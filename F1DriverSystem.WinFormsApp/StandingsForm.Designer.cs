namespace F1DriverSystem.WinFormsApp
{
    partial class StandingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabDrivers = new System.Windows.Forms.TabPage();
            this.tabTeams = new System.Windows.Forms.TabPage();
            this.gridDrivers = new System.Windows.Forms.DataGridView();
            this.gridTeams = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridDrivers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTeams)).BeginInit();
            this.SuspendLayout();

            this.tabs.Name = "tabs";
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Size = new System.Drawing.Size(676, 428);
            this.tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabs.TabIndex = 0;

            this.tabDrivers.Name = "tabDrivers";
            this.tabDrivers.Text = "Личный зачёт";
            this.tabDrivers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDrivers.TabIndex = 1;

            this.tabTeams.Name = "tabTeams";
            this.tabTeams.Text = "Командный зачёт";
            this.tabTeams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabTeams.TabIndex = 2;

            this.gridDrivers.Name = "gridDrivers";
            this.gridDrivers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDrivers.AllowUserToAddRows = false;
            this.gridDrivers.AllowUserToDeleteRows = false;
            this.gridDrivers.ReadOnly = true;
            this.gridDrivers.MultiSelect = false;
            this.gridDrivers.RowHeadersVisible = false;
            this.gridDrivers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDrivers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDrivers.TabIndex = 3;

            this.gridTeams.Name = "gridTeams";
            this.gridTeams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTeams.AllowUserToAddRows = false;
            this.gridTeams.AllowUserToDeleteRows = false;
            this.gridTeams.ReadOnly = true;
            this.gridTeams.MultiSelect = false;
            this.gridTeams.RowHeadersVisible = false;
            this.gridTeams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTeams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTeams.TabIndex = 4;

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Location = new System.Drawing.Point(12, 454);
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnRefresh.TabIndex = 5;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "StandingsForm";
            this.Text = "Таблица чемпионата";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(700, 320);
            this.Controls.Add(this.tabs);
            this.tabs.Controls.Add(this.tabDrivers);
            this.tabs.Controls.Add(this.tabTeams);
            this.tabDrivers.Controls.Add(this.gridDrivers);
            this.tabTeams.Controls.Add(this.gridTeams);
            this.Controls.Add(this.btnRefresh);
            ((System.ComponentModel.ISupportInitialize)(this.gridDrivers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTeams)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDrivers;
        private System.Windows.Forms.TabPage tabTeams;
        private System.Windows.Forms.DataGridView gridDrivers;
        private System.Windows.Forms.DataGridView gridTeams;
        private System.Windows.Forms.Button btnRefresh;
    }
}
