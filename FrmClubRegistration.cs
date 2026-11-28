using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();

            cbProgram.Items.Clear();
            cbProgram.Items.AddRange(new string[] {
                "BS in Computer Science",
                "BS in Information Technology",
                "BS in Business Administration",
                "BS in Hospitality Management",
                "BS in Tourism Management",
                "BS in Accountancy"
            });
            cbProgram.DropDownStyle = ComboBoxStyle.DropDownList;

            cbGender.Items.Clear();
            cbGender.Items.AddRange(new string[] {
                "Male",
                "Female"
            });
            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;

            RefreshListOfClubMembers();
        }

        public void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        public int RegistrationID()
        {
            count = clubRegistrationQuery.GetNextID();
            return count;
        }

        private bool IsValidName(string name)
        {
            return Regex.IsMatch(name, @"^[a-zA-Z\s.-]+$");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtMiddleName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                cbGender.SelectedIndex == -1 ||
                cbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill out all fields and select from the dropdowns.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!long.TryParse(txtStudentId.Text.Trim(), out StudentId) || StudentId <= 0)
            {
                MessageBox.Show("Invalid Student ID. Numbers only.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentId.Focus();
                return;
            }

            if (!IsValidName(txtLastName.Text.Trim()))
            {
                MessageBox.Show("Invalid Last Name. Letters only (no numbers or special characters).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            if (!IsValidName(txtFirstName.Text.Trim()))
            {
                MessageBox.Show("Invalid First Name. Letters only (no numbers or special characters).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (!IsValidName(txtMiddleName.Text.Trim()))
            {
                MessageBox.Show("Invalid Middle Name. Letters only (no numbers or special characters).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiddleName.Focus();
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out Age) || Age < 15 || Age > 100)
            {
                MessageBox.Show("Invalid Age. Please enter a valid number (15 - 100).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            try
            {
                ID = RegistrationID();
                FirstName = txtFirstName.Text.Trim();
                MiddleName = txtMiddleName.Text.Trim();
                LastName = txtLastName.Text.Trim();
                Gender = cbGender.Text;
                Program = cbProgram.Text;

                clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
                RefreshListOfClubMembers();
                MessageBox.Show("Student registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                foreach (Control ctrl in panel1.Controls)
                {
                    if (ctrl is TextBox)
                    {
                        ctrl.Text = "";
                    }
                }
                cbProgram.SelectedIndex = -1;
                cbGender.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            long selectedStudentId = 0;

            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells["StudentId"].Value != null)
            {
                selectedStudentId = Convert.ToInt64(dataGridView.CurrentRow.Cells["StudentId"].Value);
            }

            FrmUpdateMember updateForm = new FrmUpdateMember(selectedStudentId);
            updateForm.ShowDialog();
            RefreshListOfClubMembers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }
    }
}