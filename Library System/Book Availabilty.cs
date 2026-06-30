using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Book_Availabilty : Form
    {
        private int _studentID;
        string connectionString = DbConfig.ConnectionString;

        public Book_Availabilty(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;

            // CRITICAL: Ensure Load event is connected
            this.Load += new System.EventHandler(this.Book_Availabilty_Load);
        }

        private void Book_Availabilty_Load(object sender, EventArgs e)
        {
            // Clear labels first to remove design-time text
            label5.Text = "";
            label6.Text = "";
            label7.Text = "";
            label8.Text = "";

            LoadBooks();
            LoadAIRecommendations();
        }

        // ============================================
        // AI RECOMMENDATIONS - Labels 5 to 8
        // ============================================
        private void LoadAIRecommendations()
        {
            // Reset all labels to default
            label5.Text = "Can't recommend.";
            label6.Text = "Can't recommend.";
            label7.Text = "Can't recommend.";
            label8.Text = "Can't recommend.";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if student has any borrowing history
                    string historyCheck = @"
                        SELECT COUNT(*) 
                        FROM Transactions 
                        WHERE StudentID = @StudentID";

                    SqlCommand historyCmd = new SqlCommand(historyCheck, con);
                    historyCmd.Parameters.AddWithValue("@StudentID", _studentID);
                    int historyCount = Convert.ToInt32(historyCmd.ExecuteScalar());

                    SqlDataReader reader;

                    if (historyCount > 0)
                    {
                        // Student has history - recommend same genre + popular fallback
                        string query = @"
                            SELECT TOP 4 BookID, Title, Author, Genre, RecReason
                            FROM (
                                -- Priority 1: Same genre as most borrowed
                                SELECT b.BookID, b.Title, b.Author, b.Genre, 
                                       'Based on your History' AS RecReason, 
                                       1 AS Priority,
                                       COUNT(t2.TransactionID) AS Pop
                                FROM Books b
                                LEFT JOIN Transactions t2 ON b.BookID = t2.BookID
                                WHERE b.Genre = (
                                    SELECT TOP 1 b2.Genre 
                                    FROM Transactions t3 
                                    INNER JOIN Books b2 ON t3.BookID = b2.BookID 
                                    WHERE t3.StudentID = @StudentID 
                                    GROUP BY b2.Genre 
                                    ORDER BY COUNT(*) DESC
                                )
                                AND b.IsAvailable = 1 
                                AND b.BookID NOT IN (
                                    SELECT BookID FROM Transactions 
                                    WHERE StudentID = @StudentID AND ReturnDate IS NULL
                                )
                                GROUP BY b.BookID, b.Title, b.Author, b.Genre

                                UNION ALL

                                -- Priority 2: Most popular globally
                                SELECT b.BookID, b.Title, b.Author, b.Genre, 
                                       'Popular Choice' AS RecReason, 
                                       2 AS Priority,
                                       COUNT(t.TransactionID) AS Pop
                                FROM Books b
                                INNER JOIN Transactions t ON b.BookID = t.BookID
                                WHERE b.IsAvailable = 1 
                                AND b.BookID NOT IN (
                                    SELECT BookID FROM Transactions 
                                    WHERE StudentID = @StudentID AND ReturnDate IS NULL
                                )
                                GROUP BY b.BookID, b.Title, b.Author, b.Genre
                            ) AS Combined
                            ORDER BY Priority ASC, Pop DESC, BookID DESC;";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@StudentID", _studentID);
                        reader = cmd.ExecuteReader();
                    }
                    else
                    {
                        // No history - just show most popular books
                        string query = @"
                            SELECT TOP 4 b.BookID, b.Title, b.Author, b.Genre, 
                                   'Popular Choice' AS RecReason,
                                   2 AS Priority,
                                   COUNT(t.TransactionID) AS Pop
                            FROM Books b
                            INNER JOIN Transactions t ON b.BookID = t.BookID
                            WHERE b.IsAvailable = 1 
                            AND b.BookID NOT IN (
                                SELECT BookID FROM Transactions 
                                WHERE StudentID = @StudentID AND ReturnDate IS NULL
                            )
                            GROUP BY b.BookID, b.Title, b.Author, b.Genre
                            ORDER BY Pop DESC, b.BookID DESC;";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@StudentID", _studentID);
                        reader = cmd.ExecuteReader();
                    }

                    // Fill labels using reader (same pattern as Dashboard)
                    int i = 0;

                    while (reader.Read())
                    {
                        string bookTitle = reader["Title"].ToString();
                        string author = reader["Author"].ToString();
                        string genre = reader["Genre"].ToString();
                        string reason = reader["RecReason"].ToString();

                        if (i == 0)
                        {
                            label5.Text = $"1. {bookTitle} by {author} ({genre}) — [{reason}]";
                        }
                        else if (i == 1)
                        {
                            label6.Text = $"2. {bookTitle} by {author} ({genre}) — [{reason}]";
                        }
                        else if (i == 2)
                        {
                            label7.Text = $"3. {bookTitle} by {author} ({genre}) — [{reason}]";
                        }
                        else if (i == 3)
                        {
                            label8.Text = $"4. {bookTitle} by {author} ({genre}) — [{reason}]";
                        }

                        i++;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                // On error, keep "Can't recommend."
                label5.Text = "Can't recommend.";
                label6.Text = "Can't recommend.";
                label7.Text = "Can't recommend.";
                label8.Text = "Can't recommend.";
            }
        }

        // ============================================
        // LOAD ALL BOOKS INTO DATAGRIDVIEW
        // ============================================
        private void LoadBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT BookID, Title, Author, Genre
                        FROM Books
                        WHERE IsAvailable = 1";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ============================================
        // SEARCH BOOK BY ID OR TITLE
        // ============================================
        private void SearchBook()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT BookID, Title, Author, Genre, QRCode
                        FROM Books
                        WHERE CAST(BookID AS VARCHAR) LIKE '%' + @search + '%'
                        OR Title LIKE '%' + @search + '%'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@search", textBox1.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns["QRCode"] != null)
                        dataGridView1.Columns["QRCode"].Visible = false;

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["QRCode"] != DBNull.Value)
                        {
                            byte[] imageData = (byte[])dt.Rows[0]["QRCode"];
                            MemoryStream ms = new MemoryStream(imageData);
                            pictureBox2.Image = Image.FromStream(ms);
                            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                        }
                        else
                        {
                            pictureBox2.Image = null;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Book not found.");
                        pictureBox2.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ============================================
        // ISSUE BOOK TO STUDENT
        // ============================================
        private void IssueBook()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1. Check student status
                    string statusQuery = "SELECT Status FROM Students WHERE StudentID = @StudentID";
                    SqlCommand statusCmd = new SqlCommand(statusQuery, con);
                    statusCmd.Parameters.AddWithValue("@StudentID", _studentID);
                    string status = Convert.ToString(statusCmd.ExecuteScalar());

                    if (status != "Active")
                    {
                        MessageBox.Show("Only active students can issue books.");
                        return;
                    }

                    // 2. Check borrow limit
                    string countQuery = @"
                        SELECT COUNT(*) 
                        FROM Transactions 
                        WHERE StudentID = @StudentID AND ReturnDate IS NULL";

                    SqlCommand countCmd = new SqlCommand(countQuery, con);
                    countCmd.Parameters.AddWithValue("@StudentID", _studentID);
                    int totalBooks = Convert.ToInt32(countCmd.ExecuteScalar());

                    if (totalBooks >= 3)
                    {
                        MessageBox.Show("Maximum 3 books allowed.");
                        return;
                    }

                    // 3. Check book availability
                    string availableQuery = "SELECT IsAvailable FROM Books WHERE BookID = @BookID";
                    SqlCommand availableCmd = new SqlCommand(availableQuery, con);
                    availableCmd.Parameters.AddWithValue("@BookID", textBox2.Text.Trim());
                    object result = availableCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Book not found.");
                        return;
                    }

                    bool available = Convert.ToBoolean(result);
                    if (!available)
                    {
                        MessageBox.Show("Book already issued.");
                        return;
                    }

                    // 4. Insert transaction
                    string issueQuery = @"
                        INSERT INTO Transactions (StudentID, BookID, DueDate)
                        VALUES (@StudentID, @BookID, DATEADD(DAY, 14, GETDATE()))";

                    SqlCommand issueCmd = new SqlCommand(issueQuery, con);
                    issueCmd.Parameters.AddWithValue("@StudentID", _studentID);
                    issueCmd.Parameters.AddWithValue("@BookID", textBox2.Text.Trim());
                    issueCmd.ExecuteNonQuery();

                    // 5. Update availability
                    string updateQuery = "UPDATE Books SET IsAvailable = 0 WHERE BookID = @BookID";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@BookID", textBox2.Text.Trim());
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show("Book Issued Successfully.");
                    textBox2.Clear();

                    // Refresh everything
                    LoadAIRecommendations();
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ============================================
        // BUTTON EVENT HANDLERS
        // ============================================
        private void button1_Click_1(object sender, EventArgs e) { SearchBook(); }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(_studentID, "", "");
            dashboard.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e) { IssueBook(); }

        // ============================================
        // OTHER EVENT HANDLERS (empty)
        // ============================================
        private void label1_Click(object sender, EventArgs e) { Application.Exit(); }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
    }
}