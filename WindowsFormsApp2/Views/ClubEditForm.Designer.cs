namespace WindowsFormsApp2.Views
{
    partial class ClubEditForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlName = new System.Windows.Forms.Panel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new System.Windows.Forms.Panel();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlDescription = new System.Windows.Forms.Panel();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlLogoPath = new System.Windows.Forms.Panel();
            this.txtLogo = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlBand.SuspendLayout();
            this.pnlName.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.pnlDescription.SuspendLayout();
            this.pnlLogoPath.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlStripGreen
            // 
            this.pnlStripGreen.BackColor = System.Drawing.Color.FromArgb(58, 160, 116);
            this.pnlStripGreen.Location = new System.Drawing.Point(0, 0);
            this.pnlStripGreen.Size = new System.Drawing.Size(112, 7);
            this.pnlStripGreen.Name = "pnlStripGreen";
            this.pnlStripGreen.TabIndex = 0;
            // 
            // pnlStripTeal
            // 
            this.pnlStripTeal.BackColor = System.Drawing.Color.FromArgb(27, 163, 155);
            this.pnlStripTeal.Location = new System.Drawing.Point(112, 0);
            this.pnlStripTeal.Size = new System.Drawing.Size(112, 7);
            this.pnlStripTeal.Name = "pnlStripTeal";
            this.pnlStripTeal.TabIndex = 1;
            // 
            // pnlStripBlue
            // 
            this.pnlStripBlue.BackColor = System.Drawing.Color.FromArgb(47, 111, 228);
            this.pnlStripBlue.Location = new System.Drawing.Point(224, 0);
            this.pnlStripBlue.Size = new System.Drawing.Size(112, 7);
            this.pnlStripBlue.Name = "pnlStripBlue";
            this.pnlStripBlue.TabIndex = 2;
            // 
            // pnlStripPurple
            // 
            this.pnlStripPurple.BackColor = System.Drawing.Color.FromArgb(117, 80, 200);
            this.pnlStripPurple.Location = new System.Drawing.Point(336, 0);
            this.pnlStripPurple.Size = new System.Drawing.Size(112, 7);
            this.pnlStripPurple.Name = "pnlStripPurple";
            this.pnlStripPurple.TabIndex = 3;
            // 
            // pnlStripYellow
            // 
            this.pnlStripYellow.BackColor = System.Drawing.Color.FromArgb(246, 170, 28);
            this.pnlStripYellow.Location = new System.Drawing.Point(448, 0);
            this.pnlStripYellow.Size = new System.Drawing.Size(112, 7);
            this.pnlStripYellow.Name = "pnlStripYellow";
            this.pnlStripYellow.TabIndex = 4;
            // 
            // pnlBand
            // 
            this.pnlBand.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.pnlBand.Location = new System.Drawing.Point(0, 7);
            this.pnlBand.Size = new System.Drawing.Size(560, 88);
            this.pnlBand.Controls.Add(this.lblHeader);
            this.pnlBand.Controls.Add(this.lblHeaderSub);
            this.pnlBand.Name = "pnlBand";
            this.pnlBand.TabIndex = 5;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 19F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(24, 14);
            this.lblHeader.Text = "Club information";
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 0;
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(190, 206, 235);
            this.lblHeaderSub.Location = new System.Drawing.Point(27, 54);
            this.lblHeaderSub.Text = "Fill in the information of the club";
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblName.Location = new System.Drawing.Point(28, 112);
            this.lblName.Text = "Name";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 6;
            // 
            // pnlName
            // 
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlName.Location = new System.Drawing.Point(28, 133);
            this.pnlName.Size = new System.Drawing.Size(504, 40);
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.Name = "pnlName";
            this.pnlName.TabIndex = 7;
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtName.Location = new System.Drawing.Point(14, 9);
            this.txtName.Size = new System.Drawing.Size(476, 20);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 0;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCategory.Location = new System.Drawing.Point(28, 185);
            this.lblCategory.Text = "Category";
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.TabIndex = 8;
            // 
            // pnlCategory
            // 
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlCategory.Location = new System.Drawing.Point(28, 206);
            this.pnlCategory.Size = new System.Drawing.Size(504, 40);
            this.pnlCategory.Controls.Add(this.cmbCategory);
            this.pnlCategory.Name = "pnlCategory";
            this.pnlCategory.TabIndex = 9;
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(6, 5);
            this.cmbCategory.Size = new System.Drawing.Size(492, 30);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDescription.Location = new System.Drawing.Point(28, 258);
            this.lblDescription.Text = "Description";
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 10;
            // 
            // pnlDescription
            // 
            this.pnlDescription.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlDescription.Location = new System.Drawing.Point(28, 279);
            this.pnlDescription.Size = new System.Drawing.Size(504, 100);
            this.pnlDescription.Controls.Add(this.txtDescription);
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.TabIndex = 11;
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Location = new System.Drawing.Point(14, 10);
            this.txtDescription.Size = new System.Drawing.Size(476, 82);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLogo.Location = new System.Drawing.Point(28, 391);
            this.lblLogo.Text = "Logo";
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.TabIndex = 12;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.picLogo.Location = new System.Drawing.Point(28, 413);
            this.picLogo.Size = new System.Drawing.Size(96, 96);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Name = "picLogo";
            this.picLogo.TabIndex = 13;
            // 
            // pnlLogoPath
            // 
            this.pnlLogoPath.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlLogoPath.Location = new System.Drawing.Point(138, 413);
            this.pnlLogoPath.Size = new System.Drawing.Size(394, 40);
            this.pnlLogoPath.Controls.Add(this.txtLogo);
            this.pnlLogoPath.Name = "pnlLogoPath";
            this.pnlLogoPath.TabIndex = 14;
            // 
            // txtLogo
            // 
            this.txtLogo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtLogo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLogo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtLogo.Location = new System.Drawing.Point(14, 9);
            this.txtLogo.Size = new System.Drawing.Size(366, 20);
            this.txtLogo.ReadOnly = true;
            this.txtLogo.TabStop = false;
            this.txtLogo.Name = "txtLogo";
            this.txtLogo.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.White;
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnBrowse.FlatAppearance.BorderSize = 1;
            this.btnBrowse.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 228, 240);
            this.btnBrowse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 243, 250);
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnBrowse.Location = new System.Drawing.Point(138, 465);
            this.btnBrowse.Size = new System.Drawing.Size(130, 38);
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.TabIndex = 15;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(18, 40, 78);
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 111, 228);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(282, 528);
            this.btnSave.Size = new System.Drawing.Size(120, 42);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 16;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 228, 240);
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 243, 250);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnCancel.Location = new System.Drawing.Point(412, 528);
            this.btnCancel.Size = new System.Drawing.Size(120, 42);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 17;
            // 
            // ClubEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 586);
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
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pnlName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.pnlCategory);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlDescription);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.pnlLogoPath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "ClubEditForm";
            this.Load += new System.EventHandler(this.ClubEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBand.ResumeLayout(false);
            this.pnlBand.PerformLayout();
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();
            this.pnlLogoPath.ResumeLayout(false);
            this.pnlLogoPath.PerformLayout();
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
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel pnlName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Panel pnlCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlLogoPath;
        private System.Windows.Forms.TextBox txtLogo;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}