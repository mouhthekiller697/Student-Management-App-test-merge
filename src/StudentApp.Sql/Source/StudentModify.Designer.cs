namespace StudentManagementSqlMode
{
    partial class StudentModify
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
            button1 = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            richTextBox1 = new RichTextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            button2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            button1.Location = new Point(36, 365);
            button1.Name = "button1";
            button1.Size = new Size(116, 56);
            button1.TabIndex = 27;
            button1.Text = "Modify Informations";
            button1.BackColor = Color.FromArgb(59, 130, 246);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.UseVisualStyleBackColor = false;
            button1.Click += SaveChangesButton_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label7.Location = new Point(328, 371);
            label7.Name = "label7";
            label7.Size = new Size(45, 15);
            label7.TabIndex = 25;
            label7.Text = "Email :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label6.Location = new Point(305, 99);
            label6.Name = "label6";
            label6.Size = new Size(70, 15);
            label6.TabIndex = 24;
            label6.Text = "Birth Date :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label5.Location = new Point(315, 239);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 22;
            label5.Text = "Address :";
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            richTextBox1.Location = new Point(381, 169);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(209, 150);
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            richTextBox1.TabIndex = 21;
            richTextBox1.Text = "";
            richTextBox1.BackColor = Color.FromArgb(255, 251, 235);
            richTextBox1.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox3.Location = new Point(118, 248);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 21);
            textBox3.TabIndex = 20;
            textBox3.BackColor = Color.FromArgb(255, 251, 235);
            textBox3.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox2.Location = new Point(118, 169);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 21);
            textBox2.TabIndex = 19;
            textBox2.BackColor = Color.FromArgb(255, 251, 235);
            textBox2.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox1.Location = new Point(118, 107);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 21);
            textBox1.TabIndex = 18;
            textBox1.ReadOnly = true;
            textBox1.BackColor = Color.FromArgb(255, 251, 235);
            textBox1.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label4.Location = new Point(47, 251);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 17;
            label4.Text = "Last Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label3.Location = new Point(47, 172);
            label3.Name = "label3";
            label3.Size = new Size(73, 15);
            label3.TabIndex = 16;
            label3.Text = "First Name :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            label2.Location = new Point(47, 110);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 15;
            label2.Text = "StudentID :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(139, 24);
            label1.Name = "label1";
            label1.Size = new Size(338, 24);
            label1.TabIndex = 14;
            label1.Text = "Modify the Informations of a Student";
            label1.ForeColor = Color.FromArgb(120, 53, 15);
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox4.Location = new Point(376, 102);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(209, 21);
            textBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox4.TabIndex = 26;
            textBox4.BackColor = Color.FromArgb(255, 251, 235);
            textBox4.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            textBox5.Location = new Point(381, 371);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(209, 21);
            textBox5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBox5.TabIndex = 28;
            textBox5.BackColor = Color.FromArgb(255, 251, 235);
            textBox5.ForeColor = Color.FromArgb(31, 41, 55);
            // 
            // button2
            // 
            button2.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            button2.Location = new Point(178, 368);
            button2.Name = "button2";
            button2.Size = new Size(116, 53);
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.TabIndex = 29;
            button2.Text = "Undo";
            button2.BackColor = Color.FromArgb(100, 116, 139);
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.UseVisualStyleBackColor = false;
            button2.Click += UndoButton_Click;
            // 
            // StudentModify
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 247, 237);
            MinimumSize = new Size(637, 450);
            ClientSize = new Size(637, 450);
            Controls.Add(button2);
            Controls.Add(textBox5);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(label7);
            Controls.Add(label6);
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
            Name = "StudentModify";
            Text = "StudentModify";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label7;
        private Label label6;
        private Label label5;
        private RichTextBox richTextBox1;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox4;
        private TextBox textBox5;
        private Button button2;
    }
}