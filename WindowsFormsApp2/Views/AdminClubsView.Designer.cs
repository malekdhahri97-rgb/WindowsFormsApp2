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
            this.gridClubs = new System.Windows.Forms.DataGridView();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSuspend = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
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
            // 
            // pnlBar
            // 
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
            this.pnlBar.Size = new System.Drawing.Size(900, 52);
            this.pnlBar.WrapContents = false;
            this.pnlBar.Controls.Add(this.btnEdit);
            this.pnlBar.Controls.Add(this.btnSuspend);
            this.pnlBar.Controls.Add(this.btnDelete);
            this.pnlBar.Controls.Add(this.btnRefresh);
            // 
            // btnEdit
            // 
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Size = new System.Drawing.Size(130, 32);
            this.btnEdit.Text = "Edit selected";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSuspend
            // 
            this.btnSuspend.Name = "btnSuspend";
            this.btnSuspend.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnSuspend.ForeColor = System.Drawing.Color.White;
            this.btnSuspend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuspend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnSuspend.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSuspend.Size = new System.Drawing.Size(160, 32);
            this.btnSuspend.Text = "Suspend / Reactivate";
            this.btnSuspend.UseVisualStyleBackColor = false;
            this.btnSuspend.Click += new System.EventHandler(this.btnSuspend_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // AdminClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.gridClubs);
            this.Controls.Add(this.pnlBar);
            this.Name = "AdminClubsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).EndInit();
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridClubs;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSuspend;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
    }
}
