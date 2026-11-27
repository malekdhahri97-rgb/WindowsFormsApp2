using System;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;

namespace WindowsFormsApp2.Views
{
    /// <summary>US8 - the administrator manages all clubs: edit, suspend / reactivate, delete.</summary>
    public partial class AdminClubsView : BaseView
    {
        public AdminClubsView()
        {
            InitializeComponent();
            UI.StyleGrid(gridClubs);
        }

        public override void Reload()
        {
            gridClubs.DataSource = AdminController.GetAllClubs();
        }

        private void btnRefresh_Click(object sender, EventArgs e) { Reload(); }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = UI.Selected(gridClubs);
            if (id == 0) return;
            using (var f = new ClubEditForm(id))
            {
                if (f.ShowDialog(this) == DialogResult.OK) Reload();
            }
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            int id = UI.Selected(gridClubs);
            if (id == 0) return;
            string club = UI.SelectedText(gridClubs, "Club");
            bool suspend = UI.SelectedText(gridClubs, "Status") != "Suspended";
            if (!UI.Confirm((suspend ? "Suspend" : "Reactivate") + " the club \"" + club + "\"?")) return;
            if (!UI.Ok(AdminController.SetSuspended(id, suspend))) return;
            Reload();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = UI.Selected(gridClubs);
            if (id == 0) return;
            string club = UI.SelectedText(gridClubs, "Club");
            if (!UI.Confirm("Delete the club \"" + club + "\"? This cannot be undone.")) return;
            if (!UI.Ok(AdminController.DeleteClub(id))) return;
            Reload();
        }
    }
}
