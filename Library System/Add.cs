using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library_System
{
    public partial class Add : Form
    {
        private readonly string connectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;
        Integrated Security=True;
        Connect Timeout=30";

        public Add()
        {
            InitializeComponent();
        }

        private void Add_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Action & Adventure");
            comboBox1.Items.Add("Fantasy");
            comboBox1.Items.Add("Historical Fiction");
            comboBox1.Items.Add("Horror");
            comboBox1.Items.Add("Mystery & Detective");
            comboBox1.Items.Add("Romance");
            comboBox1.Items.Add("Sci-Fi (Science Fiction)");
            comboBox1.Items.Add("Thriller & Suspense");
            comboBox1.Items.Add("Biography & Memoir");
            comboBox1.Items.Add("Computer Science & Technology");
            comboBox1.Items.Add("Science & Nature");
            comboBox1.Items.Add("Poetry");

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                comboBox1.SelectedIndex == -1
               )
            {
                MessageBox.Show(
                    "Please fill all fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!int.TryParse(textBox5.Text, out int quantity))
            {
                MessageBox.Show(
                    "Quantity must be numeric.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (quantity <= 0)
            {
                MessageBox.Show(
                    "Quantity must be greater than 0.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    for (int i = 0; i < quantity; i++)
                    {
                        string issuePayload =
                            $"ISSUE|{textBox1.Text.Trim()}|{textBox2.Text.Trim()}|{Guid.NewGuid()}";

                        string returnPayload =
                            $"RETURN|{textBox1.Text.Trim()}|{textBox2.Text.Trim()}|{Guid.NewGuid()}";

                        byte[] issueQR =
                            QrHandler.GenerateQrCodeBytes(issuePayload);

                        byte[] returnQR =
                            QrHandler.GenerateQrCodeBytes(returnPayload);

                        string query =
                        @"INSERT INTO Books
                        (
                            ISBN,
                            Title,
                            Author,
                            Genre,
                            Issue_QRCode,
                            Return_QRCode,
                            IsAvailable
                        )
                        VALUES
                        (
                            @ISBN,
                            @Title,
                            @Author,
                            @Genre,
                            @IssueQR,
                            @ReturnQR,
                            1
                        )";

                        using (SqlCommand cmd =
                            new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue(
                                "@ISBN",
                                textBox1.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@Title",
                                textBox2.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@Author",
                                textBox3.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@Genre",
                                comboBox1.Text);

                            cmd.Parameters.Add(
                                "@IssueQR",
                                SqlDbType.Image).Value = issueQR;

                            cmd.Parameters.Add(
                                "@ReturnQR",
                                SqlDbType.Image).Value = returnQR;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        quantity + " Book(s) Added Successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox5.Clear();

                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Admin_Dashboard admin_Dashboard =
                new Admin_Dashboard(1001);

            admin_Dashboard.Show();
            this.Hide();
        }

        private void X_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}