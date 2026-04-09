using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EFProject.Models;

namespace EFProject
{
    public partial class CourseForm : Form
    {
        public CourseForm(List<Department> departments, List<Instructor> instructors)
        {
            InitializeComponent();
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "Id";
            cboDepartment.DataSource = departments;
            cboInstructor.DisplayMember = "Fname";
            cboInstructor.ValueMember = "Id";
            cboInstructor.DataSource = instructors;
        }

        public string CourseName => txtName.Text.Trim();
        public int Duration => int.TryParse(txtDuration.Text.Trim(), out var d) ? d : 0;
        public int DepartmentId => cboDepartment.SelectedValue is int v ? v : Convert.ToInt32(cboDepartment.SelectedValue);
        public int InstructorId => cboInstructor.SelectedValue is int vi ? vi : Convert.ToInt32(cboInstructor.SelectedValue);

        public void SetValues(string name, int duration, int deptId, int instructorId)
        {
            txtName.Text = name;
            txtDuration.Text = duration.ToString();
            cboDepartment.SelectedValue = deptId;
            cboInstructor.SelectedValue = instructorId;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CourseName))
            {
                MessageBox.Show("Name required", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
