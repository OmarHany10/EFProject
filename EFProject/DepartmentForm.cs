using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EFProject.Models;

namespace EFProject
{
    public partial class DepartmentForm : Form
    {
        public DepartmentForm()
        {
            InitializeComponent();
        }

        public DepartmentForm(string name, string location, int? managerId, List<Instructor> instructors) : this()
        {
            txtName.Text = name;
            txtLocation.Text = location;
            cboManager.DisplayMember = "Fname";
            cboManager.ValueMember = "Id";
            cboManager.DataSource = instructors;
            cboManager.SelectedValue = managerId;
        }

        public DepartmentForm(List<Instructor> instructors) : this()
        {
            cboManager.DisplayMember = "Fname";
            cboManager.ValueMember = "Id";
            cboManager.DataSource = instructors;
        }

        public string DeptName => txtName.Text.Trim();
        public string Location => txtLocation.Text.Trim();
        public int? ManagerId => cboManager.SelectedItem is Instructor i ? i.Id : (int)cboManager.SelectedValue;

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DeptName))
            {
                MessageBox.Show("Department name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
