using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Admin_Dashboard : Form
    {
        private readonly int _currentAdminID;
        private readonly string connectionString = DbConfig.ConnectionString;

        public Admin_Dashboard(int adminID)
        {
            InitializeComponent();
            _currentAdminID = adminID; // Cache logged admin session context if needed
        }

        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1. Total Books Issued (All-time tracking)
                    string totalIssuedQuery = "SELECT COUNT(*) FROM Transactions";
                    using (SqlCommand cmd1 = new SqlCommand(totalIssuedQuery, con))
                    {
                        label3.Text = cmd1.ExecuteScalar().ToString();
                    }

                    // 2. Overdue Books (Safeguarded query using your specific table structure: Issued, unreturned, past due date)
                    string overdueQuery = @"SELECT COUNT(*) FROM Transactions 
                                           WHERE ReturnDate IS NULL 
                                           AND DueDate < GETDATE()";
                    using (SqlCommand cmd2 = new SqlCommand(overdueQuery, con))
                    {
                        label4.Text = cmd2.ExecuteScalar().ToString();
                    }

                    // 3. Active Inventory Volumes Available
                    string activeBooksQuery = "SELECT COUNT(*) FROM Books WHERE IsAvailable = 1";
                    using (SqlCommand cmd3 = new SqlCommand(activeBooksQuery, con))
                    {
                        label5.Text = cmd3.ExecuteScalar().ToString();
                    }

                    // 4. Total Fine Collection (sum of all fines recorded on returned books)
                    string fineQuery = @"SELECT ISNULL(SUM(FineAmount), 0) FROM Transactions WHERE FineAmount > 0";

                    using (SqlCommand cmd4 = new SqlCommand(fineQuery, con))
                    {
                        object result = cmd4.ExecuteScalar();
                        decimal totalFine = 0m; // <-- Fixed the typo here!

                        if (result != null && result != DBNull.Value)
                        {
                            totalFine = Convert.ToDecimal(result);
                        }

                        // Formats decimal value seamlessly to two fractional points (e.g., Rs. 50.00)
                        label7.Text = "Rs. " + totalFine.ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard Sync Failure: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Most_Borrow_Books mostBorrow = new Most_Borrow_Books();
            mostBorrow.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Defaulters defaultersView = new Defaulters();
            defaultersView.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Daily_Transaction dailyTx = new Daily_Transaction();
            dailyTx.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Inventory invView = new Inventory();
            invView.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Analytics analytics = new Analytics(2);
            analytics.Show();
            this.Hide();
        }

        // Clean event handler wrappers
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        private void button7_Click(object sender, EventArgs e)
        {
            Branch branches = new Branch(); 
            this.Hide();
            branches.Show();    
        }
    }
}