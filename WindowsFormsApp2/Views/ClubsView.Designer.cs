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
            this.gridClubs = new System.Windows.Forms.DataGridView();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).BeginInit();
            this.pnlBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridClubs
            // 
            this.gridClubs.Name = "gridClubs";
            this.gridClubs.AllowUserToAddRows = false;
            this.gridClubs.AllowUserToDeleteRows = false;
            this.gridClubs.AllowUserToResizeRows = false;
            this.gridClubs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridClubs.BackgroundColor = System.Drawing.Color.White;
            this.gridClubs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridClubs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridClubs.EnableHeadersVisualStyles = false;
            this.gridClubs.MultiSelect = false;
            this.gridClubs.ReadOnly = true;
            this.gridClubs.RowHeadersVisible = false;
            this.gridClubs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridClubs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridClubs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridClubs_CellDoubleClick);
            // 
            // pnlBar
            // 
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
            this.pnlBar.Size = new System.Drawing.Size(900, 52);
            this.pnlBar.WrapContents = false;
            this.pnlBar.Controls.Add(this.lblSearch);
            this.pnlBar.Controls.Add(this.txtSearch);
            this.pnlBar.Controls.Add(this.cmbCategory);
            this.pnlBar.Controls.Add(this.btnSearch);
            this.pnlBar.Controls.Add(this.btnDetails);
            // 
            // lblSearch
            // 
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(6, 9, 3, 0);
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.txtSearch.Size = new System.Drawing.Size(220, 23);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // cmbCategory
            // 
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Size = new System.Drawing.Size(180, 25);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.cmbCategory.SelectionChangeCommitted += new System.EventHandler(this.cmbCategory_SelectionChangeCommitted);
            // 
            // btnSearch
            // 
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDetails
            // 
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.BackColor = System.Drawing.Color.White;
            this.btnDetails.ForeColor = System.Drawing.Color.Black;
            this.btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetails.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnDetails.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDetails.Size = new System.Drawing.Size(120, 32);
            this.btnDetails.Text = "View details";
            this.btnDetails.UseVisualStyleBackColor = false;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // ClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.gridClubs);
            this.Controls.Add(this.pnlBar);
            this.Name = "ClubsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).EndInit();
            this.pnlBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridClubs;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDetails;
    }
}
