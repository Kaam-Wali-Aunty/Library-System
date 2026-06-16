using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Admin_login_page : Form
    {
        private int _adminID;


        public Admin_login_page()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.PasswordChar =
checkBox1.Checked ? '\0' : '*';
        }



        private void button2_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter Username and Password.");
                return;
            }

            string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
    AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;
    Integrated Security=True;
    Connect Timeout=30";

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                    @"SELECT AdminID
              FROM Admin
              WHERE Username=@Username
              AND Password=@Password";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@Username",
                        textBox1.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@Password",
                        textBox2.Text);

                    object result =
                        cmd.ExecuteScalar();

                    if (result != null)
                    {
                        int adminID =
                            Convert.ToInt32(result);

                        MessageBox.Show(
                            "Login Successful!");

                        Admin_Dashboard dashboard =
new Admin_Dashboard(adminID);

                        dashboard.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid Username or Password.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message);
            }
        }
    }
}

