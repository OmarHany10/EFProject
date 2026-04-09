using System;
using System.Windows.Forms;

namespace EFProject
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        public StudentForm(string fname, string lname, string phone) : this()
        {
            txtFName.Text = fname;
            txtLName.Text = lname;
            txtPhone.Text = phone;
        }

        public string FirstName => txtFName.Text.Trim();
        public string LastName => txtLName.Text.Trim();
        public string Phone => txtPhone.Text.Trim();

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