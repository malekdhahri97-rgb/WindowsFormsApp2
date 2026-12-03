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
            this.tlpStrip = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStripGreen = new System.Windows.Forms.Panel();
            this.pnlStripTeal = new System.Windows.Forms.Panel();
            this.pnlStripBlue = new System.Windows.Forms.Panel();
            this.pnlStripPurple = new System.Windows.Forms.Panel();
            this.pnlStripYellow = new System.Windows.Forms.Panel();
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
            this.lblTagline = new System.Windows.Forms.Label();
            this.flowRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tlpStrip.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.flowRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpStrip
            // 
            this.tlpStrip.ColumnCount = 5;
            this.tlpStrip.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStrip.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStrip.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStrip.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStrip.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStrip.Location = new System.Drawing.Point(0, 0);
            this.tlpStrip.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStrip.RowCount = 1;
            this.tlpStrip.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStrip.Size = new System.Drawing.Size(1180, 6);
            this.tlpStrip.Controls.Add(this.pnlStripGreen, 0, 0);
            this.tlpStrip.Controls.Add(this.pnlStripTeal, 1, 0);
            this.tlpStrip.Controls.Add(this.pnlStripBlue, 2, 0);
            this.tlpStrip.Controls.Add(this.pnlStripPurple, 3, 0);
            this.tlpStrip.Controls.Add(this.pnlStripYellow, 4, 0);
            this.tlpStrip.Name = "tlpStrip";
            this.tlpStrip.TabIndex = 0;
            // 
            // pnlStripGreen
            // 
            this.pnlStripGreen.BackColor = System.Drawing.Color.FromArgb(58, 160, 116);
            this.pnlStripGreen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStripGreen.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStripGreen.Size = new System.Drawing.Size(236, 6);
            this.pnlStripGreen.Name = "pnlStripGreen";
            this.pnlStripGreen.TabIndex = 0;
            // 
            // pnlStripTeal
            // 
            this.pnlStripTeal.BackColor = System.Drawing.Color.FromArgb(27, 163, 155);
            this.pnlStripTeal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStripTeal.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStripTeal.Size = new System.Drawing.Size(236, 6);
            this.pnlStripTeal.Name = "pnlStripTeal";
            this.pnlStripTeal.TabIndex = 1;
            // 
            // pnlStripBlue
            // 
            this.pnlStripBlue.BackColor = System.Drawing.Color.FromArgb(47, 111, 228);
            this.pnlStripBlue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStripBlue.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStripBlue.Size = new System.Drawing.Size(236, 6);
            this.pnlStripBlue.Name = "pnlStripBlue";
            this.pnlStripBlue.TabIndex = 2;
            // 
            // pnlStripPurple
            // 
            this.pnlStripPurple.BackColor = System.Drawing.Color.FromArgb(117, 80, 200);
            this.pnlStripPurple.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStripPurple.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStripPurple.Size = new System.Drawing.Size(236, 6);
            this.pnlStripPurple.Name = "pnlStripPurple";
            this.pnlStripPurple.TabIndex = 3;
            // 
            // pnlStripYellow
            // 
            this.pnlStripYellow.BackColor = System.Drawing.Color.FromArgb(246, 170, 28);
            this.pnlStripYellow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStripYellow.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStripYellow.Size = new System.Drawing.Size(236, 6);
            this.pnlStripYellow.Name = "pnlStripYellow";
            this.pnlStripYellow.TabIndex = 4;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Size = new System.Drawing.Size(970, 650);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 1;
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.pnlMenu.Size = new System.Drawing.Size(220, 600);
            this.pnlMenu.WrapContents = false;
            this.pnlMenu.Controls.Add(this.btnMenuClubs);
            this.pnlMenu.Controls.Add(this.btnMenuMyClubs);
            this.pnlMenu.Controls.Add(this.btnMenuPendingClubs);
            this.pnlMenu.Controls.Add(this.btnMenuManageClubs);
            this.pnlMenu.Controls.Add(this.btnMenuClubManagers);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.TabIndex = 2;
            // 
            // btnMenuClubs
            // 
            this.btnMenuClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuClubs.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMenuClubs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnMenuClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuClubs.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenuClubs.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMenuClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.btnMenuClubs.Size = new System.Drawing.Size(220, 52);
            this.btnMenuClubs.Text = "   Clubs";
            this.btnMenuClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuClubs.UseVisualStyleBackColor = false;
            this.btnMenuClubs.Name = "btnMenuClubs";
            this.btnMenuClubs.TabIndex = 0;
            this.btnMenuClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuMyClubs
            // 
            this.btnMenuMyClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuMyClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuMyClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuMyClubs.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMenuMyClubs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnMenuMyClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuMyClubs.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenuMyClubs.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMenuMyClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.btnMenuMyClubs.Size = new System.Drawing.Size(220, 52);
            this.btnMenuMyClubs.Text = "   My clubs";
            this.btnMenuMyClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuMyClubs.UseVisualStyleBackColor = false;
            this.btnMenuMyClubs.Name = "btnMenuMyClubs";
            this.btnMenuMyClubs.TabIndex = 1;
            this.btnMenuMyClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuPendingClubs
            // 
            this.btnMenuPendingClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuPendingClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuPendingClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuPendingClubs.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMenuPendingClubs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnMenuPendingClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPendingClubs.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenuPendingClubs.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMenuPendingClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.btnMenuPendingClubs.Size = new System.Drawing.Size(220, 52);
            this.btnMenuPendingClubs.Text = "   Club requests";
            this.btnMenuPendingClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuPendingClubs.UseVisualStyleBackColor = false;
            this.btnMenuPendingClubs.Name = "btnMenuPendingClubs";
            this.btnMenuPendingClubs.TabIndex = 2;
            this.btnMenuPendingClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuManageClubs
            // 
            this.btnMenuManageClubs.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuManageClubs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuManageClubs.FlatAppearance.BorderSize = 0;
            this.btnMenuManageClubs.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMenuManageClubs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnMenuManageClubs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuManageClubs.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenuManageClubs.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMenuManageClubs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.btnMenuManageClubs.Size = new System.Drawing.Size(220, 52);
            this.btnMenuManageClubs.Text = "   Manage clubs";
            this.btnMenuManageClubs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuManageClubs.UseVisualStyleBackColor = false;
            this.btnMenuManageClubs.Name = "btnMenuManageClubs";
            this.btnMenuManageClubs.TabIndex = 3;
            this.btnMenuManageClubs.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnMenuClubManagers
            // 
            this.btnMenuClubManagers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuClubManagers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuClubManagers.FlatAppearance.BorderSize = 0;
            this.btnMenuClubManagers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMenuClubManagers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnMenuClubManagers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuClubManagers.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenuClubManagers.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMenuClubManagers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.btnMenuClubManagers.Size = new System.Drawing.Size(220, 52);
            this.btnMenuClubManagers.Text = "   Club managers";
            this.btnMenuClubManagers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuClubManagers.UseVisualStyleBackColor = false;
            this.btnMenuClubManagers.Name = "btnMenuClubManagers";
            this.btnMenuClubManagers.TabIndex = 4;
            this.btnMenuClubManagers.Click += new System.EventHandler(this.Menu_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 6);
            this.pnlHeader.Size = new System.Drawing.Size(1180, 70);
            this.pnlHeader.Controls.Add(this.pnlLogo);
            this.pnlHeader.Controls.Add(this.lblAppName);
            this.pnlHeader.Controls.Add(this.lblTagline);
            this.pnlHeader.Controls.Add(this.flowRight);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 3;
            // 
            // pnlLogo
            // 
            this.pnlLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlLogo.Location = new System.Drawing.Point(16, 10);
            this.pnlLogo.Size = new System.Drawing.Size(50, 50);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.TabIndex = 0;
            this.pnlLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLogo_Paint);
            this.pnlLogo.Click += new System.EventHandler(this.LogoOrName_Click);
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(76, 9);
            this.lblAppName.Text = "University Clubs";
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Click += new System.EventHandler(this.LogoOrName_Click);
            // 
            // lblTagline
            // 
            this.lblTagline.AutoSize = true;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(190, 206, 235);
            this.lblTagline.Location = new System.Drawing.Point(79, 40);
            this.lblTagline.Text = "Share  •  Discover  •  Engage";
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.TabIndex = 2;
            // 
            // flowRight
            // 
            this.flowRight.AutoSize = true;
            this.flowRight.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.flowRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowRight.Padding = new System.Windows.Forms.Padding(0, 17, 16, 0);
            this.flowRight.Size = new System.Drawing.Size(300, 70);
            this.flowRight.WrapContents = false;
            this.flowRight.Controls.Add(this.lblUser);
            this.flowRight.Controls.Add(this.btnLogout);
            this.flowRight.Name = "flowRight";
            this.flowRight.TabIndex = 3;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Margin = new System.Windows.Forms.Padding(3, 8, 16, 0);
            this.lblUser.Text = "User (Role)";
            this.lblUser.Name = "lblUser";
            this.lblUser.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 228, 240);
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 243, 250);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(100, 36);
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(1100, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "University Clubs";
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlpStrip);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.tlpStrip.ResumeLayout(false);
            this.tlpStrip.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flowRight.ResumeLayout(false);
            this.flowRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpStrip;
        private System.Windows.Forms.Panel pnlStripGreen;
        private System.Windows.Forms.Panel pnlStripTeal;
        private System.Windows.Forms.Panel pnlStripBlue;
        private System.Windows.Forms.Panel pnlStripPurple;
        private System.Windows.Forms.Panel pnlStripYellow;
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
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.FlowLayoutPanel flowRight;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLogout;
    }
}