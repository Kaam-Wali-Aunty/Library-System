using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Library_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter Student ID and password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\BABER\\Documents\\LIbrary.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";

            string query = "SELECT StudentID, FirstName, LastName, Status FROM Students WHERE UniversityID = @UniversityID AND password = @Password";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UniversityID", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", textBox2.Text); // Hash in production!

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string status = reader["Status"].ToString();

                        if (status != "Active")
                        {
                            MessageBox.Show("Your account is not active. Please contact the library.",
                                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Store session info if needed
                        int studentID = Convert.ToInt32(reader["StudentID"]);
                        string fullName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                        reader.Close();
                        conn.Close();

                        // Open Dashboard and close login
                        Dashboard dashboard = new Dashboard(studentID, fullName);
                        dashboard.Show();
                        this.Hide(); // or this.Close()
                    }
                    else
                    {
                        MessageBox.Show("Invalid Student ID or Password.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.PasswordChar =
checkBox1.Checked ? '\0' : '*';
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Admin_login_page admin_Login_Page = new Admin_login_page();
            admin_Login_Page.Show();
            this.Hide();
        }
    }
}
