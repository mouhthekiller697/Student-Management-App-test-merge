using System.Globalization;

namespace StudentManagementSqlMode
{
    public partial class StudentModify : Form
    {
        private readonly int studentId;
        private readonly string startFirstName;
        private readonly string startLastName;
        private readonly string startBirthDate;
        private readonly string startAddress;
        private readonly string startEmail;
        private bool hasChanges;
        private bool isSettingText;

        public StudentModify(
            int id,
            string firstName,
            string lastName,
            string birthDate,
            string address,
            string email)
        {
            InitializeComponent();
            studentId = id;
            startFirstName = firstName;
            startLastName = lastName;
            startBirthDate = birthDate;
            startAddress = address;
            startEmail = email;

            HookTextChangedEvents();
            PutOriginalValuesInBoxes();
        }

        private void HookTextChangedEvents()
        {
            textBox2.TextChanged += FieldChanged;
            textBox3.TextChanged += FieldChanged;
            textBox4.TextChanged += FieldChanged;
            richTextBox1.TextChanged += FieldChanged;
            textBox5.TextChanged += FieldChanged;
        }

        private void FieldChanged(object? sender, EventArgs e)
        {
            if (isSettingText)
            {
                return;
            }

            hasChanges = true;
            button2.Enabled = true;
        }

        private void PutOriginalValuesInBoxes()
        {
            isSettingText = true;
            textBox1.Text = studentId.ToString(CultureInfo.InvariantCulture);
            textBox2.Text = startFirstName;
            textBox3.Text = startLastName;
            textBox4.Text = startBirthDate;
            richTextBox1.Text = startAddress;
            textBox5.Text = startEmail;
            isSettingText = false;

            hasChanges = false;
            button2.Enabled = false;
        }

        private void SaveChangesButton_Click(object sender, EventArgs e)
        {
            string firstName = textBox2.Text.Trim();
            string lastName = textBox3.Text.Trim();
            string address = richTextBox1.Text.Trim();
            string email = textBox5.Text.Trim();
            if (!DateTime.TryParseExact(
                    textBox4.Text.Trim(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime birthDate))
            {
                MessageBox.Show("Enter a valid date in dd/MM/yyyy format.", "Invalid student information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            string? validationError = StudentValidation.Validate(firstName, lastName, birthDate, address, email);
            if (validationError is not null)
            {
                MessageBox.Show(validationError, "Invalid student information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Form1.Repository.UpdateStudent(studentId, firstName, lastName, birthDate, address, email);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update the student: {ex.Message}", "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UndoButton_Click(object sender, EventArgs e)
        {
            if (!hasChanges)
            {
                return;
            }

            DialogResult choice = MessageBox.Show(
                "Reset all fields back to the original values?",
                "Undo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (choice == DialogResult.Yes)
            {
                PutOriginalValuesInBoxes();
            }
        }
    }
}
