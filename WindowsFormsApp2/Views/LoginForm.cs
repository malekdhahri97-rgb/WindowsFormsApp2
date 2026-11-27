using System;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Views
{
    /// <summary>US1 - login screen. The layout is in LoginForm.Designer.cs.</summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void pnlLogo_Paint(object sender, PaintEventArgs e)
        {
            UI.DrawLogoImage(e.Graphics, pnlLogo.Size, "logo_login.png", false);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string error;
            User user = AuthController.Login(txtEmail.Text, txtPassword.Text, out error);
            if (user == null)
            {
                UI.Error(error);
                return;
            }
            Session.CurrentUser = user;
            DialogResult = DialogResult.OK;
        }

        private void lblHint_Click(object sender, EventArgs e)
        {

        }
    }
}
