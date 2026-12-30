namespace LINKER_SI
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
            titleLabel = new Label();
            subtitleLabel = new Label();
            cardFile = new Panel();
            fileTitle = new Label();
            fileDesc = new Label();
            fileButton = new Button();
            cardDb = new Panel();
            dbTitle = new Label();
            dbDesc = new Label();
            passwordLabel = new Label();
            passwordBox = new TextBox();
            showPasswordCheck = new CheckBox();
            dbButton = new Button();
            cardFile.SuspendLayout();
            cardDb.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.FromArgb(139, 58, 15);
            titleLabel.Location = new Point(12, 22);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(576, 42);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Students Management System";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // subtitleLabel
            // 
            subtitleLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            subtitleLabel.ForeColor = Color.Black;
            subtitleLabel.Location = new Point(12, 78);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(576, 24);
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "Choose your work method :";
            subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardFile
            // 
            cardFile.BackColor = Color.FromArgb(255, 236, 214);
            cardFile.BorderStyle = BorderStyle.FixedSingle;
            cardFile.Controls.Add(fileButton);
            cardFile.Controls.Add(fileDesc);
            cardFile.Controls.Add(fileTitle);
            cardFile.Location = new Point(30, 120);
            cardFile.Name = "cardFile";
            cardFile.Size = new Size(255, 230);
            cardFile.TabIndex = 2;
            // 
            // fileTitle
            // 
            fileTitle.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            fileTitle.ForeColor = Color.Black;
            fileTitle.Location = new Point(0, 14);
            fileTitle.Name = "fileTitle";
            fileTitle.Size = new Size(253, 26);
            fileTitle.TabIndex = 0;
            fileTitle.Text = "FILE";
            fileTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fileDesc
            // 
            fileDesc.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fileDesc.ForeColor = Color.FromArgb(70, 40, 20);
            fileDesc.Location = new Point(15, 52);
            fileDesc.Name = "fileDesc";
            fileDesc.Size = new Size(223, 100);
            fileDesc.TabIndex = 1;
            fileDesc.Text = "Students are saved in a simple text file.\r\n\r\nNothing to install, no password needed.";
            fileDesc.TextAlign = ContentAlignment.TopCenter;
            // 
            // fileButton
            // 
            fileButton.BackColor = Color.FromArgb(34, 197, 94);
            fileButton.Cursor = Cursors.Hand;
            fileButton.FlatAppearance.BorderSize = 0;
            fileButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            fileButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 163, 74);
            fileButton.FlatStyle = FlatStyle.Flat;
            fileButton.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fileButton.ForeColor = Color.White;
            fileButton.Location = new Point(15, 172);
            fileButton.Name = "fileButton";
            fileButton.Size = new Size(223, 42);
            fileButton.TabIndex = 2;
            fileButton.Text = "Open File Mode";
            fileButton.UseVisualStyleBackColor = false;
            fileButton.Click += fileButton_Click;
            // 
            // cardDb
            // 
            cardDb.BackColor = Color.FromArgb(255, 236, 214);
            cardDb.BorderStyle = BorderStyle.FixedSingle;
            cardDb.Controls.Add(dbButton);
            cardDb.Controls.Add(showPasswordCheck);
            cardDb.Controls.Add(passwordBox);
            cardDb.Controls.Add(passwordLabel);
            cardDb.Controls.Add(dbDesc);
            cardDb.Controls.Add(dbTitle);
            cardDb.Location = new Point(315, 120);
            cardDb.Name = "cardDb";
            cardDb.Size = new Size(255, 230);
            cardDb.TabIndex = 3;
            // 
            // dbTitle
            // 
            dbTitle.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            dbTitle.ForeColor = Color.Black;
            dbTitle.Location = new Point(0, 14);
            dbTitle.Name = "dbTitle";
            dbTitle.Size = new Size(253, 26);
            dbTitle.TabIndex = 0;
            dbTitle.Text = "DATABASE";
            dbTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dbDesc
            // 
            dbDesc.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dbDesc.ForeColor = Color.FromArgb(70, 40, 20);
            dbDesc.Location = new Point(15, 46);
            dbDesc.Name = "dbDesc";
            dbDesc.Size = new Size(223, 38);
            dbDesc.TabIndex = 1;
            dbDesc.Text = "Students are saved in PostgreSQL. A password is required.";
            dbDesc.TextAlign = ContentAlignment.TopCenter;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            passwordLabel.ForeColor = Color.Black;
            passwordLabel.Location = new Point(15, 92);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 15);
            passwordLabel.TabIndex = 2;
            passwordLabel.Text = "Password :";
            // 
            // passwordBox
            // 
            passwordBox.BackColor = Color.FromArgb(255, 250, 240);
            passwordBox.Font = new Font("Times New Roman", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordBox.Location = new Point(15, 112);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(223, 23);
            passwordBox.TabIndex = 3;
            passwordBox.UseSystemPasswordChar = true;
            // 
            // showPasswordCheck
            // 
            showPasswordCheck.AutoSize = true;
            showPasswordCheck.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            showPasswordCheck.ForeColor = Color.FromArgb(70, 40, 20);
            showPasswordCheck.Location = new Point(15, 141);
            showPasswordCheck.Name = "showPasswordCheck";
            showPasswordCheck.Size = new Size(108, 19);
            showPasswordCheck.TabIndex = 4;
            showPasswordCheck.Text = "Show password";
            showPasswordCheck.UseVisualStyleBackColor = true;
            showPasswordCheck.CheckedChanged += showPasswordCheck_CheckedChanged;
            // 
            // dbButton
            // 
            dbButton.BackColor = Color.FromArgb(59, 130, 246);
            dbButton.Cursor = Cursors.Hand;
            dbButton.FlatAppearance.BorderSize = 0;
            dbButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            dbButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            dbButton.FlatStyle = FlatStyle.Flat;
            dbButton.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dbButton.ForeColor = Color.White;
            dbButton.Location = new Point(15, 172);
            dbButton.Name = "dbButton";
            dbButton.Size = new Size(223, 42);
            dbButton.TabIndex = 5;
            dbButton.Text = "Open Database Mode";
            dbButton.UseVisualStyleBackColor = false;
            dbButton.Click += dbButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 238);
            ClientSize = new Size(600, 375);
            Controls.Add(cardDb);
            Controls.Add(cardFile);
            Controls.Add(subtitleLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management Application";
            cardFile.ResumeLayout(false);
            cardDb.ResumeLayout(false);
            cardDb.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label titleLabel;
        private Label subtitleLabel;
        private Panel cardFile;
        private Label fileTitle;
        private Label fileDesc;
        private Button fileButton;
        private Panel cardDb;
        private Label dbTitle;
        private Label dbDesc;
        private Label passwordLabel;
        private TextBox passwordBox;
        private CheckBox showPasswordCheck;
        private Button dbButton;
    }
}
