namespace LINKER_SI
{
    public partial class Form1 : Form
    {
        private const string AccessPassword = "1234";

        public Form1()
        {
            InitializeComponent();

            // Press Enter in the password box = click "Open Database Mode"
            passwordBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;   // no "ding" sound
                    dbButton.PerformClick();
                }
            };
        }

        private void fileButton_Click(object sender, EventArgs e)
        {
            OpenMode(new StudentManagementFileMode.Form1());
        }

        private void dbButton_Click(object sender, EventArgs e)
        {
            if (passwordBox.Text.Length == 0)
            {
                MessageBox.Show("Please enter the password first.", "Password required",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                passwordBox.Focus();
                return;
            }

            // wrong password: refuse, clear the box and let the user try again
            if (passwordBox.Text != AccessPassword)
            {
                MessageBox.Show("Wrong password. Please try again.", "Access denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordBox.Clear();
                passwordBox.Focus();
                return;
            }

            OpenMode(new StudentManagementSqlMode.Form1());
        }

        private void showPasswordCheck_CheckedChanged(object sender, EventArgs e)
        {
            // checked = show the characters, unchecked = hide them with dots
            passwordBox.UseSystemPasswordChar = !showPasswordCheck.Checked;
        }

        private void OpenMode(Form mode)
        {
            Hide();
            try
            {
                using (mode)
                {
                    mode.ShowDialog(this);
                }
            }
            finally
            {
                Show();
                Activate();
            }
        }
    }
}
