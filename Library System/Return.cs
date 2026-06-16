using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Return : Form
    {
        private int _studentID;

        // Note: Keep your preferred operational connection string variable here
        string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";

        public Return(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void Return_Load(object sender, EventArgs e)
        {
            LoadUnreturnedBooks();
        }

        // Load only books not yet returned by this student
        private void LoadUnreturnedBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT
                            t.TransactionID,
                            b.BookID,
                            b.Title AS BookName,
                            t.IssueDate,
                            t.DueDate,
                            t.ReturnDate
                        FROM Transactions t
                        INNER JOIN Books b ON t.BookID = b.BookID
                        WHERE t.StudentID = @StudentID
                          AND t.ReturnDate IS NULL
                        ORDER BY t.IssueDate DESC";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@StudentID", _studentID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
        }

        // Return button click
        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a Book ID or Book Name.", "Input Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Find the active transaction by BookID or Book Title
                    string findQuery = @"
                        SELECT t.TransactionID, b.BookID, b.Title, b.Return_QRCode
                        FROM Transactions t
                        INNER JOIN Books b ON t.BookID = b.BookID
                        WHERE t.StudentID = @StudentID
                          AND t.ReturnDate IS NULL
                          AND (
                              CAST(b.BookID AS VARCHAR) = @Input
                              OR b.Title LIKE '%' + @Input + '%'
                          )";

                    SqlCommand findCmd = new SqlCommand(findQuery, con);
                    findCmd.Parameters.AddWithValue("@StudentID", _studentID);
                    findCmd.Parameters.AddWithValue("@Input", input);

                    SqlDataReader reader = findCmd.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        reader.Close();
                        MessageBox.Show("No active borrowed record found for the given Book ID or Name.",
                            "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    reader.Read();
                    int transactionID = Convert.ToInt32(reader["TransactionID"]);
                    int bookID = Convert.ToInt32(reader["BookID"]);
                    string bookTitle = reader["Title"].ToString();

                    // Display Return QR code image to screen safely
                    DisplayQrCodeFromDb(reader["Return_QRCode"]);

                    reader.Close();

                    // Confirm return
                    DialogResult confirm = MessageBox.Show(
                        $"Return \"{bookTitle}\"?",
                        "Confirm Return",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes) return;

                    // Update Transactions: set ReturnDate
                    string updateTransaction = @"
                        UPDATE Transactions
                        SET ReturnDate = GETDATE()
                        WHERE TransactionID = @TransactionID";

                    SqlCommand updateCmd = new SqlCommand(updateTransaction, con);
                    updateCmd.Parameters.AddWithValue("@TransactionID", transactionID);
                    updateCmd.ExecuteNonQuery();

                    // Update Books: mark as available
                    string updateBook = @"
                        UPDATE Books
                        SET IsAvailable = 1
                        WHERE BookID = @BookID";

                    SqlCommand bookCmd = new SqlCommand(updateBook, con);
                    bookCmd.Parameters.AddWithValue("@BookID", bookID);
                    bookCmd.ExecuteNonQuery();

                    MessageBox.Show($"\"{bookTitle}\" has been returned successfully!",
                        "Return Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox1.Clear();
                    pictureBox2.Image = null; // Clear image panel context
                    LoadUnreturnedBooks(); // Refresh grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing return: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Code logic to Extend the Due Date by an extra 7 days context layer
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            // Ensure a cell item record row is selected from the active Grid Layout
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a book entry row from the list above to extend its due date.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int transactionID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["TransactionID"].Value);
            string bookName = dataGridView1.CurrentRow.Cells["BookName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Would you like to extend the due date for \"{bookName}\" by an extra 7 days?",
                "Confirm Extension", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string extendQuery = @"
                        UPDATE Transactions 
                        SET DueDate = DATEADD(day, 7, DueDate) 
                        WHERE TransactionID = @TransactionID";

                    using (SqlCommand cmd = new SqlCommand(extendQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Due date extended successfully by 7 days!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUnreturnedBooks(); // Refresh DataGridView display data bounds
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating due timeline: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Automatically renders the QR code whenever a user selects a row in the grid
        /// </summary>
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int bookID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["BookID"].Value);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string qrQuery = "SELECT Return_QRCode FROM Books WHERE BookID = @BookID";

                    using (SqlCommand cmd = new SqlCommand(qrQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BookID", bookID);
                        object qrData = cmd.ExecuteScalar();
                        DisplayQrCodeFromDb(qrData);
                    }
                }
            }
            catch
            { // Catch exceptions silently during passive grid UI row switches
                pictureBox2.Image = null;
            }
        }

        /// <summary>
        /// Convert image data from SQL Server DB into a viewable control object
        /// </summary>
        private void DisplayQrCodeFromDb(object databaseValue)
        {
            if (databaseValue == null || databaseValue == DBNull.Value)
            {
                pictureBox2.Image = null;
                return;
            }

            byte[] qrBytes = (byte[])databaseValue;
            using (MemoryStream ms = new MemoryStream(qrBytes))
            {
                pictureBox2.Image = Image.FromStream(ms);
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom; // Scale properly to fit container bounds
            }
        }

        // Back button
        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dashboardcs = new Dashboard(_studentID, "", "");
            dashboardcs.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Structural Event Stubs
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}