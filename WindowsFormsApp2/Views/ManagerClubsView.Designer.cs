namespace WindowsFormsApp2.Views
{
    partial class ManagerClubsView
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
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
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
            this.pnlBar.Controls.Add(this.btnNew);
            this.pnlBar.Controls.Add(this.btnEdit);
            this.pnlBar.Controls.Add(this.btnRefresh);
            this.pnlBar.Controls.Add(this.lblHint);
            // 
            // btnNew
            // 
            this.btnNew.Name = "btnNew";
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNew.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNew.Size = new System.Drawing.Size(120, 32);
            this.btnNew.Text = "New club";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.BackColor = System.Drawing.Color.White;
            this.btnEdit.ForeColor = System.Drawing.Color.Black;
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Size = new System.Drawing.Size(130, 32);
            this.btnEdit.Text = "Edit selected";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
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
            // lblHint
            // 
            this.lblHint.Name = "lblHint";
            this.lblHint.AutoSize = true;
            this.lblHint.Margin = new System.Windows.Forms.Padding(6, 9, 3, 0);
            this.lblHint.Text = "A new club is visible to students after the approval of the administrator";
            // 
            // ManagerClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.gridClubs);
            this.Controls.Add(this.pnlBar);
            this.Name = "ManagerClubsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).EndInit();
            this.pnlBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridClubs;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblHint;
    }
}
