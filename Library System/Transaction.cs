using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Transaction : Form
    {

        private int _studentID;

        string connectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";

        public Transaction(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void Transaction_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                    SELECT
                        t.TransactionID,
                        b.Title AS BookName,
                        t.IssueDate,
                        t.DueDate,
                        t.ReturnDate
                    FROM Transactions t
                    INNER JOIN Books b
                        ON t.BookID = b.BookID
                    WHERE t.StudentID = @StudentID
                    ORDER BY t.IssueDate DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    dataGridView1.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dashboard =
                new Dashboard(_studentID, "", "");

            dashboard.Show();

            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}