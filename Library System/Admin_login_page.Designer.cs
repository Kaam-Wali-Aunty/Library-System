
namespace Library_System
{
    partial class Admin_login_page
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label2 = new Label();
            button1 = new Button();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            checkBox1 = new CheckBox();
            label6 = new Label();
            button2 = new Button();
            label4 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label3 = new Label();
            X = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(447, 553);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(128, 411);
            label2.Name = "label2";
            label2.Size = new Size(196, 25);
            label2.TabIndex = 5;
            label2.Text = "Are You An Student?";
            // 
            // button1
            // 
            button1.BackColor = Color.GhostWhite;
            button1.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(75, 439);
            button1.Name = "button1";
            button1.Size = new Size(294, 36);
            button1.TabIndex = 3;
            button1.Text = "STUDENT LOGIN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(65, 256);
            label1.Name = "label1";
            label1.Size = new Size(304, 38);
            label1.TabIndex = 2;
            label1.Text = "SSUET Library System";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.ssuet_removebg_preview;
            pictureBox2.Location = new Point(104, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(244, 218);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(483, 371);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(134, 24);
            checkBox1.TabIndex = 30;
            checkBox1.Text = "Show password";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(483, 299);
            label6.Name = "label6";
            label6.Size = new Size(101, 25);
            label6.TabIndex = 29;
            label6.Text = "Password:";
            // 
            // button2
            // 
            button2.BackColor = Color.GhostWhite;
            button2.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(543, 412);
            button2.Name = "button2";
            button2.Size = new Size(187, 36);
            button2.TabIndex = 24;
            button2.Text = "LOGIN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(483, 219);
            label4.Name = "label4";
            label4.Size = new Size(168, 25);
            label4.TabIndex = 28;
            label4.Text = "Admin Username:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(483, 327);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(318, 27);
            textBox2.TabIndex = 27;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(483, 247);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(318, 27);
            textBox1.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Symbol", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(483, 142);
            label3.Name = "label3";
            label3.Size = new Size(122, 38);
            label3.TabIndex = 25;
            label3.Text = "SIGN IN";
            // 
            // X
            // 
            X.AutoSize = true;
            X.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            X.Location = new Point(827, 10);
            X.Name = "X";
            X.Size = new Size(25, 28);
            X.TabIndex = 23;
            X.Text = "X";
            X.Click += X_Click;
            // 
            // Admin_login_page
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 551);
            Controls.Add(checkBox1);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(X);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Admin_login_page";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin_login_page";
            Load += Admin_login_page_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }




        #endregion

        private Panel panel1;
        private Label label2;
        private Button button1;
        private Label label1;
        private PictureBox pictureBox2;
        private CheckBox checkBox1;
        private Label label6;
        private Button button2;
        private Label label4;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label X;
    }
}