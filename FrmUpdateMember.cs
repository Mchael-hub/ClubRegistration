using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private long preselectedStudentId = 0;

        public FrmUpdateMember()
        {
            InitializeComponent();
            this.cbStudentId.SelectedIndexChanged += new EventHandler(this.cbStudentId_SelectedIndexChanged);
        }

        public FrmUpdateMember(long studentId) : this()
        {
            this.preselectedStudentId = studentId;
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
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

            cbStudentId.Items.Clear();
            foreach (long id in clubRegistrationQuery.GetStudentIds())
            {
                cbStudentId.Items.Add(id);
            }
            cbStudentId.DropDownStyle = ComboBoxStyle.DropDownList;

            if (preselectedStudentId != 0 && cbStudentId.Items.Contains(preselectedStudentId))
            {
                cbStudentId.SelectedItem = preselectedStudentId;
            }
            else if (cbStudentId.Items.Count > 0)
            {
                cbStudentId.SelectedIndex = 0;
            }
        }

        private void LoadMemberDetails(long selectedId)
        {
            clubRegistrationQuery.GetMemberByStudentId(selectedId);

            txtFirstName.Text = clubRegistrationQuery._FirstName;
            txtMiddleName.Text = clubRegistrationQuery._MiddleName;
            txtLastName.Text = clubRegistrationQuery._LastName;
            txtAge.Text = clubRegistrationQuery._Age.ToString();
            cbGender.Text = clubRegistrationQuery._Gender;
            cbProgram.Text = clubRegistrationQuery._Program;
        }

        private bool IsValidName(string name)
        {
            return Regex.IsMatch(name, @"^[a-zA-Z\s.-]+$");
        }

        private void cbStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentId.SelectedItem != null)
            {
                long selectedId = Convert.ToInt64(cbStudentId.SelectedItem);
                LoadMemberDetails(selectedId);
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cbStudentId.SelectedItem == null)
            {
                MessageBox.Show("Please select a Student ID to update.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtMiddleName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                cbGender.SelectedIndex == -1 ||
                cbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill out all fields before updating.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            int age;
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age < 15 || age > 100)
            {
                MessageBox.Show("Invalid Age. Please enter a valid number (15 - 100).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            try
            {
                long studentId = Convert.ToInt64(cbStudentId.SelectedItem);
                string firstName = txtFirstName.Text.Trim();
                string middleName = txtMiddleName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string gender = cbGender.Text;
                string program = cbProgram.Text;

                clubRegistrationQuery.UpdateStudent(studentId, firstName, middleName, lastName, age, gender, program);
                MessageBox.Show("Member record updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}