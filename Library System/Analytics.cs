using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library_System
{
    public partial class Analytics : Form
    {
        private int adminID;

        public Analytics(int currentAdminID)
        {

               
            InitializeComponent();
            adminID = currentAdminID;
        }

        private void Analytics_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Most Active Students");
            comboBox1.Items.Add("Popular Books");
            comboBox1.Items.Add("Peak Issuing Timings");
            comboBox1.Items.Add("Fine Trends");
            comboBox1.Items.Add("Department Wise Statistics");

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            string connectionString = DbConfig.ConnectionString;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "";

                    switch (comboBox1.Text)
                    {
                        case "Most Active Students":

                            query =
                            @"SELECT
                                S.StudentID,
                                S.FirstName + ' ' + S.LastName AS StudentName,
                                COUNT(T.TransactionID) AS BooksIssued
                              FROM Students S
                              INNER JOIN Transactions T
                              ON S.StudentID = T.StudentID
                              GROUP BY
                                S.StudentID,
                                S.FirstName,
                                S.LastName
                              ORDER BY BooksIssued DESC";
                            break;

                        case "Popular Books":

                            query =
                            @"SELECT
                                B.BookID,
                                B.Title,
                                B.Author,
                                COUNT(T.TransactionID) AS TimesIssued
                              FROM Books B
                              INNER JOIN Transactions T
                              ON B.BookID = T.BookID
                              GROUP BY
                                B.BookID,
                                B.Title,
                                B.Author
                              ORDER BY TimesIssued DESC";
                            break;

                        case "Peak Issuing Timings":

                            query =
                            @"SELECT
                                DATEPART(HOUR, IssueDate) AS IssueHour,
                                COUNT(*) AS TotalIssues
                              FROM Transactions
                              GROUP BY DATEPART(HOUR, IssueDate)
                              ORDER BY TotalIssues DESC";
                            break;

                        case "Fine Trends":

                            query =
                            @"SELECT
                                MONTH(IssueDate) AS MonthNumber,
                                SUM(FineAmount) AS TotalFineCollected
                              FROM Transactions
                              GROUP BY MONTH(IssueDate)
                              ORDER BY MonthNumber";
                            break;

                        case "Department Wise Statistics":

                            query =
                            @"SELECT
                                S.Department,
                                COUNT(T.TransactionID) AS TotalIssues
                              FROM Students S
                              LEFT JOIN Transactions T
                              ON S.StudentID = T.StudentID
                              GROUP BY S.Department
                              ORDER BY TotalIssues DESC";
                            break;
                    }

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    dataGridView1.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error:\n" + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Admin_Dashboard dashboard =
                new Admin_Dashboard(adminID);

            dashboard.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}