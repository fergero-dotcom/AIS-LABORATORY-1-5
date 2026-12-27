namespace F1DriverSystem.WinFormsApp
{
    partial class RaceEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.lblLaps = new System.Windows.Forms.Label();
            this.txtLaps = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblName.Name = "lblName";
            this.lblName.Text = "Название:";
            this.lblName.Location = new System.Drawing.Point(12, 17);
            this.lblName.AutoSize = true;
            this.lblName.TabIndex = 0;

            this.txtName.Name = "txtName";
            this.txtName.Location = new System.Drawing.Point(120, 14);
            this.txtName.Size = new System.Drawing.Size(248, 20);
            this.txtName.TabIndex = 1;

            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Text = "Страна:";
            this.lblCountry.Location = new System.Drawing.Point(12, 47);
            this.lblCountry.AutoSize = true;
            this.lblCountry.TabIndex = 2;

            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Location = new System.Drawing.Point(120, 44);
            this.txtCountry.Size = new System.Drawing.Size(248, 20);
            this.txtCountry.TabIndex = 3;

            this.lblLaps.Name = "lblLaps";
            this.lblLaps.Text = "Круги:";
            this.lblLaps.Location = new System.Drawing.Point(12, 77);
            this.lblLaps.AutoSize = true;
            this.lblLaps.TabIndex = 4;

            this.txtLaps.Name = "txtLaps";
            this.txtLaps.Location = new System.Drawing.Point(120, 74);
            this.txtLaps.Size = new System.Drawing.Size(248, 20);
            this.txtLaps.TabIndex = 5;

            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(120, 110);
            this.btnSave.Size = new System.Drawing.Size(118, 32);
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.TabIndex = 6;

            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(250, 110);
            this.btnCancel.Size = new System.Drawing.Size(118, 32);
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.TabIndex = 7;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 156);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "RaceEditForm";
            this.Text = "Этап";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblCountry);
            this.Controls.Add(this.txtCountry);
            this.Controls.Add(this.lblLaps);
            this.Controls.Add(this.txtLaps);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.TextBox txtCountry;
        private System.Windows.Forms.Label lblLaps;
        private System.Windows.Forms.TextBox txtLaps;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
