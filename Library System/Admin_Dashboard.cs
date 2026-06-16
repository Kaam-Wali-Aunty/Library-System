using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Admin_Dashboard : Form
    {
        private string connectionString = "Server=YOUR_SERVER;Database=YOUR_DATABASE;Integrated Security=True;";

        public Admin_Dashboard(int adminID)
        {
            InitializeComponent();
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

                    // label3 - Total Books Issued (all time)
                    string totalIssuedQuery = "SELECT COUNT(*) FROM Transactions";
                    SqlCommand cmd1 = new SqlCommand(totalIssuedQuery, con);
                    label3.Text = cmd1.ExecuteScalar().ToString();

                    // label4 - Overdue Books (Issued, not returned, past DueDate)
                    string overdueQuery = @"SELECT COUNT(*) FROM Transactions 
                                           WHERE ReturnDate IS NULL 
                                           AND DueDate < GETDATE() 
                                           AND Status = 'Issued'";
                    SqlCommand cmd2 = new SqlCommand(overdueQuery, con);
                    label4.Text = cmd2.ExecuteScalar().ToString();

                    // label5 - Active Books (currently available in inventory)
                    string activeBooksQuery = "SELECT COUNT(*) FROM Books WHERE IsAvailable = 1";
                    SqlCommand cmd3 = new SqlCommand(activeBooksQuery, con);
                    label5.Text = cmd3.ExecuteScalar().ToString();

                    // label7 - Total Fine Collected (paid fines only)
                    string fineQuery = @"SELECT ISNULL(SUM(FineAmount), 0) 
                                         FROM Transactions 
                                         WHERE FinePaid = 1";
                    SqlCommand cmd4 = new SqlCommand(fineQuery, con);
                    label7.Text = "Rs. " + cmd4.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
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
            Most_Borrow_Books most_Borrow_Books = new Most_Borrow_Books();
            most_Borrow_Books.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Defaulters defaulters = new Defaulters();
            defaulters.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Daily_Transaction daily_Transaction = new Daily_Transaction();
            daily_Transaction.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Inventory inventory = new Inventory();
            inventory.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}