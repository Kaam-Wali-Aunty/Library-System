using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Most_Borrow_Books : Form
    {
        private int adminID;

        // Decoupled connection string utilizing the local server instance target
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;TrustServerCertificate=True";

        public Most_Borrow_Books(int adminID = 1001)
        {
            InitializeComponent();
            this.adminID = adminID;
        }

        private void Most_Borrow_Books_Load(object sender, EventArgs e)
        {
            LoadMostBorrowedBooks();
        }

        /// <summary>
        /// Populates the DataGridView with books ordered by lease frequency in ascending order.
        /// </summary>
        private void LoadMostBorrowedBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Aggregates total occurrences inside the Transactions table grouped by item attributes
                    string query = @"
                        SELECT 
                            b.BookID,
                            b.ISBN,
                            b.Title,
                            b.Author,
                            b.Genre,
                            COUNT(t.TransactionID) AS TotalTimesIssued
                        FROM Books b
                        INNER JOIN Transactions t ON b.BookID = t.BookID
                        GROUP BY b.BookID, b.ISBN, b.Title, b.Author, b.Genre
                        ORDER BY TotalTimesIssued ASC;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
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
                MessageBox.Show($"Error compiling borrow metrics: {ex.Message}", "Database Error",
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Optional graphics overrides or container panels
        }
    }
}