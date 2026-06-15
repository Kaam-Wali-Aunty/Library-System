using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Return : Form
    {
        private int _studentID;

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

                    // Find the active transaction by BookID (numeric) or Book Title
                    string findQuery = @"
                        SELECT t.TransactionID, b.BookID, b.Title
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
                    LoadUnreturnedBooks(); // Refresh grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing return: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}