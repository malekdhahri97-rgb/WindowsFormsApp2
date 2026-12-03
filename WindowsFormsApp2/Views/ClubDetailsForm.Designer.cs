namespace WindowsFormsApp2.Views
{
    partial class ClubDetailsForm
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
            this.pnlStripGreen = new System.Windows.Forms.Panel();
            this.pnlStripTeal = new System.Windows.Forms.Panel();
            this.pnlStripBlue = new System.Windows.Forms.Panel();
            this.pnlStripPurple = new System.Windows.Forms.Panel();
            this.pnlStripYellow = new System.Windows.Forms.Panel();
            this.pnlBand = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlAboutAccent = new System.Windows.Forms.Panel();
            this.lblAbout = new System.Windows.Forms.Label();
            this.pnlDescription = new System.Windows.Forms.Panel();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlBand.SuspendLayout();
            this.pnlDescription.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlStripGreen
            // 
            this.pnlStripGreen.BackColor = System.Drawing.Color.FromArgb(58, 160, 116);
            this.pnlStripGreen.Location = new System.Drawing.Point(0, 0);
            this.pnlStripGreen.Size = new System.Drawing.Size(144, 7);
            this.pnlStripGreen.Name = "pnlStripGreen";
            this.pnlStripGreen.TabIndex = 0;
            // 
            // pnlStripTeal
            // 
            this.pnlStripTeal.BackColor = System.Drawing.Color.FromArgb(27, 163, 155);
            this.pnlStripTeal.Location = new System.Drawing.Point(144, 0);
            this.pnlStripTeal.Size = new System.Drawing.Size(144, 7);
            this.pnlStripTeal.Name = "pnlStripTeal";
            this.pnlStripTeal.TabIndex = 1;
            // 
            // pnlStripBlue
            // 
            this.pnlStripBlue.BackColor = System.Drawing.Color.FromArgb(47, 111, 228);
            this.pnlStripBlue.Location = new System.Drawing.Point(288, 0);
            this.pnlStripBlue.Size = new System.Drawing.Size(144, 7);
            this.pnlStripBlue.Name = "pnlStripBlue";
            this.pnlStripBlue.TabIndex = 2;
            // 
            // pnlStripPurple
            // 
            this.pnlStripPurple.BackColor = System.Drawing.Color.FromArgb(117, 80, 200);
            this.pnlStripPurple.Location = new System.Drawing.Point(432, 0);
            this.pnlStripPurple.Size = new System.Drawing.Size(144, 7);
            this.pnlStripPurple.Name = "pnlStripPurple";
            this.pnlStripPurple.TabIndex = 3;
            // 
            // pnlStripYellow
            // 
            this.pnlStripYellow.BackColor = System.Drawing.Color.FromArgb(246, 170, 28);
            this.pnlStripYellow.Location = new System.Drawing.Point(576, 0);
            this.pnlStripYellow.Size = new System.Drawing.Size(144, 7);
            this.pnlStripYellow.Name = "pnlStripYellow";
            this.pnlStripYellow.TabIndex = 4;
            // 
            // pnlBand
            // 
            this.pnlBand.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.pnlBand.Location = new System.Drawing.Point(0, 7);
            this.pnlBand.Size = new System.Drawing.Size(720, 120);
            this.pnlBand.Controls.Add(this.lblName);
            this.pnlBand.Controls.Add(this.lblInfo);
            this.pnlBand.Controls.Add(this.picLogo);
            this.pnlBand.Name = "pnlBand";
            this.pnlBand.TabIndex = 5;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 21F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(26, 24);
            this.lblName.Text = "Club name";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 0;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(190, 206, 235);
            this.lblInfo.Location = new System.Drawing.Point(29, 72);
            this.lblInfo.Text = "Category | Manager | Members";
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.picLogo.Location = new System.Drawing.Point(596, 12);
            this.picLogo.Size = new System.Drawing.Size(96, 96);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Name = "picLogo";
            this.picLogo.TabIndex = 2;
            // 
            // pnlAboutAccent
            // 
            this.pnlAboutAccent.BackColor = System.Drawing.Color.FromArgb(58, 160, 116);
            this.pnlAboutAccent.Location = new System.Drawing.Point(28, 150);
            this.pnlAboutAccent.Size = new System.Drawing.Size(4, 20);
            this.pnlAboutAccent.Name = "pnlAboutAccent";
            this.pnlAboutAccent.TabIndex = 6;
            // 
            // lblAbout
            // 
            this.lblAbout.AutoSize = true;
            this.lblAbout.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblAbout.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblAbout.Location = new System.Drawing.Point(40, 149);
            this.lblAbout.Text = "About this club";
            this.lblAbout.Name = "lblAbout";
            this.lblAbout.TabIndex = 7;
            // 
            // pnlDescription
            // 
            this.pnlDescription.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlDescription.Location = new System.Drawing.Point(28, 180);
            this.pnlDescription.Size = new System.Drawing.Size(664, 206);
            this.pnlDescription.Controls.Add(this.txtDescription);
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.TabIndex = 8;
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtDescription.Location = new System.Drawing.Point(16, 14);
            this.txtDescription.Multiline = true;
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(632, 180);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(18, 40, 78);
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 111, 228);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(572, 402);
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 9;
            // 
            // ClubDetailsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(720, 458);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Club";
            this.Controls.Add(this.pnlStripGreen);
            this.Controls.Add(this.pnlStripTeal);
            this.Controls.Add(this.pnlStripBlue);
            this.Controls.Add(this.pnlStripPurple);
            this.Controls.Add(this.pnlStripYellow);
            this.Controls.Add(this.pnlBand);
            this.Controls.Add(this.pnlAboutAccent);
            this.Controls.Add(this.lblAbout);
            this.Controls.Add(this.pnlDescription);
            this.Controls.Add(this.btnClose);
            this.Name = "ClubDetailsForm";
            this.Load += new System.EventHandler(this.ClubDetailsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBand.ResumeLayout(false);
            this.pnlBand.PerformLayout();
            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlStripGreen;
        private System.Windows.Forms.Panel pnlStripTeal;
        private System.Windows.Forms.Panel pnlStripBlue;
        private System.Windows.Forms.Panel pnlStripPurple;
        private System.Windows.Forms.Panel pnlStripYellow;
        private System.Windows.Forms.Panel pnlBand;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlAboutAccent;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnClose;
    }
}