namespace F1DriverSystem.WinFormsApp
{
    partial class ResultEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDriver = new System.Windows.Forms.Label();
            this.cmbDriver = new System.Windows.Forms.ComboBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Text = "Гонщик:";
            this.lblDriver.Location = new System.Drawing.Point(12, 17);
            this.lblDriver.AutoSize = true;
            this.lblDriver.TabIndex = 0;

            this.cmbDriver.Name = "cmbDriver";
            this.cmbDriver.Location = new System.Drawing.Point(120, 14);
            this.cmbDriver.Size = new System.Drawing.Size(248, 21);
            this.cmbDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDriver.TabIndex = 1;

            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Text = "Место:";
            this.lblPosition.Location = new System.Drawing.Point(12, 47);
            this.lblPosition.AutoSize = true;
            this.lblPosition.TabIndex = 2;

            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Location = new System.Drawing.Point(120, 44);
            this.txtPosition.Size = new System.Drawing.Size(248, 20);
            this.txtPosition.TabIndex = 3;

            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(120, 80);
            this.btnSave.Size = new System.Drawing.Size(118, 32);
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.TabIndex = 4;

            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(250, 80);
            this.btnCancel.Size = new System.Drawing.Size(118, 32);
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.TabIndex = 5;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 126);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "ResultEditForm";
            this.Text = "Результат";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.cmbDriver);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.ComboBox cmbDriver;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
