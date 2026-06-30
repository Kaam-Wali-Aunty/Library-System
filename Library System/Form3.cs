using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Form3 : Form
    {
        private int _studentID;
        private decimal _totalFineAmount = 0m;

        // References your centralized connection string
        private readonly string connectionString = DbConfig.ConnectionString;

        // Modified constructor to pass the active logged-in Student ID
        public Form3(int studentID = 1)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadStudentFine();
        }

        /// <summary>
        /// Retrieves the student's outstanding TotalFine directly from the Students table
        /// and displays it inside label3.
        /// </summary>
        private void LoadStudentFine()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ISNULL(TotalFine, 0) FROM Students WHERE StudentID = @StudentID;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", _studentID);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            _totalFineAmount = Convert.ToDecimal(result);
                        }
                        else
                        {
                            _totalFineAmount = 0m;
                        }

                        // Display formatted fine on label3
                        label3.Text = "Outstanding Fine: Rs. " + _totalFineAmount.ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading fine details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the Fine Payment logic when button1 (Pay Button) is clicked.
        /// Performs thorough validation checks to ensure no excess amount is paid.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            string paymentInput = textBox1.Text.Trim();

            // 1. Core input validations
            if (string.IsNullOrEmpty(paymentInput))
            {
                MessageBox.Show("Please enter a payment amount.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(paymentInput, out decimal paidAmount))
            {
                MessageBox.Show("Please enter a valid numeric payment amount.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paidAmount <= 0)
            {
                MessageBox.Show("Payment amount must be greater than zero.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Enforce constraint: Payment cannot exceed outstanding total fine
            if (paidAmount > _totalFineAmount)
            {
                MessageBox.Show($"Payment rejected! You cannot pay more than your outstanding fine.\n" +
                                $"Current Fine: Rs. {_totalFineAmount:0.00}\n" +
                                $"Attempted Payment: Rs. {paidAmount:0.00}",
                                "Invalid Transaction", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 3. Execution loop: Process deduction in the database
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Subtract the paid amount from the student's total fine balance
                    string updateQuery = @"
                        UPDATE Students 
                        SET TotalFine = TotalFine - @PaidAmount 
                        WHERE StudentID = @StudentID;";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@PaidAmount", paidAmount);
                        cmd.Parameters.AddWithValue("@StudentID", _studentID);
                        cmd.ExecuteNonQuery();
                    }

                    // Optional: Mark corresponding transaction fines as paid if any match
                    string updateTxQuery = @"
                        UPDATE Transactions 
                        SET FinePaid = 1, Status = 'Returned' 
                        WHERE StudentID = @StudentID AND FineAmount > 0 AND FinePaid = 0;";

                    using (SqlCommand cmdTx = new SqlCommand(updateTxQuery, con))
                    {
                        cmdTx.Parameters.AddWithValue("@StudentID", _studentID);
                        cmdTx.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Transaction successful! Rs. {paidAmount:0.00} has been paid and deducted.",
                                "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear();
                LoadStudentFine(); // Reload fine display and refresh total amount cached
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing payment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(_studentID, "", "");
            dashboard.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Safe design placeholder stub
        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}