using System.Diagnostics;

namespace LINKER_SI
{
    public partial class Form1 : Form
    {
        // =====================================================================================
        //  PATHS TO CHANGE ON EACH PC  (this is the ONLY place you have to edit)
        //
        //  Every computer stores the projects in a different folder, so write the full path of
        //  the two programs (.exe files) between the quotes below.
        //
        //  How to find the path of a program:
        //    1. Open the project in Visual Studio 2022 and build it:  Build > Build Solution
        //       (Ctrl+Shift+B).  The .exe file is created by this step.
        //    2. In "Solution Explorer", right-click the project name
        //       > "Open Folder in File Explorer".
        //    3. In the folder that opens, go to:  bin > Debug > net8.0-windows
        //       (or bin > Release > net8.0-windows if you built in Release mode).
        //    4. You will see a file with the project's name ending with ".exe",
        //       for example "TP 3.exe".
        //    5. Hold SHIFT + right-click on that .exe > "Copy as path".
        //    6. Paste it below, between the quotes. Windows adds its own quotes, so DELETE them
        //       (keep only the @"..." quotes).
        //
        //  Example:
        //    @"C:\Users\YourName\Desktop\MyProjects\StudentFile\bin\Debug\net8.0-windows\TP 3.exe"
        //
        //  TIP: if you put the launcher and the two programs in the SAME folder (for example
        //  MyApp\Launcher.exe, MyApp\File\TP 3.exe, MyApp\Database\TP 3.exe), you can write a path
        //  that works on every PC without editing it:
        //    Path.Combine(AppContext.BaseDirectory, "File", "TP 3.exe")
        //  (AppContext.BaseDirectory = the folder where this launcher is located)
        // =====================================================================================

        // Program WITHOUT database (the "normal" one that uses data.txt)
        private static readonly string FileAppPath =
            @"C:\PUT\THE\PATH\OF\THE\FILE\PROJECT\bin\Debug\net8.0-windows\TP 3.exe";

        // Program WITH PostgreSQL
        private static readonly string DatabaseAppPath =
            @"C:\PUT\THE\PATH\OF\THE\DATABASE\PROJECT\bin\Debug\net8.0-windows\TP 3.exe";

        // =====================================================================================
        //  ACCESS PASSWORD of the DATABASE mode (change it here if you want another one).
        //  The launcher only checks it; it is NOT the PostgreSQL password.
        //  (The PostgreSQL password stays in the database project, file Db.cs.)
        // =====================================================================================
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

        // ---------------- FILE mode: no password ----------------
        private void fileButton_Click(object sender, EventArgs e)
        {
            StartProgram(FileAppPath);
        }

        // ---------------- DATABASE mode: password required ----------------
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

            StartProgram(DatabaseAppPath);
        }

        private void showPasswordCheck_CheckedChanged(object sender, EventArgs e)
        {
            // checked = show the characters, unchecked = hide them with dots
            passwordBox.UseSystemPasswordChar = !showPasswordCheck.Checked;
        }

        // ---------------- starts the chosen program, then closes the launcher ----------------
        private void StartProgram(string exePath)
        {
            // The path was not edited, or it is wrong for this PC
            if (!File.Exists(exePath))
            {
                MessageBox.Show(
                    "The program was not found here:\n\n" + exePath +
                    "\n\nOpen Form1.cs and write the correct path at the top of the file " +
                    "(the explanation is in the comments), then rebuild the launcher.\n" +
                    "Also make sure that project was built at least once.",
                    "Program not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var info = new ProcessStartInfo
                {
                    FileName = exePath,
                    // start it in its own folder, so it finds its own files (data.txt, ...)
                    WorkingDirectory = Path.GetDirectoryName(exePath)!,
                    UseShellExecute = false
                };

                Process.Start(info);
                Close();   // the launcher is no longer needed
            }
            catch (Exception ex)
            {
                MessageBox.Show("The program could not be started:\n\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
