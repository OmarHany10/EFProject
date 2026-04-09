using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EFProject.Models;

namespace EFProject
{
    public partial class SessionForm : Form
    {
        public SessionForm(List<Course> courses, List<Instructor> instructors)
        {
            InitializeComponent();
            cboCourse.DisplayMember = "Name";
            cboCourse.ValueMember = "Id";
            cboCourse.DataSource = courses;
            cboInstructor.DisplayMember = "Fname";
            cboInstructor.ValueMember = "Id";
            cboInstructor.DataSource = instructors;
        }

        public string Title => txtTitle.Text.Trim();
        public DateTime Date => dtDate.Value;
        public int CourseId => (int)cboCourse.SelectedValue;
        public int InstructorId => (int)cboInstructor.SelectedValue;

        public void SetValues(string title, DateTime date, int courseId, int instructorId)
        {
            txtTitle.Text = title;
            dtDate.Value = date;
            cboCourse.SelectedValue = courseId;
            cboInstructor.SelectedValue = instructorId;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                MessageBox.Show("Title required", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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
