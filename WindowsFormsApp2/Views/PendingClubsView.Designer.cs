namespace WindowsFormsApp2.Views
{
    partial class PendingClubsView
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
            this.gridPending = new System.Windows.Forms.DataGridView();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblComment = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridPending)).BeginInit();
            this.pnlBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridPending
            // 
            this.gridPending.Name = "gridPending";
            this.gridPending.AllowUserToAddRows = false;
            this.gridPending.AllowUserToDeleteRows = false;
            this.gridPending.AllowUserToResizeRows = false;
            this.gridPending.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPending.BackgroundColor = System.Drawing.Color.White;
            this.gridPending.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridPending.EnableHeadersVisualStyles = false;
            this.gridPending.MultiSelect = false;
            this.gridPending.ReadOnly = true;
            this.gridPending.RowHeadersVisible = false;
            this.gridPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPending.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // pnlBar
            // 
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
            this.pnlBar.Size = new System.Drawing.Size(900, 52);
            this.pnlBar.WrapContents = false;
            this.pnlBar.Controls.Add(this.lblComment);
            this.pnlBar.Controls.Add(this.txtComment);
            this.pnlBar.Controls.Add(this.btnApprove);
            this.pnlBar.Controls.Add(this.btnReject);
            this.pnlBar.Controls.Add(this.btnRefresh);
            // 
            // lblComment
            // 
            this.lblComment.Name = "lblComment";
            this.lblComment.AutoSize = true;
            this.lblComment.Margin = new System.Windows.Forms.Padding(4, 9, 0, 0);
            this.lblComment.Text = "Comment (required to reject):";
            // 
            // txtComment
            // 
            this.txtComment.Name = "txtComment";
            this.txtComment.MaxLength = 500;
            this.txtComment.Margin = new System.Windows.Forms.Padding(4, 6, 12, 4);
            this.txtComment.Size = new System.Drawing.Size(300, 23);
            // 
            // btnApprove
            // 
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnApprove.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnApprove.Size = new System.Drawing.Size(120, 32);
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.Name = "btnReject";
            this.btnReject.BackColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnReject.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReject.Size = new System.Drawing.Size(120, 32);
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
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
            // PendingClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.gridPending);
            this.Controls.Add(this.pnlBar);
            this.Name = "PendingClubsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridPending)).EndInit();
            this.pnlBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridPending;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRefresh;
    }
}
