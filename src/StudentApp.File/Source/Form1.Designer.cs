namespace StudentManagementFileMode
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            comboBox1 = new ComboBox();
            label3 = new Label();
            panel6 = new Panel();
            button15 = new Button();
            label5 = new Label();
            textBox1 = new TextBox();
            panel7 = new Panel();
            panel1 = new Panel();
            label2 = new Label();
            ExportButton = new Button();
            ImportButton = new Button();
            panel2 = new Panel();
            button5 = new Button();
            button3 = new Button();
            button4 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(120, 53, 15);
            label1.Location = new Point(217, 22);
            label1.Name = "label1";
            label1.Size = new Size(505, 31);
            label1.TabIndex = 0;
            label1.Text = "Students Management System⁭ Application";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(254, 243, 199);
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(120, 53, 15);
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(146, 64, 14);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Email, Column5 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 251, 235);
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(67, 20, 7);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(12, 105);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(644, 369);
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.TabIndex = 4;
            dataGridView1.TabStop = false;
            // 
            // Column1
            // 
            Column1.HeaderText = "StudentID";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "FirstName";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "LastName";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "BirthDate";
            Column4.Name = "Column4";
            // 
            // Email
            // 
            Email.HeaderText = "Address";
            Email.Name = "Email";
            // 
            // Column5
            // 
            Column5.HeaderText = "Email";
            Column5.Name = "Column5";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(255, 251, 235);
            comboBox1.ForeColor = Color.FromArgb(67, 20, 7);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "All Informations", "StudentID", "FirstName", "LastName", "BirthDate", "Address", "Email" });
            comboBox1.Location = new Point(88, 7);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(232, 23);
            comboBox1.TabIndex = 13;
            comboBox1.SelectedIndexChanged += SortOption_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(-2, 10);
            label3.Name = "label3";
            label3.Size = new Size(84, 15);
            label3.TabIndex = 14;
            label3.Text = "Enter to Sort :";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(255, 237, 213);
            panel6.BorderStyle = BorderStyle.Fixed3D;
            panel6.Controls.Add(button15);
            panel6.Controls.Add(label5);
            panel6.Controls.Add(textBox1);
            panel6.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            panel6.Location = new Point(665, 458);
            panel6.Name = "panel6";
            panel6.Size = new Size(330, 128);
            panel6.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panel6.TabIndex = 20;
            // 
            // button15
            // 
            button15.BackColor = Color.FromArgb(99, 102, 241);
            button15.FlatAppearance.BorderSize = 0;
            button15.FlatStyle = FlatStyle.Flat;
            button15.ForeColor = Color.White;
            button15.Location = new Point(117, 67);
            button15.Name = "button15";
            button15.Size = new Size(90, 38);
            button15.TabIndex = 3;
            button15.Text = "Search";
            button15.UseVisualStyleBackColor = false;
            button15.Click += SearchButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(103, 7);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 1;
            label5.Text = "Enter to Search :";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(255, 251, 235);
            textBox1.ForeColor = Color.FromArgb(67, 20, 7);
            textBox1.Location = new Point(3, 27);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(312, 21);
            textBox1.TabIndex = 2;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(255, 237, 213);
            panel7.BorderStyle = BorderStyle.Fixed3D;
            panel7.Controls.Add(label3);
            panel7.Controls.Add(comboBox1);
            panel7.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            panel7.Location = new Point(665, 105);
            panel7.Name = "panel7";
            panel7.Size = new Size(330, 165);
            panel7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel7.TabIndex = 20;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 237, 213);
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(ExportButton);
            panel1.Controls.Add(ImportButton);
            panel1.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            panel1.Location = new Point(665, 276);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 176);
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(103, 23);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 4;
            label2.Text = "Choose your option :";
            // 
            // ExportButton
            // 
            ExportButton.BackColor = Color.FromArgb(139, 92, 246);
            ExportButton.FlatAppearance.BorderSize = 0;
            ExportButton.FlatStyle = FlatStyle.Flat;
            ExportButton.ForeColor = Color.White;
            ExportButton.Location = new Point(44, 60);
            ExportButton.Name = "ExportButton";
            ExportButton.Size = new Size(90, 38);
            ExportButton.TabIndex = 1;
            ExportButton.Text = "Export";
            ExportButton.UseVisualStyleBackColor = false;
            ExportButton.Click += ExportButton_Click;
            // 
            // ImportButton
            // 
            ImportButton.BackColor = Color.FromArgb(14, 165, 233);
            ImportButton.FlatAppearance.BorderSize = 0;
            ImportButton.FlatStyle = FlatStyle.Flat;
            ImportButton.ForeColor = Color.White;
            ImportButton.Location = new Point(185, 60);
            ImportButton.Name = "ImportButton";
            ImportButton.Size = new Size(90, 38);
            ImportButton.TabIndex = 0;
            ImportButton.Text = "Import";
            ImportButton.UseVisualStyleBackColor = false;
            ImportButton.Click += ImportButton_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 237, 213);
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button2);
            panel2.Location = new Point(12, 480);
            panel2.Name = "panel2";
            panel2.Size = new Size(644, 106);
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.TabIndex = 22;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(20, 184, 166);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(492, 32);
            button5.Name = "button5";
            button5.Size = new Size(90, 38);
            button5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button5.TabIndex = 2;
            button5.Text = "Refresh";
            button5.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(59, 130, 246);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(180, 32);
            button3.Name = "button3";
            button3.Size = new Size(90, 38);
            button3.TabIndex = 1;
            button3.Text = "Modify";
            button3.UseVisualStyleBackColor = false;
            button3.Click += ModifyButton_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(239, 68, 68);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(340, 32);
            button4.Name = "button4";
            button4.Size = new Size(90, 38);
            button4.TabIndex = 1;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = false;
            button4.Click += DeleteButton_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(34, 197, 94);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(30, 32);
            button2.Name = "button2";
            button2.Size = new Size(90, 38);
            button2.TabIndex = 0;
            button2.Text = "Insert";
            button2.UseVisualStyleBackColor = false;
            button2.Click += InsertButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            MinimumSize = new Size(1000, 598);
            BackColor = Color.FromArgb(255, 247, 237);
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1010, 598);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel6);
            Controls.Add(panel7);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Sizable;
            Name = "Form1";
            Text = "Student Management Application";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Column5;
        private ComboBox comboBox1;
        private Label label3;
        private Panel panel6;
        private Button button15;
        private Label label5;
        private TextBox textBox1;
        private Panel panel7;
        private Panel panel1;
        private Button ImportButton;
        private Button ExportButton;
        private Panel panel2;
        private Button button5;
        private Button button3;
        private Button button4;
        private Button button2;
        private Label label2;
    }
}
