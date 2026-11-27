using System;
using System.Windows.Forms;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Views;

namespace WindowsFormsApp2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DbInit.EnsureCreated();   // creates the database, the tables and demo data if needed
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot connect to SQL Server (" + Db.Server + ").\n\n" +
                    "Install/enable SQL Server LocalDB (Visual Studio Installer > Individual components > SQL Server Express LocalDB), " +
                    "or put your server name in a file called dbserver.txt next to the .exe (for example .\\SQLEXPRESS).\n\n" +
                    "Details: " + ex.Message,
                    "University Clubs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }

                bool loggedOut;
                using (var main = new MainForm())
                {
                    main.ShowDialog();
                    loggedOut = main.LoggedOut;
                }
                Session.CurrentUser = null;
                if (!loggedOut) break;
            }
        }
    }
}
