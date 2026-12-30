namespace StudentManagementSqlMode
{
    public partial class Form1 : Form
    {
        internal static StudentRepository Repository { get; } = new();

        private string? currentSearchTerm;

        public Form1()
        {
            InitializeComponent();
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            comboBox1.SelectedIndex = 0;
            button5.Click += RefreshButton_Click;
        }

        private bool LoadStudentsIntoGrid()
        {
            dataGridView1.Rows.Clear();
            try
            {
                List<Student> students = Repository.GetStudents(
                    currentSearchTerm,
                    comboBox1.SelectedItem?.ToString() == "No sorting" ? null : comboBox1.SelectedItem?.ToString());

                foreach (Student student in students)
                {
                    dataGridView1.Rows.Add(
                        student.Id,
                        student.FirstName,
                        student.LastName,
                        student.BirthDate?.ToString("dd/MM/yyyy") ?? string.Empty,
                        student.Address,
                        student.Email);
                }
                return true;
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
                return false;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadStudentsIntoGrid();
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string searchTerm = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Enter a first name, last name, or email to search.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentSearchTerm = searchTerm;
            if (LoadStudentsIntoGrid() && dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No matching students were found.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SortOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                LoadStudentsIntoGrid();
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                DefaultExt = "csv",
                AddExtension = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var writer = new StreamWriter(dialog.FileName);
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string[] fields = row.Cells
                        .Cast<DataGridViewCell>()
                        .Select(cell => EscapeCsv(cell.Value?.ToString() ?? string.Empty))
                        .ToArray();
                    writer.WriteLine(string.Join(",", fields));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not export the displayed students: {ex.Message}", "Export error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            using var form = new FormInsert();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadStudentsIntoGrid();
            }
        }

        private void ModifyButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a student to modify.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            using var form = new StudentModify(
                Convert.ToInt32(row.Cells[0].Value),
                row.Cells[1].Value?.ToString() ?? string.Empty,
                row.Cells[2].Value?.ToString() ?? string.Empty,
                row.Cells[3].Value?.ToString() ?? string.Empty,
                row.Cells[4].Value?.ToString() ?? string.Empty,
                row.Cells[5].Value?.ToString() ?? string.Empty);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadStudentsIntoGrid();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a student to delete.");
                return;
            }

            int studentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
            DialogResult result = MessageBox.Show(
                "Do you really want to delete this student?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Repository.DeleteStudent(studentId);
                LoadStudentsIntoGrid();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            currentSearchTerm = null;
            textBox1.Clear();
            comboBox1.SelectedIndex = 0;
            LoadStudentsIntoGrid();
        }

        private static string EscapeCsv(string value)
        {
            return value.IndexOfAny([',', '"', '\r', '\n']) >= 0
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;
        }

        private static void ShowDatabaseError(Exception exception)
        {
            MessageBox.Show($"The database operation failed: {exception.Message}", "Database error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
