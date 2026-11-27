namespace WindowsFormsApp2.Views
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify
        /// the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMenuClubs = new System.Windows.Forms.Button();
            this.btnMenuMyClubs = new System.Windows.Forms.Button();
            this.btnMenuPendingClubs = new System.Windows.Forms.Button();
            this.btnMenuManageClubs = new System.Windows.Forms.Button();
            this.btnMenuClubManagers = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.flowRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlMenu.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.flowRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Size = new System.Drawing.Size(970, 656);
            // 
            // pnlMenu
            // 
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnlMenu.Size = new System.Drawing.Size(210, 600);
            this.pnlMenu.WrapContents = false;
            this.pnlMenu.Controls.Add(this.btnMenuClubs);
            this.pnlMenu.Controls.Add(this.btnMenuMyClubs);
            this.pnlMenu.Controls.Add(this.btnMenuPendingClubs);
            this.pnlMenu.Controls.Add(this.btnMenuManageClubs);
            this.pnlMenu.Controls.Add(this.btnMenuClubManagers);
            // 
            // btnMenuClubs
            // 
            this.btnMenuClubs.Name = "btnMenuClubs";
            this.btnMenuClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuClubs.ForeColor = System.Drawing.Color.White;
            this.btnMenuClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnMenuClubs.Size = new System.Drawing.Size(210, 46);
            this.btnMenuClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuClubs.UseVisualStyleBackColor = false;
            this.btnMenuClubs.Text = "   Clubs";
            this.btnMenuClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuMyClubs
            // 
            this.btnMenuMyClubs.Name = "btnMenuMyClubs";
            this.btnMenuMyClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuMyClubs.ForeColor = System.Drawing.Color.White;
            this.btnMenuMyClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuMyClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuMyClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuMyClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnMenuMyClubs.Size = new System.Drawing.Size(210, 46);
            this.btnMenuMyClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuMyClubs.UseVisualStyleBackColor = false;
            this.btnMenuMyClubs.Text = "   My clubs";
            this.btnMenuMyClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuPendingClubs
            // 
            this.btnMenuPendingClubs.Name = "btnMenuPendingClubs";
            this.btnMenuPendingClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuPendingClubs.ForeColor = System.Drawing.Color.White;
            this.btnMenuPendingClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuPendingClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPendingClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuPendingClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnMenuPendingClubs.Size = new System.Drawing.Size(210, 46);
            this.btnMenuPendingClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuPendingClubs.UseVisualStyleBackColor = false;
            this.btnMenuPendingClubs.Text = "   Club requests";
            this.btnMenuPendingClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuManageClubs
            // 
            this.btnMenuManageClubs.Name = "btnMenuManageClubs";
            this.btnMenuManageClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuManageClubs.ForeColor = System.Drawing.Color.White;
            this.btnMenuManageClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuManageClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuManageClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuManageClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnMenuManageClubs.Size = new System.Drawing.Size(210, 46);
            this.btnMenuManageClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuManageClubs.UseVisualStyleBackColor = false;
            this.btnMenuManageClubs.Text = "   Manage clubs";
            this.btnMenuManageClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuClubManagers
            // 
            this.btnMenuClubManagers.Name = "btnMenuClubManagers";
            this.btnMenuClubManagers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuClubManagers.ForeColor = System.Drawing.Color.White;
            this.btnMenuClubManagers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuClubManagers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuClubManagers.FlatAppearance.BorderSize = 0;
            this.btnMenuClubManagers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnMenuClubManagers.Size = new System.Drawing.Size(210, 46);
            this.btnMenuClubManagers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuClubManagers.UseVisualStyleBackColor = false;
            this.btnMenuClubManagers.Text = "   Club managers";
            this.btnMenuClubManagers.Click += new System.EventHandler(this.Menu_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1180, 64);
            this.pnlHeader.Controls.Add(this.pnlLogo);
            this.pnlHeader.Controls.Add(this.lblAppName);
            this.pnlHeader.Controls.Add(this.flowRight);
            // 
            // pnlLogo
            // 
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlLogo.Location = new System.Drawing.Point(14, 9);
            this.pnlLogo.Size = new System.Drawing.Size(46, 46);
            this.pnlLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLogo_Paint);
            this.pnlLogo.Click += new System.EventHandler(this.LogoOrName_Click);
            // 
            // lblAppName
            // 
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.AutoSize = true;
            this.lblAppName.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(68, 17);
            this.lblAppName.Text = "University Clubs";
            this.lblAppName.Click += new System.EventHandler(this.LogoOrName_Click);
            // 
            // flowRight
            // 
            this.flowRight.Name = "flowRight";
            this.flowRight.AutoSize = true;
            this.flowRight.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.flowRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowRight.Padding = new System.Windows.Forms.Padding(0, 14, 10, 0);
            this.flowRight.Size = new System.Drawing.Size(300, 64);
            this.flowRight.WrapContents = false;
            this.flowRight.Controls.Add(this.lblUser);
            this.flowRight.Controls.Add(this.btnLogout);
            // 
            // lblUser
            // 
            this.lblUser.Name = "lblUser";
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.Text = "User (Role)";
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Margin = new System.Windows.Forms.Padding(3, 7, 12, 0);
            // 
            // btnLogout
            // 
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.ForeColor = System.Drawing.Color.Black;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogout.Size = new System.Drawing.Size(100, 32);
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "University Clubs";
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.pnlMenu.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.flowRight.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.FlowLayoutPanel pnlMenu;
        private System.Windows.Forms.Button btnMenuClubs;
        private System.Windows.Forms.Button btnMenuMyClubs;
        private System.Windows.Forms.Button btnMenuPendingClubs;
        private System.Windows.Forms.Button btnMenuManageClubs;
        private System.Windows.Forms.Button btnMenuClubManagers;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.FlowLayoutPanel flowRight;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLogout;
    }
}
