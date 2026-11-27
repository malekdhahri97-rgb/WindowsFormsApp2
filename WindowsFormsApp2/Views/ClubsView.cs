using System;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Views
{
    /// <summary>US2 - list of approved clubs with search and category filter (all roles).</summary>
    public partial class ClubsView : BaseView
    {
        public ClubsView()
        {
            InitializeComponent();
            UI.StyleGrid(gridClubs);

            var categories = ClubController.GetCategories();
            categories.Insert(0, new Category { CategoryId = 0, Name = "All categories" });
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
        }

        public override void Reload()
        {
            var category = cmbCategory.SelectedItem as Category;
            gridClubs.DataSource = ClubController.GetApproved(txtSearch.Text, category == null ? 0 : category.CategoryId);
        }

        private void btnSearch_Click(object sender, EventArgs e) { Reload(); }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e) { Reload(); }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Reload();
            }
        }

        private void btnDetails_Click(object sender, EventArgs e) { ShowDetails(); }

        private void gridClubs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ShowDetails();
        }

        private void ShowDetails()
        {
            int id = UI.Selected(gridClubs);
            if (id == 0) return;
            using (var f = new ClubDetailsForm(id))
            {
                f.ShowDialog(this);
            }
            Reload();
        }
    }
}
