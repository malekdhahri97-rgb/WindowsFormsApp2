using System;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Views
{
    /// <summary>US9 - the administrator assigns a manager to a club or removes the manager of a club.</summary>
    public partial class ClubManagersView : BaseView
    {
        public ClubManagersView()
        {
            InitializeComponent();
            UI.StyleGrid(gridClubs);
        }

        public override void Reload()
        {
            gridClubs.DataSource = AdminController.GetAllClubs();
            cmbManager.DataSource = AdminController.GetManagers();
            cmbManager.DisplayMember = "FullName";
        }

        private void btnRefresh_Click(object sender, EventArgs e) { Reload(); }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            int clubId = UI.Selected(gridClubs);
            if (clubId == 0) return;
            var manager = cmbManager.SelectedItem as User;
            if (manager == null) { UI.Error("Please choose a manager."); return; }
            if (!UI.Ok(AdminController.AssignManager(clubId, manager.StudentId))) return;
            Reload();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int clubId = UI.Selected(gridClubs);
            if (clubId == 0) return;
            string club = UI.SelectedText(gridClubs, "Club");
            if (!UI.Confirm("Remove the manager of the club \"" + club + "\"?")) return;
            if (!UI.Ok(AdminController.RemoveManager(clubId))) return;
            Reload();
        }
    }
}
