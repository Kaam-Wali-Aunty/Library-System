using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Notification : Form
    {
        private int _studentID;

        // Using your system configuration profile database string format
        private readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";

        // Constructor accepting student identity context
        public Notification(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        // Alternative fallback constructor if required by designer tools
        public Notification()
        {
            InitializeComponent();
            // Assign a default diagnostic id context boundary if instantiated empty
            _studentID = 1;
        }

        private void Notification_Load(object sender, EventArgs e)
        {
            LoadOverdueBooksAndFines();
        }

        /// <summary>
        /// Pulls transaction rows where the due date is past today, calculating fines dynamically.
        /// </summary>
        private void LoadOverdueBooksAndFines()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // SQL statement calculating Overdue Days and a flat rate fine of 10 per day
                    string query = @"
                        SELECT 
                            t.TransactionID,
                            b.Title AS [Book Name],
                            t.IssueDate AS [Issue Date],
                            t.DueDate AS [Due Date],
                            DATEDIFF(day, t.DueDate, GETDATE()) AS [Days Overdue],
                            (DATEDIFF(day, t.DueDate, GETDATE()) * 10) AS [Fine Amount (Rs)]
                        FROM Transactions t
                        INNER JOIN Books b ON t.BookID = b.BookID
                        WHERE t.StudentID = @StudentID
                          AND t.ReturnDate IS NULL
                          AND t.DueDate < GETDATE()
                        ORDER BY t.DueDate ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", _studentID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Bind complete structured container directly to the UI view grid context
                        dataGridView1.DataSource = dt;

                        // Clean layout formatting metrics
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dataGridView1.ReadOnly = true;
                        dataGridView1.AllowUserToAddRows = false;
                    }
                }

                // Friendly notice if the student doesn't owe any fine balances
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("Great news! You have no overdue books or outstanding fines.",
                        "Clear Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error compiling fine notification balances: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional click handler hooks
        }
    }
}