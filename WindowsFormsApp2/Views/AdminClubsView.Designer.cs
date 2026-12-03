namespace WindowsFormsApp2.Views
{
    partial class AdminClubsView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlPageHeader = new System.Windows.Forms.Panel();
            this.pnlPageAccent = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.pnlBarHost = new System.Windows.Forms.Panel();
            this.pnlBarBorder = new System.Windows.Forms.Panel();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSuspend = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlGridHost = new System.Windows.Forms.Panel();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.gridClubs = new System.Windows.Forms.DataGridView();
            this.pnlPageHeader.SuspendLayout();
            this.pnlBarHost.SuspendLayout();
            this.pnlBarBorder.SuspendLayout();
            this.pnlBar.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            this.pnlGridBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPageHeader
            // 
            this.pnlPageHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.pnlPageHeader.Controls.Add(this.pnlPageAccent);
            this.pnlPageHeader.Controls.Add(this.lblPageTitle);
            this.pnlPageHeader.Controls.Add(this.lblPageSubtitle);
            this.pnlPageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPageHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlPageHeader.Name = "pnlPageHeader";
            this.pnlPageHeader.Size = new System.Drawing.Size(900, 88);
            this.pnlPageHeader.TabIndex = 0;
            // 
            // pnlPageAccent
            // 
            this.pnlPageAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(160)))), ((int)(((byte)(116)))));
            this.pnlPageAccent.Location = new System.Drawing.Point(24, 14);
            this.pnlPageAccent.Name = "pnlPageAccent";
            this.pnlPageAccent.Size = new System.Drawing.Size(5, 50);
            this.pnlPageAccent.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            this.lblPageTitle.Location = new System.Drawing.Point(40, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(234, 46);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "Manage clubs";
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(44, 60);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(341, 23);
            this.lblPageSubtitle.TabIndex = 2;
            this.lblPageSubtitle.Text = "Edit, suspend, reactivate or delete the clubs";
            // 
            // pnlBarHost
            // 
            this.pnlBarHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.pnlBarHost.Controls.Add(this.pnlBarBorder);
            this.pnlBarHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarHost.Location = new System.Drawing.Point(0, 88);
            this.pnlBarHost.Name = "pnlBarHost";
            this.pnlBarHost.Padding = new System.Windows.Forms.Padding(24, 0, 24, 16);
            this.pnlBarHost.Size = new System.Drawing.Size(900, 80);
            this.pnlBarHost.TabIndex = 1;
            // 
            // pnlBarBorder
            // 
            this.pnlBarBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlBarBorder.Controls.Add(this.pnlBar);
            this.pnlBarBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarBorder.Location = new System.Drawing.Point(24, 0);
            this.pnlBarBorder.Name = "pnlBarBorder";
            this.pnlBarBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlBarBorder.Size = new System.Drawing.Size(852, 64);
            this.pnlBarBorder.TabIndex = 0;
            // 
            // pnlBar
            // 
            this.pnlBar.BackColor = System.Drawing.Color.White;
            this.pnlBar.Controls.Add(this.btnEdit);
            this.pnlBar.Controls.Add(this.btnSuspend);
            this.pnlBar.Controls.Add(this.btnDelete);
            this.pnlBar.Controls.Add(this.btnRefresh);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBar.Location = new System.Drawing.Point(1, 1);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Padding = new System.Windows.Forms.Padding(14, 12, 8, 0);
            this.pnlBar.Size = new System.Drawing.Size(850, 62);
            this.pnlBar.TabIndex = 0;
            this.pnlBar.WrapContents = false;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(40)))), ((int)(((byte)(78)))));
            this.btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(228)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(14, 12);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(140, 38);
            this.btnEdit.TabIndex = 0;
            this.btnEdit.Text = "Edit selected";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSuspend
            // 
            this.btnSuspend.BackColor = System.Drawing.Color.White;
            this.btnSuspend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuspend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnSuspend.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(230)))), ((int)(((byte)(200)))));
            this.btnSuspend.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(229)))));
            this.btnSuspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuspend.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSuspend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnSuspend.Location = new System.Drawing.Point(164, 12);
            this.btnSuspend.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSuspend.Name = "btnSuspend";
            this.btnSuspend.Size = new System.Drawing.Size(190, 38);
            this.btnSuspend.TabIndex = 1;
            this.btnSuspend.Text = "Suspend / Reactivate";
            this.btnSuspend.UseVisualStyleBackColor = false;
            this.btnSuspend.Click += new System.EventHandler(this.btnSuspend_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(214)))), ((int)(((byte)(214)))));
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnDelete.Location = new System.Drawing.Point(364, 12);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 38);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(240)))));
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            this.btnRefresh.Location = new System.Drawing.Point(484, 12);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlGridHost
            // 
            this.pnlGridHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.pnlGridHost.Controls.Add(this.pnlGridBorder);
            this.pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridHost.Location = new System.Drawing.Point(0, 168);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.pnlGridHost.Size = new System.Drawing.Size(900, 432);
            this.pnlGridHost.TabIndex = 2;
            // 
            // pnlGridBorder
            // 
            this.pnlGridBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlGridBorder.Controls.Add(this.gridClubs);
            this.pnlGridBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridBorder.Location = new System.Drawing.Point(24, 0);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridBorder.Size = new System.Drawing.Size(852, 408);
            this.pnlGridBorder.TabIndex = 0;
            // 
            // gridClubs
            // 
            this.gridClubs.AllowUserToAddRows = false;
            this.gridClubs.AllowUserToDeleteRows = false;
            this.gridClubs.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.gridClubs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.gridClubs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridClubs.BackgroundColor = System.Drawing.Color.White;
            this.gridClubs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridClubs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridClubs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridClubs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.gridClubs.ColumnHeadersHeight = 42;
            this.gridClubs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(228)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(58)))), ((int)(((byte)(111)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridClubs.DefaultCellStyle = dataGridViewCellStyle6;
            this.gridClubs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridClubs.EnableHeadersVisualStyles = false;
            this.gridClubs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.gridClubs.Location = new System.Drawing.Point(1, 1);
            this.gridClubs.MultiSelect = false;
            this.gridClubs.Name = "gridClubs";
            this.gridClubs.ReadOnly = true;
            this.gridClubs.RowHeadersVisible = false;
            this.gridClubs.RowHeadersWidth = 51;
            this.gridClubs.RowTemplate.Height = 38;
            this.gridClubs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridClubs.Size = new System.Drawing.Size(850, 406);
            this.gridClubs.TabIndex = 0;
            // 
            // AdminClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.Controls.Add(this.pnlGridHost);
            this.Controls.Add(this.pnlBarHost);
            this.Controls.Add(this.pnlPageHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "AdminClubsView";
            this.Size = new System.Drawing.Size(900, 600);
            this.pnlPageHeader.ResumeLayout(false);
            this.pnlPageHeader.PerformLayout();
            this.pnlBarHost.ResumeLayout(false);
            this.pnlBarBorder.ResumeLayout(false);
            this.pnlBar.ResumeLayout(false);
            this.pnlGridHost.ResumeLayout(false);
            this.pnlGridBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPageHeader;
        private System.Windows.Forms.Panel pnlPageAccent;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Panel pnlBarHost;
        private System.Windows.Forms.Panel pnlBarBorder;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSuspend;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlGridHost;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView gridClubs;
    }
}