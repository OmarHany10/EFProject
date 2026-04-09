using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EFProject.Models;

namespace EFProject
{
    public partial class InstructorForm : Form
    {
        public InstructorForm()
        {
            InitializeComponent();
        }

        public InstructorForm(string fname, string lname, string phone, int departmentId, List<Department> departments) : this()
        {
            txtFName.Text = fname;
            txtLName.Text = lname;
            txtPhone.Text = phone;
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "Id";
            cboDepartment.DataSource = departments;
            cboDepartment.SelectedValue = departmentId;
        }

        public InstructorForm(List<Department> departments) : this()
        {
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "Id";
            cboDepartment.DataSource = departments;
        }

        public string FirstName => txtFName.Text.Trim();
        public string LastName => txtLName.Text.Trim();
        public string Phone => txtPhone.Text.Trim();
        public int DepartmentId => cboDepartment.SelectedItem is Department d ? d.Id : (int)cboDepartment.SelectedValue;

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                MessageBox.Show("First and last name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
