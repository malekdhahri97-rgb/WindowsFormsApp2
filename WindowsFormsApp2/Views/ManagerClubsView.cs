using System;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;

namespace WindowsFormsApp2.Views
{
    /// <summary>US5 create a club and US6 edit my clubs (Club Manager).</summary>
    public partial class ManagerClubsView : BaseView
    {
        public ManagerClubsView()
        {
            InitializeComponent();
            UI.StyleGrid(gridClubs);
        }

        public override void Reload()
        {
            gridClubs.DataSource = ClubController.GetByManager(Session.CurrentUser.StudentId);
        }

        private void btnRefresh_Click(object sender, EventArgs e) { Reload(); }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var f = new ClubEditForm(0))
            {
                if (f.ShowDialog(this) == DialogResult.OK) Reload();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e) { EditClub(); }

        private void gridClubs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditClub();
        }

        private void EditClub()
        {
            int id = UI.Selected(gridClubs);
            if (id == 0) return;
            using (var f = new ClubEditForm(id))
            {
                if (f.ShowDialog(this) == DialogResult.OK) Reload();
            }
        }
    }
}
