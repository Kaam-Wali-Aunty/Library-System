using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Library_System
{
    public partial class Dashboard : Form
    {
        private int _studentID;
        private string _fullName;

        string connectionString = DbConfig.ConnectionString;

        public Dashboard(int studentID, string firstName, string lastName)
        {
            InitializeComponent();

            _studentID = studentID;
            _fullName = firstName + " " + lastName;
        }

        public Dashboard(int studentID, string fullName)
        {
            InitializeComponent();

            _studentID = studentID;
            _fullName = fullName;
        }

        private void dashboardcs_Load(object sender, EventArgs e)
        {
            LoadStudentData();
        }

        private void LoadStudentData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //----------------------------------
                    // Student Name
                    //----------------------------------

                    string studentQuery =
                    @"SELECT FirstName
                      FROM Students
                      WHERE StudentID=@StudentID";

                    SqlCommand studentCmd =
                        new SqlCommand(studentQuery, con);

                    studentCmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    object result =
                        studentCmd.ExecuteScalar();

                    if (result != null)
                    {
                        label2.Text = result.ToString();
                    }

                    //----------------------------------
                    // Clear Labels
                    //----------------------------------

                    label3.Text = "";
                    label6.Text = "";
                    label7.Text = "";

                    label11.Text = "";
                    label9.Text = "";
                    label8.Text = "";

                    //----------------------------------
                    // Current Books
                    //----------------------------------

                    string booksQuery =
                    @"
                    SELECT TOP 3
                        b.Title,
                        t.DueDate
                    FROM Transactions t
                    INNER JOIN Books b
                    ON t.BookID = b.BookID
                    WHERE t.StudentID=@StudentID
                    AND t.ReturnDate IS NULL
                    ORDER BY t.IssueDate ASC";

                    SqlCommand booksCmd =
                        new SqlCommand(booksQuery, con);

                    booksCmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    SqlDataReader reader =
                        booksCmd.ExecuteReader();

                    int i = 0;

                    while (reader.Read())
                    {
                        string bookTitle =
                            reader["Title"].ToString();

                        string dueDate =
                            Convert.ToDateTime(
                            reader["DueDate"])
                            .ToString("dd/MM/yyyy");

                        if (i == 0)
                        {
                            label3.Text = bookTitle;
                            label11.Text = dueDate;
                        }
                        else if (i == 1)
                        {
                            label6.Text = bookTitle;
                            label9.Text = dueDate;
                        }
                        else if (i == 2)
                        {
                            label7.Text = bookTitle;
                            label8.Text = dueDate;
                        }

                        i++;
                    }

                    reader.Close();

                    //----------------------------------
                    // Total Active Books
                    //----------------------------------

                    string totalQuery =
                    @"SELECT COUNT(*)
                      FROM Transactions
                      WHERE StudentID=@StudentID
                      AND ReturnDate IS NULL";

                    SqlCommand totalCmd =
                        new SqlCommand(totalQuery, con);

                    totalCmd.Parameters.AddWithValue(
                        "@StudentID",
                        _studentID);

                    int totalBooks =
                        Convert.ToInt32(
                        totalCmd.ExecuteScalar());

                    label14.Text =
                        totalBooks.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error : " + ex.Message);
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Book_Availabilty book =
                new Book_Availabilty(_studentID);

            book.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Return returnBook = new Return(_studentID);

            returnBook.Show();

            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Transaction transaction = new Transaction(_studentID);
            transaction.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Notification notification = new Notification(_studentID);
            notification.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}