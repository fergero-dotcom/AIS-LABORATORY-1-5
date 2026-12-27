namespace F1DriverSystem.WinFormsApp
{
    partial class RacesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gridRaces = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnResults = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridRaces)).BeginInit();
            this.SuspendLayout();

            this.gridRaces.Name = "gridRaces";
            this.gridRaces.Location = new System.Drawing.Point(12, 12);
            this.gridRaces.Size = new System.Drawing.Size(616, 328);
            this.gridRaces.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.gridRaces.AllowUserToAddRows = false;
            this.gridRaces.AllowUserToDeleteRows = false;
            this.gridRaces.ReadOnly = true;
            this.gridRaces.MultiSelect = false;
            this.gridRaces.RowHeadersVisible = false;
            this.gridRaces.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRaces.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRaces.TabIndex = 0;

            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Location = new System.Drawing.Point(12, 354);
            this.btnAdd.Size = new System.Drawing.Size(110, 32);
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.TabIndex = 1;

            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Text = "Изменить";
            this.btnEdit.Location = new System.Drawing.Point(134, 354);
            this.btnEdit.Size = new System.Drawing.Size(110, 32);
            this.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnEdit.TabIndex = 2;

            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Location = new System.Drawing.Point(256, 354);
            this.btnDelete.Size = new System.Drawing.Size(110, 32);
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.TabIndex = 3;

            this.btnResults.Name = "btnResults";
            this.btnResults.Text = "Результаты этапа";
            this.btnResults.Location = new System.Drawing.Point(378, 354);
            this.btnResults.Size = new System.Drawing.Size(150, 32);
            this.btnResults.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnResults.UseVisualStyleBackColor = true;
            this.btnResults.Click += new System.EventHandler(this.btnResults_Click);
            this.btnResults.TabIndex = 4;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 400);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "RacesForm";
            this.Text = "Этапы Гран-при";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(640, 320);
            this.Controls.Add(this.gridRaces);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnResults);
            ((System.ComponentModel.ISupportInitialize)(this.gridRaces)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView gridRaces;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnResults;
    }
}
