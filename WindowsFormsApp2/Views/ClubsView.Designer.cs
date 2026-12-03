namespace WindowsFormsApp2.Views
{
    partial class ClubsView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlPageHeader = new System.Windows.Forms.Panel();
            this.pnlPageAccent = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.pnlBarHost = new System.Windows.Forms.Panel();
            this.pnlBarBorder = new System.Windows.Forms.Panel();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearchBox = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.pnlGridHost = new System.Windows.Forms.Panel();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.gridClubs = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).BeginInit();
            this.pnlPageHeader.SuspendLayout();
            this.pnlBarHost.SuspendLayout();
            this.pnlBarBorder.SuspendLayout();
            this.pnlBar.SuspendLayout();
            this.pnlSearchBox.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            this.pnlGridBorder.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPageHeader
            // 
            this.pnlPageHeader.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlPageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPageHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlPageHeader.Size = new System.Drawing.Size(900, 88);
            this.pnlPageHeader.Controls.Add(this.pnlPageAccent);
            this.pnlPageHeader.Controls.Add(this.lblPageTitle);
            this.pnlPageHeader.Controls.Add(this.lblPageSubtitle);
            this.pnlPageHeader.Name = "pnlPageHeader";
            this.pnlPageHeader.TabIndex = 0;
            // 
            // pnlPageAccent
            // 
            this.pnlPageAccent.BackColor = System.Drawing.Color.FromArgb(58, 160, 116);
            this.pnlPageAccent.Location = new System.Drawing.Point(24, 20);
            this.pnlPageAccent.Size = new System.Drawing.Size(5, 50);
            this.pnlPageAccent.Name = "pnlPageAccent";
            this.pnlPageAccent.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.lblPageTitle.Location = new System.Drawing.Point(40, 14);
            this.lblPageTitle.Text = "Discover clubs";
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.TabIndex = 1;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPageSubtitle.Location = new System.Drawing.Point(42, 52);
            this.lblPageSubtitle.Text = "Search, explore and join the clubs of your university";
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.TabIndex = 2;
            // 
            // pnlBarHost
            // 
            this.pnlBarHost.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlBarHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarHost.Location = new System.Drawing.Point(0, 88);
            this.pnlBarHost.Padding = new System.Windows.Forms.Padding(24, 0, 24, 16);
            this.pnlBarHost.Size = new System.Drawing.Size(900, 80);
            this.pnlBarHost.Controls.Add(this.pnlBarBorder);
            this.pnlBarHost.Name = "pnlBarHost";
            this.pnlBarHost.TabIndex = 1;
            // 
            // pnlBarBorder
            // 
            this.pnlBarBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlBarBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlBarBorder.Size = new System.Drawing.Size(852, 64);
            this.pnlBarBorder.Controls.Add(this.pnlBar);
            this.pnlBarBorder.Name = "pnlBarBorder";
            this.pnlBarBorder.TabIndex = 0;
            // 
            // pnlBar
            // 
            this.pnlBar.BackColor = System.Drawing.Color.White;
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBar.Padding = new System.Windows.Forms.Padding(14, 12, 8, 0);
            this.pnlBar.Size = new System.Drawing.Size(850, 62);
            this.pnlBar.WrapContents = false;
            this.pnlBar.Controls.Add(this.lblSearch);
            this.pnlBar.Controls.Add(this.pnlSearchBox);
            this.pnlBar.Controls.Add(this.cmbCategory);
            this.pnlBar.Controls.Add(this.btnSearch);
            this.pnlBar.Controls.Add(this.btnDetails);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
            this.lblSearch.Text = "Search:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            // 
            // pnlSearchBox
            // 
            this.pnlSearchBox.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlSearchBox.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlSearchBox.Size = new System.Drawing.Size(270, 38);
            this.pnlSearchBox.Controls.Add(this.txtSearch);
            this.pnlSearchBox.Name = "pnlSearchBox";
            this.pnlSearchBox.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSearch.Location = new System.Drawing.Point(12, 9);
            this.txtSearch.Size = new System.Drawing.Size(246, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 0;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(0, 5, 14, 0);
            this.cmbCategory.Size = new System.Drawing.Size(210, 28);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.TabIndex = 2;
            this.cmbCategory.SelectionChangeCommitted += new System.EventHandler(this.cmbCategory_SelectionChangeCommitted);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(18, 40, 78);
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 111, 228);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSearch.Size = new System.Drawing.Size(100, 38);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDetails
            // 
            this.btnDetails.BackColor = System.Drawing.Color.White;
            this.btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnDetails.FlatAppearance.BorderSize = 1;
            this.btnDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 228, 240);
            this.btnDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 243, 250);
            this.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnDetails.ForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnDetails.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnDetails.Size = new System.Drawing.Size(130, 38);
            this.btnDetails.Text = "View details";
            this.btnDetails.UseVisualStyleBackColor = false;
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.TabIndex = 4;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // pnlGridHost
            // 
            this.pnlGridHost.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridHost.Location = new System.Drawing.Point(0, 168);
            this.pnlGridHost.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.pnlGridHost.Size = new System.Drawing.Size(900, 432);
            this.pnlGridHost.Controls.Add(this.pnlGridBorder);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.TabIndex = 2;
            // 
            // pnlGridBorder
            // 
            this.pnlGridBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlGridBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridBorder.Size = new System.Drawing.Size(852, 408);
            this.pnlGridBorder.Controls.Add(this.gridClubs);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.TabIndex = 0;
            // 
            // gridClubs
            // 
            this.gridClubs.AllowUserToAddRows = false;
            this.gridClubs.AllowUserToDeleteRows = false;
            this.gridClubs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gridClubs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridClubs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridClubs.BackgroundColor = System.Drawing.Color.White;
            this.gridClubs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridClubs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridClubs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridClubs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridClubs.ColumnHeadersHeight = 42;
            this.gridClubs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(214, 228, 246);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridClubs.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridClubs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridClubs.EnableHeadersVisualStyles = false;
            this.gridClubs.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.gridClubs.MultiSelect = false;
            this.gridClubs.ReadOnly = true;
            this.gridClubs.RowHeadersVisible = false;
            this.gridClubs.RowHeadersWidth = 51;
            this.gridClubs.RowTemplate.Height = 38;
            this.gridClubs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridClubs.Size = new System.Drawing.Size(850, 406);
            this.gridClubs.Name = "gridClubs";
            this.gridClubs.TabIndex = 0;
            this.gridClubs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridClubs_CellDoubleClick);
            // 
            // ClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.pnlGridHost);
            this.Controls.Add(this.pnlBarHost);
            this.Controls.Add(this.pnlPageHeader);
            this.Name = "ClubsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).EndInit();
            this.pnlPageHeader.ResumeLayout(false);
            this.pnlPageHeader.PerformLayout();
            this.pnlBarHost.ResumeLayout(false);
            this.pnlBarHost.PerformLayout();
            this.pnlBarBorder.ResumeLayout(false);
            this.pnlBarBorder.PerformLayout();
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            this.pnlSearchBox.ResumeLayout(false);
            this.pnlSearchBox.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            this.pnlGridHost.PerformLayout();
            this.pnlGridBorder.ResumeLayout(false);
            this.pnlGridBorder.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlPageHeader;
        private System.Windows.Forms.Panel pnlPageAccent;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Panel pnlBarHost;
        private System.Windows.Forms.Panel pnlBarBorder;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlSearchBox;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Panel pnlGridHost;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView gridClubs;
    }
}