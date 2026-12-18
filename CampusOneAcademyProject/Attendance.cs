using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CampusOneAcademyProject
{
    public partial class Attendance : Form
    {
        public Attendance()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "" || cmbBoxAttendance.Text == "")
                {
                    MessageBox.Show("Please select a Reg No and enter Attendance.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                string query = @"INSERT INTO Attendance
                     (AttendanceID, regNo, AttendanceDate, Status)
                     VALUES
                     ((SELECT ISNULL(MAX(AttendanceID), 0) + 1 FROM Attendance),
                      @regNo, @AttendanceDate, @Status)";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@AttendanceDate",
                            dtpDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Status",
                            cmbBoxAttendance.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Attendance saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving attendance: " + ex.Message);
            }
        }

        private void txtBoxStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbBoxRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "")
                    return;

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT firstName, lastName, course
                         FROM Registration
                         WHERE regNo = @regNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtBoxStudentName.Text =
                                    reader["firstName"].ToString() + " " +
                                    reader["lastName"].ToString();

                                txtBoxCourse.Text = reader["course"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student: " + ex.Message);
            }
        }

        private void Attendance_Load(object sender, EventArgs e)
        {
            cmbBoxAttendance.Items.Clear();
            cmbBoxAttendance.Items.Add("Present");
            cmbBoxAttendance.Items.Add("Absent");

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT regNo FROM Registration ORDER BY regNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbBoxRegNo.Items.Clear();

                        while (reader.Read())
                        {
                            cmbBoxRegNo.Items.Add(reader["regNo"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Reg Nos: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "")
                {
                    MessageBox.Show("Please select a Reg No.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                string query = @"SELECT AttendanceDate, Status
                     FROM Attendance
                     WHERE regNo = @regNo
                     ORDER BY AttendanceDate DESC";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                dtpDate.Value =
                                    Convert.ToDateTime(reader["AttendanceDate"]);

                                cmbBoxAttendance.Text =
                                    reader["Status"].ToString();

                                MessageBox.Show("Attendance record found!");
                            }
                            else
                            {
                                MessageBox.Show("No attendance record found for this Reg No.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching attendance: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "" || cmbBoxAttendance.Text == "")
                {
                    MessageBox.Show("Please select a Reg No and Attendance status.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                string query = @"UPDATE Attendance
                     SET AttendanceDate = @AttendanceDate,
                         Status = @Status
                     WHERE regNo = @regNo";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@AttendanceDate",
                            dtpDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Status",
                            cmbBoxAttendance.Text);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Attendance updated successfully!");
                        else
                            MessageBox.Show("No attendance record found to update.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating attendance: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "")
                {
                    MessageBox.Show("Please select a Reg No.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this attendance record?",
                    "Delete Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                    string query = "DELETE FROM Attendance WHERE regNo = @regNo";

                    using (SqlConnection con = DatabaseConnection.GetConnection())
                    {
                        con.Open();

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@regNo", regNo);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                                MessageBox.Show("Attendance deleted successfully!");
                            else
                                MessageBox.Show("No attendance record found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting attendance: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbBoxRegNo.Text = "";
            txtBoxStudentName.Clear();
            txtBoxCourse.Clear();
            dtpDate.Value = DateTime.Today;
            cmbBoxAttendance.Text = "Select Attendance";

            cmbBoxRegNo.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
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

        private void cmbBoxRegNo_TextChanged(object sender, EventArgs e)
        {
            if (cmbBoxRegNo.Text == "")
            {
                txtBoxStudentName.Clear();
                txtBoxCourse.Clear();
                cmbBoxAttendance.Text = "";
                dtpDate.Value = DateTime.Today;
            }
        }

        private void grpBoxStudentDetails_Enter(object sender, EventArgs e)
        {

        }
    }
}
