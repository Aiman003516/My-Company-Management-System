using System;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Create an instance of the login form
            using (LoginForm loginForm = new LoginForm())
            {
                // Show the login form as a dialog. The application will wait here until it closes.
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // If the login was successful (DialogResult is OK), then run the main form.
                    Application.Run(new MainForm());
                }
                // If login was not successful, the application will simply exit.
            }
        }
    }
}