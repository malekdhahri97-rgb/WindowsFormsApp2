using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp2.Helpers;

namespace WindowsFormsApp2.Views
{
    /// <summary>Main window of Sprint 1: header with the logo, role-based menu (US1) and the content area.
    /// The layout (header, menu buttons, content panel) is in MainForm.Designer.cs.</summary>
    public partial class MainForm : Form
    {
        public static MainForm Instance;
        public bool LoggedOut { get; private set; }

        private readonly Dictionary<Button, Func<BaseView>> pages = new Dictionary<Button, Func<BaseView>>();
        private readonly Color menuColor = Color.FromArgb(30, 41, 59);
        private readonly Color menuActiveColor = Color.FromArgb(51, 65, 85);
        private Button activeButton;
        private Button firstButton;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Instance = this;
            lblUser.Text = Session.CurrentUser.FullName + "  (" + Session.CurrentUser.Role + ")";

            // Register every menu button: which roles see it, and which screen it opens.
            //          button                  student manager admin   screen
            AddMenu(btnMenuClubs,           true,  false, false, () => new ClubsView());          // US2, US3, US4
            AddMenu(btnMenuMyClubs,         false, true,  false, () => new ManagerClubsView());   // US5, US6
            AddMenu(btnMenuPendingClubs,    false, false, true,  () => new PendingClubsView());   // US7
            AddMenu(btnMenuManageClubs,     false, false, true,  () => new AdminClubsView());     // US8
            AddMenu(btnMenuClubManagers,    false, false, true,  () => new ClubManagersView());   // US9
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (firstButton != null) firstButton.PerformClick();   // first screen of the role
        }

        private void AddMenu(Button button, bool student, bool manager, bool admin, Func<BaseView> factory)
        {
            bool visible = (Session.IsStudent && student) || (Session.IsManager && manager) || (Session.IsAdmin && admin);
            button.Visible = visible;
            if (visible && firstButton == null) firstButton = button;
            pages[button] = factory;
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            Highlight(button);
            ShowView(pages[button]());
        }

        private void Highlight(Button b)
        {
            if (activeButton != null) activeButton.BackColor = menuColor;
            activeButton = b;
            if (b != null) b.BackColor = menuActiveColor;
        }

        private void ShowView(BaseView view)
        {
            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.RemoveAt(0);
                old.Dispose();
            }
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
            view.Reload();
        }

        private void LogoOrName_Click(object sender, EventArgs e)
        {
            if (firstButton != null) firstButton.PerformClick();
        }

        private void pnlLogo_Paint(object sender, PaintEventArgs e)
        {
            UI.DrawLogoImage(e.Graphics, pnlLogo.Size, "logo_header.png", true);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }
    }
}
