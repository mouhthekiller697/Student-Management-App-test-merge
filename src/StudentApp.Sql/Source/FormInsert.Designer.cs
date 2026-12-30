namespace StudentManagementSqlMode
{
    partial class FormInsert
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            richTextBox1 = new RichTextBox();
            label5 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label6 = new Label();
            textBox4 = new TextBox();
            label7 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(120, 53, 15);
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(150, 9);
            label1.Name = "label1";
            label1.Size = new Size(259, 31);
            label1.TabIndex = 0;
            label1.Text = "Insert a New Student";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label2.Location = new Point(23, 93);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 1;
            label2.Text = "StudentID :";
            label2.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label3.Location = new Point(23, 93);
            label3.Name = "label3";
            label3.Size = new Size(73, 15);
            label3.TabIndex = 2;
            label3.Text = "First Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label4.Location = new Point(23, 166);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 3;
            label4.Text = "Last Name :";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox1.Location = new Point(94, 90);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 21);
            textBox1.TabIndex = 4;
            textBox1.Visible = false;
            textBox1.BackColor = Color.FromArgb(255, 251, 235);
            textBox1.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox2.Location = new Point(94, 90);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 21);
            textBox2.TabIndex = 5;
            textBox2.BackColor = Color.FromArgb(255, 251, 235);
            textBox2.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox3.Location = new Point(94, 163);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 21);
            textBox3.TabIndex = 6;
            textBox3.BackColor = Color.FromArgb(255, 251, 235);
            textBox3.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            richTextBox1.Location = new Point(357, 152);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(209, 150);
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            richTextBox1.TabIndex = 7;
            richTextBox1.Text = "";
            richTextBox1.BackColor = Color.FromArgb(255, 251, 235);
            richTextBox1.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label5.Location = new Point(291, 222);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 8;
            label5.Text = "Address :";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            dateTimePicker1.Location = new Point(357, 76);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(209, 21);
            dateTimePicker1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateTimePicker1.TabIndex = 9;
            dateTimePicker1.CalendarMonthBackground = Color.White;
            dateTimePicker1.CalendarTitleBackColor = Color.FromArgb(31, 41, 55);
            dateTimePicker1.CalendarTitleForeColor = Color.White;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label6.Location = new Point(281, 82);
            label6.Name = "label6";
            label6.Size = new Size(70, 15);
            label6.TabIndex = 10;
            label6.Text = "Birth Date :";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox4.Location = new Point(357, 351);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(209, 21);
            textBox4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBox4.TabIndex = 12;
            textBox4.BackColor = Color.FromArgb(255, 251, 235);
            textBox4.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label7.Location = new Point(304, 354);
            label7.Name = "label7";
            label7.Size = new Size(45, 15);
            label7.TabIndex = 11;
            label7.Text = "Email :";
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(53, 351);
            button1.Name = "button1";
            button1.Size = new Size(116, 56);
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.TabIndex = 13;
            button1.Text = "Save Informations";
            button1.BackColor = Color.FromArgb(34, 197, 94);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.UseVisualStyleBackColor = false;
            button1.Click += SaveStudentButton_Click;
            // 
            // FormInsert
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowOnly;
            MinimumSize = new Size(578, 439);
            BackColor = Color.FromArgb(255, 247, 237);
            ClientSize = new Size(578, 439);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dateTimePicker1);
            Controls.Add(label5);
            Controls.Add(richTextBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Sizable;
            Name = "FormInsert";
            Text = "FormInsert";
            Load += InsertForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private RichTextBox richTextBox1;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private Label label6;
        private TextBox textBox4;
        private Label label7;
        private Button button1;
    }
}