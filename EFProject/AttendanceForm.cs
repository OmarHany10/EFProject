using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EFProject.Models;

namespace EFProject
{
    public partial class AttendanceForm : Form
    {
        public AttendanceForm(List<CourseSession> sessions, List<Student> students)
        {
            InitializeComponent();
            cboSession.DisplayMember = "Title";
            cboSession.ValueMember = "Id";
            cboSession.DataSource = sessions;
            cboStudent.DisplayMember = "FName";
            cboStudent.ValueMember = "Id";
            cboStudent.DataSource = students;
        }

        public int SessionId => (int)cboSession.SelectedValue;
        public int StudentId => (int)cboStudent.SelectedValue;
        public int Grade => int.TryParse(txtGrade.Text.Trim(), out var g) ? g : 0;
        public string Notes => txtNotes.Text.Trim();

        public void SetValues(int sessionId, int studentId, int grade, string notes)
        {
            cboSession.SelectedValue = sessionId;
            cboStudent.SelectedValue = studentId;
            txtGrade.Text = grade.ToString();
            txtNotes.Text = notes;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
