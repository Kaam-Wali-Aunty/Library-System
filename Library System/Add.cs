using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_System
{
    public partial class Add : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;TrustServerCertificate=True";

        public Add()
        {
            InitializeComponent();
        }

        private void btnSaveBook_Click(object sender, EventArgs e)
        {
            // Gather input fields from your UI textboxes / comboboxes
            string isbn = textBox1.Text.Trim();
            string author = textBox2.Text.Trim();
            string title = textBox3.Text.Trim();
            string genre = comboBox1.SelectedItem?.ToString() ?? "Other";
            string quantityInput = textBox5.Text.Trim();

            // 1. Mandatory Fields Validation
            if (string.IsNullOrEmpty(isbn) || string.IsNullOrEmpty(title))
            {
                MessageBox.Show("ISBN and Title are mandatory fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Quantity Numeric Validation
            if (!int.TryParse(quantityInput, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid positive whole number for the quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate unique actions strings for the scanning screens to decode later
            string issuePayload = $"LIB_ISSUE_{isbn}";
            string returnPayload = $"LIB_RETURN_{isbn}";

            // Convert to byte arrays matching your database's IMAGE columns
            byte[] issueQrBytes = QrHandler.GenerateQrCodeBytes(issuePayload);
            byte[] returnQrBytes = QrHandler.GenerateQrCodeBytes(returnPayload);

            string query = @"
                INSERT INTO Books (ISBN, Title, Author, Genre, Issue_QRCode, Return_QRCode, IsAvailable)
                VALUES (@ISBN, @Title, @Author, @Genre, @IssueQR, @ReturnQR, 1);";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 3. Loop through and execute the query for the specified quantity
                    for (int i = 0; i < quantity; i++)
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ISBN", isbn);
                            cmd.Parameters.AddWithValue("@Title", title);
                            cmd.Parameters.AddWithValue("@Author", author);
                            cmd.Parameters.AddWithValue("@Genre", genre);

                            // Pass binary objects safely into SQL fields
                            cmd.Parameters.Add("@IssueQR", SqlDbType.Image).Value = (object)issueQrBytes ?? DBNull.Value;
                            cmd.Parameters.Add("@ReturnQR", SqlDbType.Image).Value = (object)returnQrBytes ?? DBNull.Value;

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show($"{quantity} copy/copies of the book added successfully with auto-generated QR Codes!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Route back to Inventory Form dashboard
                NavigateBackToInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database save failure: {ex.Message}", "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Back / Cancel button implementation
        private void button1_Click(object sender, EventArgs e)
        {
            NavigateBackToInventory();
        }

        private void NavigateBackToInventory()
        {
            Inventory inv = new Inventory();
            inv.Show();
            this.Hide();
        }

        private void Add_Load(object sender, EventArgs e)
        {
            // Automatically select the first item if genres are loaded in designer
            if (comboBox1.Items.Count > 0 && comboBox1.SelectedIndex == -1)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        // Unused design event placeholders
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}