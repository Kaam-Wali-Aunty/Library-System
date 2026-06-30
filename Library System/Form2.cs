using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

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

            if (string.IsNullOrWhiteSpace(textBox1.Text) || // Student ID
                string.IsNullOrWhiteSpace(textBox3.Text) || // First Name
                string.IsNullOrWhiteSpace(textBox4.Text) || // Last Name
                string.IsNullOrWhiteSpace(textBox5.Text) || // Email
                string.IsNullOrWhiteSpace(textBox6.Text) || // Password
                string.IsNullOrWhiteSpace(textBox7.Text))   // Confirm Password
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            // Gmail Validation
            if (!Regex.IsMatch(
                textBox5.Text.Trim(),
                @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Email must be a valid Gmail address.");
                textBox5.Focus();
                return;
            }

            // Password Match Validation
            if (textBox6.Text != textBox7.Text)
            {
                MessageBox.Show("Passwords do not match.");
                textBox7.Focus();
                return;
            }

            // Extract Department from Student ID
            string universityID = textBox1.Text.Trim();

            string[] parts = universityID.Split('-');

            if (parts.Length < 3)
            {
                MessageBox.Show(
                    "Invalid Student ID format.\nExample: 2024F-BCS-102");
                return;
            }

            string department = parts[1].ToUpper();

            // Optional: Full Department Names
            switch (department)
            {
                case "BCS":
                    department = "BS Computer Science";
                    break;

                case "BBA":
                    department = "Bachelor of Business Administration";
                    break;

                case "EEE":
                    department = "Electrical Engineering";
                    break;

                case "CE":
                    department = "Civil Engineering";
                    break;

                case "ME":
                    department = "Mechanical Engineering";
                    break;
            }

            string connectionString = DbConfig.ConnectionString;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check Duplicate Student ID
                    string checkQuery =
                    @"SELECT COUNT(*)
                      FROM Students
                      WHERE UniversityID=@UniversityID";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue(
                        "@UniversityID",
                        universityID);

                    int count =
                        (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Student ID already exists.");
                        return;
                    }

                    // Insert Student
                    string query =
                    @"INSERT INTO Students
                    (
                        UniversityID,
                        FirstName,
                        LastName,
                        Email,
                        Password,
                        Department,
                        Status
                    )
                    VALUES
                    (
                        @UniversityID,
                        @FirstName,
                        @LastName,
                        @Email,
                        @Password,
                        @Department,
                        'Active'
                    )";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UniversityID",
                        universityID);

                    cmd.Parameters.AddWithValue(
                        "@FirstName",
                        textBox3.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@LastName",
                        textBox4.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        textBox5.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Password",
                        textBox6.Text);

                    cmd.Parameters.AddWithValue(
                        "@Department",
                        department);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Registration Successful!");

                    // Clear Fields
                    textBox1.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    textBox7.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message);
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

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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
        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}