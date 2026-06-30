using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Remove : Form
    {
        private int adminID;

        //  FIXED: Point to the centralized connection string used by the rest of your application
        private readonly string connectionString = DbConfig.ConnectionString;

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
            string searchInput = textBox1.Text.Trim();

            // 1. Core Input Format Validation
            if (string.IsNullOrWhiteSpace(searchInput))
            {
                MessageBox.Show("Please enter a valid Book ID, ISBN, or Book Title to search and remove.", "Validation Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 2. Flexible Search Query: Find the book by ID, precise ISBN, or partial Title match
                    string searchBookQuery = @"
                        SELECT BookID, Title, IsAvailable 
                        FROM Books 
                        WHERE CAST(BookID AS VARCHAR) = @SearchInput 
                           OR ISBN = @SearchInput 
                           OR Title LIKE '%' + @SearchInput + '%';";

                    int foundBookID = 0;
                    string foundBookTitle = "";
                    bool isAvailable = false;
                    bool bookFound = false;

                    using (SqlCommand searchCmd = new SqlCommand(searchBookQuery, con))
                    {
                        searchCmd.Parameters.AddWithValue("@SearchInput", searchInput);

                        using (SqlDataReader reader = searchCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                foundBookID = Convert.ToInt32(reader["BookID"]);
                                foundBookTitle = reader["Title"].ToString();
                                isAvailable = Convert.ToBoolean(reader["IsAvailable"]);
                                bookFound = true;
                            }
                        }
                    }

                    // 3. Data Integrity Verification: Handle case if book is not found
                    if (!bookFound)
                    {
                        MessageBox.Show("No matching book record was found in the database catalog for your search input.", "Item Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 4. Circulation Status Check: Prevent deletion if copy is currently issued
                    if (!isAvailable)
                    {
                        MessageBox.Show($"The book \"{foundBookTitle}\" (ID: {foundBookID}) cannot be deleted because it is currently issued to a student.\n" +
                                        "Please log a Return transaction before discarding this record.", "Asset Protection Alert",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    // 5. Double-Confirmation Security Challenge Prompt displaying precise Book details
                    DialogResult confirmation = MessageBox.Show(
                        $"Are you absolutely sure you want to permanently delete the following book from your inventory ledger?\n\n" +
                        $"• Book ID: {foundBookID}\n" +
                        $"• Title: {foundBookTitle}",
                        "Confirm Permanent Deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmation != DialogResult.Yes)
                    {
                        return; // Abort structural action gracefully
                    }

                    // 6. Execution Routine: Safely remove item from database matching the precise target BookID
                    string deleteQuery = "DELETE FROM Books WHERE BookID = @BookID;";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, con))
                    {
                        deleteCmd.Parameters.AddWithValue("@BookID", foundBookID);
                        deleteCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"\"{foundBookTitle}\" (ID: {foundBookID}) has been successfully cleared from the records ledger.", "Asset Cleared",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reset field layout space automatically on completion
                    textBox1.Clear();
                }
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
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}