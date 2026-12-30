namespace StudentManagementSqlMode
{
    public partial class FormInsert : Form
    {
        public FormInsert()
        {
            InitializeComponent();
        }

        private void SaveStudentButton_Click(object sender, EventArgs e)
        {
            string firstName = textBox2.Text.Trim();
            string lastName = textBox3.Text.Trim();
            string address = richTextBox1.Text.Trim();
            string email = textBox4.Text.Trim();
            DateTime birthDate = dateTimePicker1.Value.Date;

            string? validationError = StudentValidation.Validate(firstName, lastName, birthDate, address, email);
            if (validationError is not null)
            {
                MessageBox.Show(validationError, "Invalid student information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Form1.Repository.AddStudent(firstName, lastName, birthDate, address, email);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save the student: {ex.Message}", "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertForm_Load(object sender, EventArgs e)
        {
        }
    }
}
