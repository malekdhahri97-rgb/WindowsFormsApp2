using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Views
{
    /// <summary>US5 create (clubId = 0) / US6 edit a club (manager) / US8 edit any club (administrator).</summary>
    public partial class ClubEditForm : Form
    {
        private readonly int clubId;
        private string currentLogo;      // logo already stored
        private string newLogoSource;    // file just chosen

        public ClubEditForm(int clubId)
        {
            this.clubId = clubId;
            InitializeComponent();
        }

        private void ClubEditForm_Load(object sender, EventArgs e)
        {
            Text = clubId == 0 ? "New club" : "Edit club";

            List<Category> categories = ClubController.GetCategories();
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";

            if (clubId == 0) return;
            Club club = ClubController.GetById(clubId);
            if (club == null) return;

            txtName.Text = club.Name;
            txtDescription.Text = club.Description;
            currentLogo = club.LogoPath;
            picLogo.Image = Files.LoadImage(club.LogoPath);
            txtLogo.Text = club.LogoPath == null ? "" : Path.GetFileName(club.LogoPath);
            for (int i = 0; i < categories.Count; i++)
                if (categories[i].CategoryId == club.CategoryId) cmbCategory.SelectedIndex = i;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Images|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                newLogoSource = dlg.FileName;
                txtLogo.Text = Path.GetFileName(dlg.FileName);
                if (picLogo.Image != null) picLogo.Image.Dispose();
                picLogo.Image = Files.LoadImage(dlg.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var category = cmbCategory.SelectedItem as Category;
            var club = new Club
            {
                ClubId = clubId,
                Name = txtName.Text,
                Description = txtDescription.Text,
                CategoryId = category == null ? 0 : category.CategoryId,
                ManagerId = Session.IsAdmin ? (int?)null : Session.CurrentUser.StudentId,
                LogoPath = currentLogo
            };

            if (newLogoSource != null)
            {
                if (!Files.IsImage(newLogoSource))
                {
                    UI.Error("The logo must be an image (jpg, png, gif or bmp).");
                    return;
                }
                club.LogoPath = Files.SaveImage(newLogoSource);
            }

            string error;
            if (clubId == 0) error = ClubController.Create(club);
            else if (Session.IsAdmin) error = AdminController.UpdateClub(club);
            else error = ClubController.Update(club);
            if (error != null)
            {
                if (newLogoSource != null) Files.Delete(club.LogoPath);
                UI.Error(error);
                return;
            }

            UI.Info(clubId == 0
                ? "Your club has been submitted. It will be visible to students after the administrator's approval."
                : "The club has been updated.");
            DialogResult = DialogResult.OK;
        }
    }
}
