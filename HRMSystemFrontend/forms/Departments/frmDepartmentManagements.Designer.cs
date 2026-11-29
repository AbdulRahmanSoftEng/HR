namespace HRMSystemFrontend.forms.Departments
{
    partial class frmDepartmentManagements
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
            lblCount = new Label();
            dgvDepartements = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            showInfoToolStripMenuItem = new ToolStripMenuItem();
            updateInfoToolStripMenuItem = new ToolStripMenuItem();
            deleteUserToolStripMenuItem = new ToolStripMenuItem();
            sendSMSToolStripMenuItem = new ToolStripMenuItem();
            sennEMAILToolStripMenuItem = new ToolStripMenuItem();
            btnAddNewDep = new Button();
            btnNext = new Button();
            btnPrevious = new Button();
            cbSizePages = new ComboBox();
            cbPages = new ComboBox();
            lblTotalPages = new Label();
            lblPageNumber = new Label();
            cbFilter = new ComboBox();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDepartements).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCount.Location = new Point(1432, 819);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(51, 20);
            lblCount.TabIndex = 8;
            lblCount.Text = "label1";
            // 
            // dgvDepartements
            // 
            dgvDepartements.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDepartements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartements.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvDepartements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepartements.ContextMenuStrip = contextMenuStrip1;
            dgvDepartements.Location = new Point(12, 407);
            dgvDepartements.Name = "dgvDepartements";
            dgvDepartements.RightToLeft = RightToLeft.No;
            dgvDepartements.RowHeadersWidth = 51;
            dgvDepartements.Size = new Size(1480, 400);
            dgvDepartements.TabIndex = 7;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { showInfoToolStripMenuItem, updateInfoToolStripMenuItem, deleteUserToolStripMenuItem, sendSMSToolStripMenuItem, sennEMAILToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(178, 124);
            // 
            // showInfoToolStripMenuItem
            // 
            showInfoToolStripMenuItem.Name = "showInfoToolStripMenuItem";
            showInfoToolStripMenuItem.Size = new Size(177, 24);
            showInfoToolStripMenuItem.Text = "Show User Info";
            // 
            // updateInfoToolStripMenuItem
            // 
            updateInfoToolStripMenuItem.Name = "updateInfoToolStripMenuItem";
            updateInfoToolStripMenuItem.Size = new Size(177, 24);
            updateInfoToolStripMenuItem.Text = "Update User";
            updateInfoToolStripMenuItem.Click += updateInfoToolStripMenuItem_Click;
            // 
            // deleteUserToolStripMenuItem
            // 
            deleteUserToolStripMenuItem.Name = "deleteUserToolStripMenuItem";
            deleteUserToolStripMenuItem.Size = new Size(177, 24);
            deleteUserToolStripMenuItem.Text = "Delete User";
            // 
            // sendSMSToolStripMenuItem
            // 
            sendSMSToolStripMenuItem.Name = "sendSMSToolStripMenuItem";
            sendSMSToolStripMenuItem.Size = new Size(177, 24);
            sendSMSToolStripMenuItem.Text = "Send SMS";
            // 
            // sennEMAILToolStripMenuItem
            // 
            sennEMAILToolStripMenuItem.Name = "sennEMAILToolStripMenuItem";
            sennEMAILToolStripMenuItem.Size = new Size(177, 24);
            sennEMAILToolStripMenuItem.Text = "Senn EMAIL";
            // 
            // btnAddNewDep
            // 
            btnAddNewDep.BackColor = Color.ForestGreen;
            btnAddNewDep.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddNewDep.ForeColor = Color.White;
            btnAddNewDep.Location = new Point(12, 350);
            btnAddNewDep.Name = "btnAddNewDep";
            btnAddNewDep.Size = new Size(192, 44);
            btnAddNewDep.TabIndex = 12;
            btnAddNewDep.Text = "Add";
            btnAddNewDep.UseVisualStyleBackColor = false;
            btnAddNewDep.Click += btnAddNewDepartment_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNext.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnNext.Location = new Point(154, 815);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(80, 29);
            btnNext.TabIndex = 17;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrevious.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnPrevious.Location = new Point(299, 816);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(80, 29);
            btnPrevious.TabIndex = 18;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // cbSizePages
            // 
            cbSizePages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cbSizePages.FormattingEnabled = true;
            cbSizePages.Location = new Point(12, 816);
            cbSizePages.Name = "cbSizePages";
            cbSizePages.Size = new Size(80, 28);
            cbSizePages.TabIndex = 15;
            cbSizePages.SelectedIndexChanged += cbSizePages_SelectedIndexChanged;
            // 
            // cbPages
            // 
            cbPages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cbPages.FormattingEnabled = true;
            cbPages.Location = new Point(399, 816);
            cbPages.Name = "cbPages";
            cbPages.Size = new Size(80, 28);
            cbPages.TabIndex = 16;
            cbPages.SelectedIndexChanged += cbPages_SelectedIndexChanged;
            // 
            // lblTotalPages
            // 
            lblTotalPages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPages.AutoSize = true;
            lblTotalPages.Font = new Font("Segoe UI", 9F);
            lblTotalPages.Location = new Point(107, 819);
            lblTotalPages.Name = "lblTotalPages";
            lblTotalPages.Size = new Size(17, 20);
            lblTotalPages.TabIndex = 13;
            lblTotalPages.Text = "0";
            // 
            // lblPageNumber
            // 
            lblPageNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPageNumber.AutoSize = true;
            lblPageNumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPageNumber.Location = new Point(254, 817);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(24, 28);
            lblPageNumber.TabIndex = 14;
            lblPageNumber.Text = "0";
            // 
            // cbFilter
            // 
            cbFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbFilter.FormattingEnabled = true;
            cbFilter.Location = new Point(840, 374);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(267, 28);
            cbFilter.TabIndex = 20;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            txtSearch.Location = new Point(1119, 374);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(373, 27);
            txtSearch.TabIndex = 19;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // frmDepartmentManagements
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
            Controls.Add(btnAddNewDep);
            Controls.Add(lblCount);
            Controls.Add(dgvDepartements);
            Name = "frmDepartmentManagements";
            Text = "frmDepartments";
            Load += frmDepartmentManagements_Load;
            Controls.SetChildIndex(dgvDepartements, 0);
            Controls.SetChildIndex(lblCount, 0);
            Controls.SetChildIndex(btnAddNewDep, 0);
            Controls.SetChildIndex(lblPageNumber, 0);
            Controls.SetChildIndex(lblTotalPages, 0);
            Controls.SetChildIndex(cbPages, 0);
            Controls.SetChildIndex(cbSizePages, 0);
            Controls.SetChildIndex(btnPrevious, 0);
            Controls.SetChildIndex(btnNext, 0);
            Controls.SetChildIndex(txtSearch, 0);
            Controls.SetChildIndex(cbFilter, 0);
            ((System.ComponentModel.ISupportInitialize)dgvDepartements).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblCount;
        private DataGridView dgvDepartements;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem showInfoToolStripMenuItem;
        private ToolStripMenuItem updateInfoToolStripMenuItem;
        private ToolStripMenuItem deleteUserToolStripMenuItem;
        private ToolStripMenuItem sendSMSToolStripMenuItem;
        private ToolStripMenuItem sennEMAILToolStripMenuItem;
        private Button btnAddNewDep;
        private Button btnNext;
        private Button btnPrevious;
        private ComboBox cbSizePages;
        private ComboBox cbPages;
        private Label lblTotalPages;
        private Label lblPageNumber;
        private ComboBox cbFilter;
        private TextBox txtSearch;
    }
}