using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Remove : Form
    {
        private int adminID;

        // Shared Connection string configuration pointing to your local database instance
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;TrustServerCertificate=True";

        // Main Constructor mapping administrative routing values
        public Remove(int adminID = 1001)
        {
            InitializeComponent();
            this.adminID = adminID;
        }

        /// <summary>
        /// Execution point for your Removal Action Trigger Button (button1)
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            string bookIdInput = textBox1.Text.Trim();

            // 1. Core Input Format Validation
            if (string.IsNullOrWhiteSpace(bookIdInput))
            {
                MessageBox.Show("Please enter a valid Book ID to proceed.", "Validation Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(bookIdInput, out int bookID))
            {
                MessageBox.Show("Book ID must be a valid numeric value.", "Validation Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 2. Data Integrity Verification: Ensure the targeted book asset exists
                    string checkExistQuery = "SELECT IsAvailable FROM Books WHERE BookID = @BookID;";
                    object availabilityResult;

                    using (SqlCommand checkCmd = new SqlCommand(checkExistQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@BookID", bookID);
                        availabilityResult = checkCmd.ExecuteScalar();
                    }

                    if (availabilityResult == null)
                    {
                        MessageBox.Show("The specified Book ID does not exist in the database catalog.", "Item Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3. Circulation Status Check: Prevent deletion if copy is currently issued
                    bool isAvailable = Convert.ToBoolean(availabilityResult);
                    if (!isAvailable)
                    {
                        MessageBox.Show("This copy cannot be deleted because it is currently issued to a student.\n" +
                                        "Please log a Return transaction before discarding this record.", "Asset Protection Alert",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    // 4. Double-Confirmation Security Challenge Prompt
                    DialogResult confirmation = MessageBox.Show(
                        $"Are you absolutely sure you want to permanently delete Book ID {bookID} from your inventory ledger?",
                        "Confirm Permanent Deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmation != DialogResult.Yes)
                    {
                        return; // Abort structural action gracefully
                    }

                    // 5. Execution Routine: Safely remove item from database matching constraints
                    string deleteQuery = "DELETE FROM Books WHERE BookID = @BookID;";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, con))
                    {
                        deleteCmd.Parameters.AddWithValue("@BookID", bookID);
                        deleteCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Book ID {bookID} has been successfully cleared from the records ledger.", "Asset Cleared",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset field layout space automatically on completion
                textBox1.Clear();
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key constraint error number catch
            {
                MessageBox.Show("This book record contains past historical borrowing metrics inside your transaction archives.\n" +
                                "To preserve system history logs, consider marking this book asset as unavailable instead of purging the entry.",
                    "Database Reference Restriction", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Structural removal modification anomaly noticed: {ex.Message}", "Database Exception Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Admin_Dashboard admin_Dashboard = new Admin_Dashboard(adminID);
            admin_Dashboard.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Unused design event layout hooks placeholders
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void Remove_Load(object sender, EventArgs e) { }
    }
}