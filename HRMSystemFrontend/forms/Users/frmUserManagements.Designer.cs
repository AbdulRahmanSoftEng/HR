namespace HRMSystemFrontend.forms.Users
{
    partial class frmUserManagements
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvUsers = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            showInfoToolStripMenuItem = new ToolStripMenuItem();
            updateInfoToolStripMenuItem = new ToolStripMenuItem();
            deleteUserToolStripMenuItem = new ToolStripMenuItem();
            sendSMSToolStripMenuItem = new ToolStripMenuItem();
            sennEMAILToolStripMenuItem = new ToolStripMenuItem();
            addUserToolStripMenuItem = new ToolStripMenuItem();
            lblCount = new Label();
            btnAddNew = new Button();
            cbFilter = new ComboBox();
            txtSearch = new TextBox();
            btnNext = new Button();
            btnPrevious = new Button();
            cbSizePages = new ComboBox();
            cbPages = new ComboBox();
            lblTotalPages = new Label();
            lblPageNumber = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.ContextMenuStrip = contextMenuStrip1;
            dgvUsers.Location = new Point(12, 408);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RightToLeft = RightToLeft.No;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(1480, 400);
            dgvUsers.TabIndex = 2;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { showInfoToolStripMenuItem, updateInfoToolStripMenuItem, deleteUserToolStripMenuItem, sendSMSToolStripMenuItem, sennEMAILToolStripMenuItem, addUserToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(211, 176);
            // 
            // showInfoToolStripMenuItem
            // 
            showInfoToolStripMenuItem.Name = "showInfoToolStripMenuItem";
            showInfoToolStripMenuItem.Size = new Size(210, 24);
            showInfoToolStripMenuItem.Text = "Show User Info";
            showInfoToolStripMenuItem.Click += showInfoToolStripMenuItem_Click;
            // 
            // updateInfoToolStripMenuItem
            // 
            updateInfoToolStripMenuItem.Name = "updateInfoToolStripMenuItem";
            updateInfoToolStripMenuItem.Size = new Size(210, 24);
            updateInfoToolStripMenuItem.Text = "Update User";
            updateInfoToolStripMenuItem.Click += updateInfoToolStripMenuItem_Click;
            // 
            // deleteUserToolStripMenuItem
            // 
            deleteUserToolStripMenuItem.Name = "deleteUserToolStripMenuItem";
            deleteUserToolStripMenuItem.Size = new Size(210, 24);
            deleteUserToolStripMenuItem.Text = "Delete User";
            // 
            // sendSMSToolStripMenuItem
            // 
            sendSMSToolStripMenuItem.Name = "sendSMSToolStripMenuItem";
            sendSMSToolStripMenuItem.Size = new Size(210, 24);
            sendSMSToolStripMenuItem.Text = "Add Permission";
            // 
            // sennEMAILToolStripMenuItem
            // 
            sennEMAILToolStripMenuItem.Name = "sennEMAILToolStripMenuItem";
            sennEMAILToolStripMenuItem.Size = new Size(210, 24);
            sennEMAILToolStripMenuItem.Text = "Send SMS";
            // 
            // addUserToolStripMenuItem
            // 
            addUserToolStripMenuItem.Name = "addUserToolStripMenuItem";
            addUserToolStripMenuItem.Size = new Size(210, 24);
            addUserToolStripMenuItem.Text = "Send EMAIL";
            addUserToolStripMenuItem.Click += addUserToolStripMenuItem_Click;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCount.Location = new Point(1432, 820);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(51, 20);
            lblCount.TabIndex = 3;
            lblCount.Text = "label1";
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.ForestGreen;
            btnAddNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(12, 350);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(248, 43);
            btnAddNew.TabIndex = 5;
            btnAddNew.Text = "Add User";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // cbFilter
            // 
            cbFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbFilter.FormattingEnabled = true;
            cbFilter.Location = new Point(840, 374);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(267, 28);
            cbFilter.TabIndex = 28;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            txtSearch.Location = new Point(1119, 374);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(373, 27);
            txtSearch.TabIndex = 27;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNext.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnNext.Location = new Point(155, 815);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(80, 29);
            btnNext.TabIndex = 25;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrevious.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnPrevious.Location = new Point(300, 816);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(80, 29);
            btnPrevious.TabIndex = 26;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // cbSizePages
            // 
            cbSizePages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cbSizePages.FormattingEnabled = true;
            cbSizePages.Location = new Point(13, 816);
            cbSizePages.Name = "cbSizePages";
            cbSizePages.Size = new Size(80, 28);
            cbSizePages.TabIndex = 23;
            cbSizePages.SelectedIndexChanged += cbSizePages_SelectedIndexChanged;
            // 
            // cbPages
            // 
            cbPages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cbPages.FormattingEnabled = true;
            cbPages.Location = new Point(400, 816);
            cbPages.Name = "cbPages";
            cbPages.Size = new Size(80, 28);
            cbPages.TabIndex = 24;
            cbPages.SelectedIndexChanged += cbPages_SelectedIndexChanged;
            // 
            // lblTotalPages
            // 
            lblTotalPages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPages.AutoSize = true;
            lblTotalPages.Font = new Font("Segoe UI", 9F);
            lblTotalPages.Location = new Point(108, 819);
            lblTotalPages.Name = "lblTotalPages";
            lblTotalPages.Size = new Size(17, 20);
            lblTotalPages.TabIndex = 21;
            lblTotalPages.Text = "0";
            // 
            // lblPageNumber
            // 
            lblPageNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPageNumber.AutoSize = true;
            lblPageNumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPageNumber.Location = new Point(255, 817);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(24, 28);
            lblPageNumber.TabIndex = 22;
            lblPageNumber.Text = "0";
            // 
            // frmUserManagements
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1504, 872);
            Controls.Add(cbFilter);
            Controls.Add(txtSearch);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(cbSizePages);
            Controls.Add(cbPages);
            Controls.Add(lblTotalPages);
            Controls.Add(lblPageNumber);
            Controls.Add(btnAddNew);
            Controls.Add(lblCount);
            Controls.Add(dgvUsers);
            Name = "frmUserManagements";
            Text = "frmUserManagements";
            Load += frmUserManagements_Load;
            Controls.SetChildIndex(dgvUsers, 0);
            Controls.SetChildIndex(lblCount, 0);
            Controls.SetChildIndex(btnAddNew, 0);
            Controls.SetChildIndex(lblPageNumber, 0);
            Controls.SetChildIndex(lblTotalPages, 0);
            Controls.SetChildIndex(cbPages, 0);
            Controls.SetChildIndex(cbSizePages, 0);
            Controls.SetChildIndex(btnPrevious, 0);
            Controls.SetChildIndex(btnNext, 0);
            Controls.SetChildIndex(txtSearch, 0);
            Controls.SetChildIndex(cbFilter, 0);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUsers;
        private Label lblCount;
        private Button btnAddNew;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem showInfoToolStripMenuItem;
        private ToolStripMenuItem updateInfoToolStripMenuItem;
        private ToolStripMenuItem deleteUserToolStripMenuItem;
        private ToolStripMenuItem sendSMSToolStripMenuItem;
        private ToolStripMenuItem sennEMAILToolStripMenuItem;
        private ToolStripMenuItem addUserToolStripMenuItem;
        private ComboBox cbFilter;
        private TextBox txtSearch;
        private Button btnNext;
        private Button btnPrevious;
        private ComboBox cbSizePages;
        private ComboBox cbPages;
        private Label lblTotalPages;
        private Label lblPageNumber;
    }
}