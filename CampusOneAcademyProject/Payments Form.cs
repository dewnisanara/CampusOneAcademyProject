using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CampusOneAcademyProject
{
    public partial class Payments_Form : Form
    {
        public Payments_Form()
        {
            InitializeComponent();
        }

        private void grpBoxPaymentManagement_Enter(object sender, EventArgs e)
        {

        }

        private void grpBoxPaymentDetails_Enter(object sender, EventArgs e)
        {

        }

        private void grpBoxStudentDetails_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Payments_Form_Load(object sender, EventArgs e)
        {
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

        private void cmbBoxRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "")
                    return;

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                string query = @"SELECT firstName, lastName, course
                     FROM Registration
                     WHERE regNo = @regNo";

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
                                txtBoxStudentName.Text =
                                    reader["firstName"].ToString() + " " +
                                    reader["lastName"].ToString();

                                txtBoxCourse.Text =
                                    reader["course"].ToString();
                            }
                        }
                    }
                }
                txtBoxCourseFee.Clear();
                txtBoxAmountPaid.Clear();
                txtBoxBalance.Clear();
                txtBoxPaymentStatus.Clear();
                dtpPaymentDate.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student details: " + ex.Message);
            }
        }

        private void txtBoxAmountPaid_TextChanged(object sender, EventArgs e)
        {
            decimal courseFee;
            decimal amountPaid;

            if (decimal.TryParse(txtBoxCourseFee.Text, out courseFee) &&
                decimal.TryParse(txtBoxAmountPaid.Text, out amountPaid))
            {
                txtBoxBalance.Text = (courseFee - amountPaid).ToString("0.00");

                if (amountPaid <= 0)
                    txtBoxPaymentStatus.Text = "Pending";
                else if (amountPaid < courseFee)
                    txtBoxPaymentStatus.Text = "Partially Paid";
                else
                    txtBoxPaymentStatus.Text = "Paid";
            }
            else
            {
                txtBoxBalance.Text = "";
                txtBoxPaymentStatus.Text = "";
            }
        }

        private void txtBoxCourseFee_TextChanged(object sender, EventArgs e)
        {
            decimal courseFee;
            decimal amountPaid;

            if (decimal.TryParse(txtBoxCourseFee.Text, out courseFee) &&
                decimal.TryParse(txtBoxAmountPaid.Text, out amountPaid))
            {
                txtBoxBalance.Text = (courseFee - amountPaid).ToString("0.00");

                if (amountPaid <= 0)
                    txtBoxPaymentStatus.Text = "Pending";
                else if (amountPaid < courseFee)
                    txtBoxPaymentStatus.Text = "Partially Paid";
                else
                    txtBoxPaymentStatus.Text = "Paid";
            }
            else
            {
                txtBoxBalance.Text = "";
                txtBoxPaymentStatus.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "" ||
                    txtBoxAmountPaid.Text == "")
                {
                    MessageBox.Show("Please select a Reg No and enter Amount Paid.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);
                decimal amountPaid = Convert.ToDecimal(txtBoxAmountPaid.Text);

                string query = @"INSERT INTO Payments
                     (PaymentID, regNo, Amount, PaymentDate, PaymentStatus, CourseFee)
                     VALUES
                     ((SELECT ISNULL(MAX(PaymentID), 0) + 1 FROM Payments),
                      @regNo, @Amount, @PaymentDate, @PaymentStatus, @CourseFee)";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@Amount", amountPaid);
                        cmd.Parameters.AddWithValue("@PaymentDate",
                            dtpPaymentDate.Value.Date);
                        cmd.Parameters.AddWithValue("@PaymentStatus",
                            txtBoxPaymentStatus.Text);
                        cmd.Parameters.AddWithValue("@CourseFee",
                            Convert.ToDecimal(txtBoxCourseFee.Text));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Payment saved successfully!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Amount Paid must be a number.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving payment: " + ex.Message);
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

                string query = @"SELECT CourseFee, Amount, PaymentDate, PaymentStatus
                     FROM Payments
                     WHERE regNo = @regNo
                     ORDER BY PaymentDate DESC";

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
                                txtBoxCourseFee.Text =
                                    reader["CourseFee"].ToString();

                                txtBoxAmountPaid.Text =
                                    reader["Amount"].ToString();

                                dtpPaymentDate.Value =
                                    Convert.ToDateTime(reader["PaymentDate"]);

                                txtBoxPaymentStatus.Text =
                                    reader["PaymentStatus"].ToString();

                                MessageBox.Show("Payment record found!");
                            }
                            else
                            {
                                MessageBox.Show("No payment record found for this Reg No.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching payment: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBoxRegNo.Text == "" ||
                    txtBoxAmountPaid.Text == "")
                {
                    MessageBox.Show("Please select a Reg No and enter Amount Paid.");
                    return;
                }

                int regNo = Convert.ToInt32(cmbBoxRegNo.Text);
                decimal courseFee = Convert.ToDecimal(txtBoxCourseFee.Text);
                decimal amountPaid = Convert.ToDecimal(txtBoxAmountPaid.Text);

                string query = @"UPDATE Payments SET
                     CourseFee = @CourseFee,
                     Amount = @Amount,
                     PaymentDate = @PaymentDate,
                     PaymentStatus = @PaymentStatus
                     WHERE regNo = @regNo";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        cmd.Parameters.AddWithValue("@CourseFee", courseFee);
                        cmd.Parameters.AddWithValue("@Amount", amountPaid);
                        cmd.Parameters.AddWithValue("@PaymentDate",
                            dtpPaymentDate.Value.Date);
                        cmd.Parameters.AddWithValue("@PaymentStatus",
                            txtBoxPaymentStatus.Text);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Payment updated successfully!");
                        else
                            MessageBox.Show("No payment record found to update.");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Course Fee and Amount Paid must be numbers.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating payment: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbBoxRegNo.Text == "")
            {
                MessageBox.Show("Please select a Reg No.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this payment?",
                "Delete Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int regNo = Convert.ToInt32(cmbBoxRegNo.Text);

                    using (SqlConnection con = DatabaseConnection.GetConnection())
                    {
                        con.Open();

                        string query = "DELETE FROM Payments WHERE regNo = @regNo";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@regNo", regNo);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                                MessageBox.Show("Payment deleted successfully!");
                            else
                                MessageBox.Show("No payment record found.");
                        }
                    }

                    txtBoxCourseFee.Clear();
                    txtBoxAmountPaid.Clear();
                    txtBoxBalance.Clear();
                    txtBoxPaymentStatus.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting payment: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbBoxRegNo.Text = "";
            txtBoxStudentName.Clear();
            txtBoxCourse.Text = "";
            txtBoxCourseFee.Clear();
            txtBoxAmountPaid.Clear();
            txtBoxBalance.Clear();
            txtBoxPaymentStatus.Clear();

            dtpPaymentDate.Value = DateTime.Today;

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

        private void dtpPaymentDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBoxStudentName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
