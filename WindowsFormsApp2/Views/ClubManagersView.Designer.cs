namespace WindowsFormsApp2.Views
{
    partial class ClubManagersView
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
            this.lblManager = new System.Windows.Forms.Label();
            this.cmbManager = new System.Windows.Forms.ComboBox();
            this.btnAssign = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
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
            this.pnlBar.Controls.Add(this.lblManager);
            this.pnlBar.Controls.Add(this.cmbManager);
            this.pnlBar.Controls.Add(this.btnAssign);
            this.pnlBar.Controls.Add(this.btnRemove);
            this.pnlBar.Controls.Add(this.btnRefresh);
            // 
            // lblManager
            // 
            this.lblManager.Name = "lblManager";
            this.lblManager.AutoSize = true;
            this.lblManager.Margin = new System.Windows.Forms.Padding(4, 9, 0, 0);
            this.lblManager.Text = "Manager:";
            // 
            // cmbManager
            // 
            this.cmbManager.Name = "cmbManager";
            this.cmbManager.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManager.Margin = new System.Windows.Forms.Padding(4, 6, 12, 4);
            this.cmbManager.Size = new System.Drawing.Size(240, 25);
            // 
            // btnAssign
            // 
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAssign.ForeColor = System.Drawing.Color.White;
            this.btnAssign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAssign.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAssign.Size = new System.Drawing.Size(130, 32);
            this.btnAssign.Text = "Assign to club";
            this.btnAssign.UseVisualStyleBackColor = false;
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRemove.Size = new System.Drawing.Size(140, 32);
            this.btnRemove.Text = "Remove manager";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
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
            // ClubManagersView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.gridClubs);
            this.Controls.Add(this.pnlBar);
            this.Name = "ClubManagersView";
            ((System.ComponentModel.ISupportInitialize)(this.gridClubs)).EndInit();
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridClubs;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.ComboBox cmbManager;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnRefresh;
    }
}
