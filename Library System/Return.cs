using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Return : Form
    {
        private int _studentID;

        string connectionString = DbConfig.ConnectionString;

        public Return(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void Return_Load(object sender, EventArgs e)
        {
            LoadUnreturnedBooks();
        }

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

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", _studentID);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dataGridView1.DataSource = dt;
                            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                    string findQuery = @"
                        SELECT t.TransactionID, b.BookID, b.Title, b.Return_QRCode, t.DueDate
                        FROM Transactions t
                        INNER JOIN Books b ON t.BookID = b.BookID
                        WHERE t.StudentID = @StudentID
                          AND t.ReturnDate IS NULL
                          AND (
                              CAST(b.BookID AS VARCHAR) = @Input
                              OR b.Title LIKE '%' + @Input + '%'
                          )";

                    using (SqlCommand findCmd = new SqlCommand(findQuery, con))
                    {
                        findCmd.Parameters.AddWithValue("@StudentID", _studentID);
                        findCmd.Parameters.AddWithValue("@Input", input);

                        using (SqlDataReader reader = findCmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("No active borrowed record found for the given Book ID or Name.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            reader.Read();
                            int transactionID = Convert.ToInt32(reader["TransactionID"]);
                            int bookID = Convert.ToInt32(reader["BookID"]);
                            string bookTitle = reader["Title"].ToString();
                            DateTime dueDate = Convert.ToDateTime(reader["DueDate"]);

                            // FIXED: Matches the exact DB column string to remove the IndexOutOfRangeException
                            DisplayQrCodeFromDb(reader["Return_QRCode"]);

                            // Check fine rule (Rs. 10/day)
                            decimal fineAmount = CalculateFine(dueDate);
                            if (fineAmount > 0)
                            {
                                MessageBox.Show(
                                    $"This book is overdue.\nFine: Rs. {fineAmount}",
                                    "Overdue Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                            DialogResult confirm = MessageBox.Show(
                                $"Return \"{bookTitle}\"?",
                                "Confirm Return",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (confirm != DialogResult.Yes) return;

                            reader.Close();

                            // Finalize database update
                            using (SqlTransaction sqlTx = con.BeginTransaction())
                            {
                                try
                                {
                                    string updateTransaction = @"
                                        UPDATE Transactions
                                        SET ReturnDate = GETDATE(),
                                            FineAmount = @FineAmount,
                                            Status = 'Returned'
                                        WHERE TransactionID = @TransactionID";

                                    using (SqlCommand updateCmd = new SqlCommand(updateTransaction, con, sqlTx))
                                    {
                                        updateCmd.Parameters.AddWithValue("@TransactionID", transactionID);
                                        updateCmd.Parameters.AddWithValue("@FineAmount", fineAmount);
                                        updateCmd.ExecuteNonQuery();
                                    }

                                    if (fineAmount > 0)
                                    {
                                        string updateStudentFine = @"
                                            UPDATE Students
                                            SET TotalFine = TotalFine + @FineAmount
                                            WHERE StudentID = @StudentID";

                                        using (SqlCommand fineCmd = new SqlCommand(updateStudentFine, con, sqlTx))
                                        {
                                            fineCmd.Parameters.AddWithValue("@FineAmount", fineAmount);
                                            fineCmd.Parameters.AddWithValue("@StudentID", _studentID);
                                            fineCmd.ExecuteNonQuery();
                                        }
                                    }

                                    string updateBook = @"
                                        UPDATE Books
                                        SET IsAvailable = 1
                                        WHERE BookID = @BookID";

                                    using (SqlCommand bookCmd = new SqlCommand(updateBook, con, sqlTx))
                                    {
                                        bookCmd.Parameters.AddWithValue("@BookID", bookID);
                                        bookCmd.ExecuteNonQuery();
                                    }

                                    sqlTx.Commit();

                                    MessageBox.Show($"\"{bookTitle}\" has been returned successfully!",
                                        "Return Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    textBox1.Clear();
                                    pictureBox2.Image = null;
                                    LoadUnreturnedBooks();
                                }
                                catch (Exception txEx)
                                {
                                    sqlTx.Rollback();
                                    MessageBox.Show("Transaction failed: " + txEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing return: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalculateFine(DateTime dueDate)
        {
            if (DateTime.Now > dueDate)
            {
                int overdueDays = (DateTime.Now - dueDate).Days;
                if (overdueDays > 0)
                {
                    return overdueDays * 10m;
                }
            }
            return 0m;
        }

        private void button3_Click(object sender, EventArgs e)
        {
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
                LoadUnreturnedBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating due timeline: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // 1. Safety Check: Ensure a valid row and cell selection context actually exists
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0) return;

            // 2. FIXED: Verify that the "BookID" column has loaded into the DataGridView layout before querying
            if (dataGridView1.CurrentRow.Cells["BookID"] == null || dataGridView1.CurrentRow.Cells["BookID"].Value == null)
            {
                return;
            }

            try
            {
                int bookID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["BookID"].Value);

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
            {
                // Safe structural fallback clearout
                if (pictureBox2 != null)
                {
                    pictureBox2.Image = null;
                }
            }
        }
        private void DisplayQrCodeFromDb(object databaseValue)
        {
            if (databaseValue == null || databaseValue == DBNull.Value)
            {
                pictureBox2.Image = null;
                return;
            }

            try
            {
                byte[] qrBytes = (byte[])databaseValue;
                using (MemoryStream ms = new MemoryStream(qrBytes))
                {
                    pictureBox2.Image = Image.FromStream(ms);
                    pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            catch
            {
                pictureBox2.Image = null;
            }
        }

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
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void Return_Load_1(object sender, EventArgs e)
        {

        }
    }
}