using System;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;

namespace WindowsFormsApp2.Views
{
    /// <summary>US7 - the administrator validates club requests.</summary>
    public partial class PendingClubsView : BaseView
    {
        public PendingClubsView()
        {
            InitializeComponent();
            UI.StyleGrid(gridPending);
        }

        public override void Reload()
        {
            gridPending.DataSource = AdminController.GetPending();
        }

        private void btnRefresh_Click(object sender, EventArgs e) { Reload(); }

        private void btnApprove_Click(object sender, EventArgs e) { Decide(true); }

        private void btnReject_Click(object sender, EventArgs e) { Decide(false); }

        private void Decide(bool approve)
        {
            int id = UI.Selected(gridPending);
            if (id == 0) return;
            string club = UI.SelectedText(gridPending, "Club");
            if (!UI.Confirm((approve ? "Approve" : "Reject") + " the club \"" + club + "\"?")) return;
            if (!UI.Ok(AdminController.Decide(id, approve, txtComment.Text))) return;
            txtComment.Text = "";
            Reload();
        }
    }
}
