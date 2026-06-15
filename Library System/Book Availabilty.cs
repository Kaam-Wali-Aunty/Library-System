using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Book_Availabilty : Form
    {
        private int _studentID;

        string connectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\BABER\Documents\LIbrary.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";

        public Book_Availabilty(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void Book_Availabilty_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                    @"SELECT
                        BookID,
                        Title,
                        Author,
                        Genre
                    FROM Books";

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
                MessageBox.Show(ex.Message);
            }
        }


        private void SearchBook()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                    @"SELECT
                        BookID,
                        Title,
                        Author,
                        Genre,
                        QRCode
                    FROM Books
                    WHERE
                    CAST(BookID AS VARCHAR) LIKE '%' + @search + '%'
                    OR Title LIKE '%' + @search + '%'";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        textBox1.Text.Trim());

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns["QRCode"] != null)
                    {
                        dataGridView1.Columns["QRCode"].Visible = false;
                    }

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["QRCode"] != DBNull.Value)
                        {
                            byte[] imageData =
                                (byte[])dt.Rows[0]["QRCode"];

                            MemoryStream ms =
                                new MemoryStream(imageData);

                            pictureBox2.Image =
                                Image.FromStream(ms);

                            pictureBox2.SizeMode =
                                PictureBoxSizeMode.StretchImage;
                        }
                        else
                        {
                            pictureBox2.Image = null;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Book not found.");
                        pictureBox2.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void IssueBook()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    //-----------------------------------
                    // Check student active
                    //-----------------------------------

                    string statusQuery =
                    @"SELECT Status
                    FROM Students
                    WHERE StudentID=@StudentID";

                    SqlCommand statusCmd =
                        new SqlCommand(statusQuery, con);

                    statusCmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    string status =
                        Convert.ToString(
                        statusCmd.ExecuteScalar());

                    if (status != "Active")
                    {
                        MessageBox.Show(
                            "Only active students can issue books.");
                        return;
                    }

                    //-----------------------------------
                    // Borrow limit
                    //-----------------------------------

                    string countQuery =
                    @"SELECT COUNT(*)
                    FROM Transactions
                    WHERE StudentID=@StudentID
                    AND ReturnDate IS NULL";

                    SqlCommand countCmd =
                        new SqlCommand(countQuery, con);

                    countCmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    int totalBooks =
                        Convert.ToInt32(
                        countCmd.ExecuteScalar());

                    if (totalBooks >= 3)
                    {
                        MessageBox.Show(
                            "Maximum 3 books allowed.");
                        return;
                    }

                    //-----------------------------------
                    // Check availability
                    //-----------------------------------

                    string availableQuery =
                    @"SELECT IsAvailable
                    FROM Books
                    WHERE BookID=@BookID";

                    SqlCommand availableCmd =
                        new SqlCommand(availableQuery, con);

                    availableCmd.Parameters.AddWithValue(
                        "@BookID",
                        textBox2.Text.Trim());

                    object result =
                        availableCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Book not found.");
                        return;
                    }

                    bool available =
                        Convert.ToBoolean(result);

                    if (!available)
                    {
                        MessageBox.Show(
                            "Book already issued.");
                        return;
                    }

                    //-----------------------------------
                    // Insert transaction
                    //-----------------------------------

                    string issueQuery =
                    @"INSERT INTO Transactions
                    (
                        StudentID,
                        BookID,
                        DueDate
                    )
                    VALUES
                    (
                        @StudentID,
                        @BookID,
                        DATEADD(DAY,14,GETDATE())
                    )";

                    SqlCommand issueCmd =
                        new SqlCommand(issueQuery, con);

                    issueCmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    issueCmd.Parameters.AddWithValue(
                        "@BookID",
                        textBox2.Text.Trim());

                    issueCmd.ExecuteNonQuery();

                    //-----------------------------------
                    // Update availability
                    //-----------------------------------

                    string updateQuery =
                    @"UPDATE Books
                    SET IsAvailable = 0
                    WHERE BookID=@BookID";

                    SqlCommand updateCmd =
                        new SqlCommand(updateQuery, con);

                    updateCmd.Parameters.AddWithValue(
                        "@BookID",
                        textBox2.Text.Trim());

                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Book Issued Successfully.");

                    textBox2.Clear();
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



        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            IssueBook();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SearchBook();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}