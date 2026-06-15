using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Text.RegularExpressions;
namespace Library_System
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            // Validation

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||  // UniversityID
                string.IsNullOrWhiteSpace(textBox3.Text) ||  // FirstName
                string.IsNullOrWhiteSpace(textBox4.Text) ||  // LastName
                string.IsNullOrWhiteSpace(textBox5.Text) ||  // Email
                string.IsNullOrWhiteSpace(textBox6.Text) ||  // Password
                string.IsNullOrWhiteSpace(textBox7.Text))    // Confirm Password
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            // Gmail validation
            if (!Regex.IsMatch(textBox5.Text.Trim(),
                @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Email must be a valid Gmail address.");
                textBox5.Focus();
                return;
            }

            // Password match
            if (textBox6.Text != textBox7.Text)
            {
                MessageBox.Show("Passwords do not match.");
                textBox7.Focus();
                return;
            }

            string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if University ID already exists
                    string checkQuery =
                    "SELECT COUNT(*) FROM Students WHERE UniversityID=@UniversityID";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue("@UniversityID",
                        textBox1.Text.Trim());

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("University ID already exists.");
                        return;
                    }

                    string query = @"INSERT INTO Students
                            (
                                UniversityID,
                                FirstName,
                                LastName,
                                Email,
                                Password,
                                Status
                            )
                            VALUES
                            (
                                @UniversityID,
                                @FirstName,
                                @LastName,
                                @Email,
                                @Password,
                                'Active'
                            )";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@UniversityID",
                    textBox1.Text.Trim());

                    cmd.Parameters.AddWithValue("@FirstName",
                    textBox3.Text.Trim());

                    cmd.Parameters.AddWithValue("@LastName",
                    textBox4.Text.Trim());

                    cmd.Parameters.AddWithValue("@Email",
                    textBox5.Text.Trim());

                    cmd.Parameters.AddWithValue("@Password",
                        textBox7.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registration Successful!");

                    // Clear Textboxes
                    textBox1.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox7.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox6.PasswordChar =
     checkBox1.Checked ? '\0' : '*';

            textBox7.PasswordChar =
                checkBox1.Checked ? '\0' : '*';
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
