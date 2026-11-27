using System;
using System.Windows.Forms;
using WindowsFormsApp2.Controllers;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Views
{
    /// <summary>US4 - club details page: logo, name, category, manager and description.</summary>
    public partial class ClubDetailsForm : Form
    {
        private readonly int clubId;

        public ClubDetailsForm(int clubId)
        {
            this.clubId = clubId;
            InitializeComponent();
        }

        private void ClubDetailsForm_Load(object sender, EventArgs e)
        {
            Club club = ClubController.GetById(clubId);
            if (club == null || club.Status != "Approved")
            {
                UI.Error("This club is not available.");
                DialogResult = DialogResult.Cancel;
                return;
            }

            Text = club.Name;
            lblName.Text = club.Name;
            lblInfo.Text = "Category: " + club.CategoryName + "   |   Manager: " + (club.ManagerName ?? "not assigned");
            txtDescription.Text = club.Description;
            picLogo.Image = Files.LoadImage(club.LogoPath);
        }
    }
}
