using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CampusOneAcademyProject
{
    public partial class RegistrationForm : Form
    {
        SqlConnection con = DatabaseConnection.GetConnection();
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtAddress_Click(object sender, EventArgs e)
        {

        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT regNo FROM Registration ORDER BY regNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cmbRegNo.Items.Clear();

                            while (reader.Read())
                            {
                                cmbRegNo.Items.Add(reader["regNo"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading registration numbers: " + ex.Message);
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Are you sure you want to exit?",
               "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtParentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string gender = "";

                if (rdoMale.Checked)
                {
                    gender = "Male";
                }
                else if (rdoFemale.Checked)
                {
                    gender = "Female";
                }

                if (cmbRegNo.Text == "" ||
                    txtFirstName.Text == "" ||
                    txtLastName.Text == "")
                {
                    MessageBox.Show("Please enter Reg No, First Name and Last Name.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbRegNo.Text);

                string query = @"INSERT INTO Registration
                    (regNo, firstName, lastName, dateOfBirth, gender, address,
                     email, mobilePhone, homePhone, parentName, nic, contactNo, course)
                    VALUES
                    (@regNo, @firstName, @lastName, @dateOfBirth, @gender, @address,
                     @email, @mobilePhone, @homePhone, @parentName, @nic, @contactNo, @course)";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@lastName", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@dateOfBirth", dtpDOB.Value);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@mobilePhone", txtMobilePhone.Text);
                        cmd.Parameters.AddWithValue("@homePhone", txtHomePhone.Text);
                        cmd.Parameters.AddWithValue("@parentName", txtParentName.Text);
                        cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
                        cmd.Parameters.AddWithValue("@contactNo", txtContactNo.Text);
                        cmd.Parameters.AddWithValue("@course", txtCourse.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student registered successfully!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Reg No must be a number.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegNo.Text == "")
            {
                txtFirstName.Clear();
                txtLastName.Clear();
                txtCourse.Clear();
                txtAddress.Clear();
                txtEmail.Clear();
                txtMobilePhone.Clear();
                txtHomePhone.Clear();
                txtParentName.Clear();
                txtNIC.Clear();
                txtContactNo.Clear();

                rdoMale.Checked = false;
                rdoFemale.Checked = false;
                dtpDOB.Value = DateTime.Today;

                return;
            }

            try
            {
                int regNo = Convert.ToInt32(cmbRegNo.Text);

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT * FROM Registration 
                         WHERE regNo = @regNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstName.Text = reader["firstName"].ToString();
                                txtLastName.Text = reader["lastName"].ToString();
                                dtpDOB.Value = Convert.ToDateTime(reader["dateOfBirth"]);

                                string gender = reader["gender"].ToString();

                                rdoMale.Checked = gender == "Male";
                                rdoFemale.Checked = gender == "Female";

                                txtAddress.Text = reader["address"].ToString();
                                txtEmail.Text = reader["email"].ToString();
                                txtMobilePhone.Text = reader["mobilePhone"].ToString();
                                txtHomePhone.Text = reader["homePhone"].ToString();
                                txtParentName.Text = reader["parentName"].ToString();
                                txtNIC.Text = reader["nic"].ToString();
                                txtContactNo.Text = reader["contactNo"].ToString();
                                txtCourse.Text = reader["course"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student details: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRegNo.Text == "")
                {
                    MessageBox.Show("Please select a Reg No.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbRegNo.Text);

                string gender = "";

                if (rdoMale.Checked)
                {
                    gender = "Male";
                }
                else if (rdoFemale.Checked)
                {
                    gender = "Female";
                }

                string query = @"UPDATE Registration SET
                    firstName = @firstName,
                    lastName = @lastName,
                    dateOfBirth = @dateOfBirth,
                    gender = @gender,
                    address = @address,
                    email = @email,
                    mobilePhone = @mobilePhone,
                    homePhone = @homePhone,
                    parentName = @parentName,
                    nic = @nic,
                    contactNo = @contactNo,
                    course = @course
                    WHERE regNo = @regNo";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@lastName", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@dateOfBirth", dtpDOB.Value);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@mobilePhone", txtMobilePhone.Text);
                        cmd.Parameters.AddWithValue("@homePhone", txtHomePhone.Text);
                        cmd.Parameters.AddWithValue("@parentName", txtParentName.Text);
                        cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
                        cmd.Parameters.AddWithValue("@contactNo", txtContactNo.Text);
                        cmd.Parameters.AddWithValue("@course", txtCourse.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbRegNo.Text == "")
            {
                MessageBox.Show("Please select a Reg No.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Delete Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int regNo = Convert.ToInt32(cmbRegNo.Text);

                    using (SqlConnection con = DatabaseConnection.GetConnection())
                    {
                        con.Open();

                        string query = "DELETE FROM Registration WHERE regNo = @regNo";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@regNo", regNo);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Student deleted successfully!");

                    cmbRegNo.Items.Remove(cmbRegNo.Text);
                    cmbRegNo.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting student: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbRegNo.Text = "";

            txtFirstName.Clear();
            txtLastName.Clear();
            txtCourse.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobilePhone.Clear();
            txtHomePhone.Clear();
            txtParentName.Clear();
            txtNIC.Clear();
            txtContactNo.Clear();


            rdoMale.Checked = false;
            rdoFemale.Checked = false;

            dtpDOB.Value = DateTime.Today;

            txtFirstName.Focus();
        }

        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void txtContactNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbRegNo_TextChanged(object sender, EventArgs e)
        {
            if (cmbRegNo.Text == "")
            {
                txtFirstName.Clear();
                txtLastName.Clear();
                txtCourse.Clear();
                txtAddress.Clear();
                txtEmail.Clear();
                txtMobilePhone.Clear();
                txtHomePhone.Clear();
                txtParentName.Clear();
                txtNIC.Clear();
                txtContactNo.Clear();

                rdoMale.Checked = false;
                rdoFemale.Checked = false;
                dtpDOB.Value = DateTime.Today;
            }
        }
    }
}
