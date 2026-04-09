using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EFProject.Models;

namespace EFProject
{
    public partial class EnrollmentForm : Form
    {
        public EnrollmentForm(List<Course> courses, List<Student> students)
        {
            InitializeComponent();
            cboCourse.DisplayMember = "Name";
            cboCourse.ValueMember = "Id";
            cboCourse.DataSource = courses;
            cboStudent.DisplayMember = "FName";
            cboStudent.ValueMember = "Id";
            cboStudent.DataSource = students;
        }

        public int CourseId => (int)cboCourse.SelectedValue;
        public int StudentId => (int)cboStudent.SelectedValue;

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
