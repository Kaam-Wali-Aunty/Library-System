using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Branch : Form
    {
        private int adminID;

        // Dynamic path configuration string referencing your centralized database instance
        private readonly string connectionString = DbConfig.ConnectionString;

        // Constructor accepting the logged-in administrator context
        public Branch(int adminID = 1001)
        {
            InitializeComponent();
            this.adminID = adminID;
        }

        private void Branch_Load(object sender, EventArgs e)
        {
            LoadBranchGrid();
        }

        /// <summary>
        /// Populates the primary DataGridView (dataGridView1) by pulling unique branches 
        /// and counting the assigned admins directly from your existing Admin table.
        /// </summary>
        private void LoadBranchGrid()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT 
                            ISNULL(Branch, 'Unassigned') AS [Branch Name], 
                            COUNT(AdminID) AS [Assigned Admins]
                        FROM Admin
                        GROUP BY Branch;";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading branch directory: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Searches and filters branches in the Admin table based on user input.
        /// </summary>
        private void SearchBranches()
        {
            string searchInput = textBox1.Text.Trim();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT 
                            ISNULL(Branch, 'Unassigned') AS [Branch Name], 
                            COUNT(AdminID) AS [Assigned Admins]
                        FROM Admin
                        WHERE Branch LIKE '%' + @search + '%'
                        GROUP BY Branch;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@search", searchInput);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing search: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Execution trigger button handler (button1) for search queries.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            SearchBranches();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Admin_Dashboard admin_Dashboard = new Admin_Dashboard(adminID);
            admin_Dashboard.Show();
            this.Hide();
        }

        // Safe stubs for design event layout linkages
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}