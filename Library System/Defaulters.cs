using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Defaulters : Form
    {
        private int adminID;

        // Enterprise connection targeting the local SQL Express server
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;TrustServerCertificate=True";

        public Defaulters(int adminID = 1001)
        {
            InitializeComponent();
            this.adminID = adminID;
        }

        private void Defaulters_Load(object sender, EventArgs e)
        {
            RefreshDefaultersData();
        }

        /// <summary>
        /// Orchestrates fine processing updates and synchronizes data rendering into the UI grid.
        /// </summary>
        private void RefreshDefaultersData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Step 1: Execute batch fine processing algorithms
                    string updateQuery = @"
                        UPDATE Transactions
                        SET FineAmount = DATEDIFF(DAY, DueDate, GETDATE()) * 20,
                            Status = 'Overdue'
                        WHERE ReturnDate IS NULL 
                          AND DueDate < GETDATE();";

                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                    {
                        updateCmd.ExecuteNonQuery();
                    }

                    // Step 2: Fetch the unified record fields for display mapping
                    string selectQuery = @"
                        SELECT 
                            t.TransactionID,
                            s.UniversityID,
                            (s.FirstName + ' ' + s.LastName) AS StudentName,
                            b.Title AS BookTitle,
                            t.IssueDate,
                            t.DueDate,
                            t.FineAmount,
                            t.Status
                        FROM Transactions t
                        INNER JOIN Students s ON t.StudentID = s.StudentID
                        INNER JOIN Books b ON t.BookID = b.BookID
                        WHERE t.ReturnDate IS NULL 
                          AND t.DueDate < GETDATE()
                        ORDER BY t.FineAmount DESC;";

                    using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(selectCmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            // Bind the localized engine data structure directly to your UI element
                            dataGridView1.DataSource = dt;
                            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error synchronizing defaulter records: {ex.Message}", "Database Sync Error",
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
            // Optional UI styling hooks
        }
    }
}