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
            this.lblComment = new System.Windows.Forms.Label();
            this.pnlCommentBox = new System.Windows.Forms.Panel();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlGridHost = new System.Windows.Forms.Panel();
            this.pnlGridBorder = new System.Windows.Forms.Panel();
            this.gridPending = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridPending)).BeginInit();
            this.pnlPageHeader.SuspendLayout();
            this.pnlBarHost.SuspendLayout();
            this.pnlBarBorder.SuspendLayout();
            this.pnlBar.SuspendLayout();
            this.pnlCommentBox.SuspendLayout();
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
            this.lblPageTitle.Text = "Club requests";
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.TabIndex = 1;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPageSubtitle.Location = new System.Drawing.Point(42, 52);
            this.lblPageSubtitle.Text = "Review the new clubs, then approve or reject them";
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
            this.pnlBar.Controls.Add(this.lblComment);
            this.pnlBar.Controls.Add(this.pnlCommentBox);
            this.pnlBar.Controls.Add(this.btnApprove);
            this.pnlBar.Controls.Add(this.btnReject);
            this.pnlBar.Controls.Add(this.btnRefresh);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.TabIndex = 0;
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblComment.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblComment.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
            this.lblComment.Text = "Comment (required to reject):";
            this.lblComment.Name = "lblComment";
            this.lblComment.TabIndex = 0;
            // 
            // pnlCommentBox
            // 
            this.pnlCommentBox.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlCommentBox.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCommentBox.Size = new System.Drawing.Size(250, 38);
            this.pnlCommentBox.Controls.Add(this.txtComment);
            this.pnlCommentBox.Name = "pnlCommentBox";
            this.pnlCommentBox.TabIndex = 1;
            // 
            // txtComment
            // 
            this.txtComment.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtComment.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtComment.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtComment.Location = new System.Drawing.Point(12, 9);
            this.txtComment.Size = new System.Drawing.Size(226, 20);
            this.txtComment.MaxLength = 500;
            this.txtComment.Name = "txtComment";
            this.txtComment.TabIndex = 0;
            // 
            // btnApprove
            // 
            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(58, 160, 116);
            this.btnApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApprove.FlatAppearance.BorderSize = 0;
            this.btnApprove.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(38, 115, 82);
            this.btnApprove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(46, 138, 98);
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnApprove.Size = new System.Drawing.Size(110, 38);
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.TabIndex = 2;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.White;
            this.btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReject.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnReject.FlatAppearance.BorderSize = 1;
            this.btnReject.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(252, 214, 214);
            this.btnReject.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(254, 235, 235);
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnReject.ForeColor = System.Drawing.Color.FromArgb(200, 45, 45);
            this.btnReject.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReject.Size = new System.Drawing.Size(100, 38);
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Name = "btnReject";
            this.btnReject.TabIndex = 3;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 228, 240);
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(238, 243, 250);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnRefresh.Size = new System.Drawing.Size(100, 38);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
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
            this.pnlGridBorder.Controls.Add(this.gridPending);
            this.pnlGridBorder.Name = "pnlGridBorder";
            this.pnlGridBorder.TabIndex = 0;
            // 
            // gridPending
            // 
            this.gridPending.AllowUserToAddRows = false;
            this.gridPending.AllowUserToDeleteRows = false;
            this.gridPending.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gridPending.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridPending.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPending.BackgroundColor = System.Drawing.Color.White;
            this.gridPending.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridPending.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridPending.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(27, 58, 111);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridPending.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridPending.ColumnHeadersHeight = 42;
            this.gridPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(214, 228, 246);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(27, 58, 111);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridPending.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPending.EnableHeadersVisualStyles = false;
            this.gridPending.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.gridPending.MultiSelect = false;
            this.gridPending.ReadOnly = true;
            this.gridPending.RowHeadersVisible = false;
            this.gridPending.RowHeadersWidth = 51;
            this.gridPending.RowTemplate.Height = 38;
            this.gridPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPending.Size = new System.Drawing.Size(850, 406);
            this.gridPending.Name = "gridPending";
            this.gridPending.TabIndex = 0;
            // 
            // PendingClubsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Size = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.pnlGridHost);
            this.Controls.Add(this.pnlBarHost);
            this.Controls.Add(this.pnlPageHeader);
            this.Name = "PendingClubsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridPending)).EndInit();
            this.pnlPageHeader.ResumeLayout(false);
            this.pnlPageHeader.PerformLayout();
            this.pnlBarHost.ResumeLayout(false);
            this.pnlBarHost.PerformLayout();
            this.pnlBarBorder.ResumeLayout(false);
            this.pnlBarBorder.PerformLayout();
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            this.pnlCommentBox.ResumeLayout(false);
            this.pnlCommentBox.PerformLayout();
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
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.Panel pnlCommentBox;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlGridHost;
        private System.Windows.Forms.Panel pnlGridBorder;
        private System.Windows.Forms.DataGridView gridPending;
    }
}