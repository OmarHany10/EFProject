namespace EFProject
{
    partial class AttendanceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cboSession;
        private System.Windows.Forms.ComboBox cboStudent;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboSession = new System.Windows.Forms.ComboBox();
            this.cboStudent = new System.Windows.Forms.ComboBox();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // cboSession
            this.cboSession.Location = new System.Drawing.Point(12, 12);
            this.cboSession.Name = "cboSession";
            this.cboSession.Size = new System.Drawing.Size(360, 23);
            this.cboSession.TabIndex = 0;
            // cboStudent
            this.cboStudent.Location = new System.Drawing.Point(12, 50);
            this.cboStudent.Name = "cboStudent";
            this.cboStudent.Size = new System.Drawing.Size(360, 23);
            this.cboStudent.TabIndex = 1;
            // txtGrade
            this.txtGrade.Location = new System.Drawing.Point(12, 88);
            this.txtGrade.Name = "txtGrade";
            this.txtGrade.PlaceholderText = "Grade";
            this.txtGrade.Size = new System.Drawing.Size(360, 23);
            this.txtGrade.TabIndex = 2;
            // txtNotes
            this.txtNotes.Location = new System.Drawing.Point(12, 126);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.PlaceholderText = "Notes";
            this.txtNotes.Size = new System.Drawing.Size(360, 23);
            this.txtNotes.TabIndex = 3;
            // btnOk
            this.btnOk.Location = new System.Drawing.Point(216, 170);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 30);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(297, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // AttendanceForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 212);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.txtGrade);
            this.Controls.Add(this.cboStudent);
            this.Controls.Add(this.cboSession);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AttendanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Attendance";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
