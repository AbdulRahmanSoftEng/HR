namespace HRMSystemFrontend.forms.Employees
{
    partial class frmEmployeeManagements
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
            dgvEmployees = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            showInfoToolStripMenuItem = new ToolStripMenuItem();
            updateInfoToolStripMenuItem = new ToolStripMenuItem();
            deleteEmployeeToolStripMenuItem = new ToolStripMenuItem();
            sendSMSToolStripMenuItem = new ToolStripMenuItem();
            sennEMAILToolStripMenuItem = new ToolStripMenuItem();
            lblCount = new Label();
            txtSearch = new TextBox();
            btnAddNew = new Button();
            cbFilter = new ComboBox();
            btnPrevious = new Button();
            btnNext = new Button();
            lblPageNumber = new Label();
            cbPages = new ComboBox();
            cbSizePages = new ComboBox();
            lblTotalPages = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvEmployees
            // 
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.ContextMenuStrip = contextMenuStrip1;
            dgvEmployees.Location = new Point(12, 408);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.RightToLeft = RightToLeft.No;
            dgvEmployees.RowHeadersWidth = 51;
            dgvEmployees.Size = new Size(1480, 400);
            dgvEmployees.TabIndex = 2;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { showInfoToolStripMenuItem, updateInfoToolStripMenuItem, deleteEmployeeToolStripMenuItem, sendSMSToolStripMenuItem, sennEMAILToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(198, 124);
            // 
            // showInfoToolStripMenuItem
            // 
            showInfoToolStripMenuItem.Name = "showInfoToolStripMenuItem";
            showInfoToolStripMenuItem.Size = new Size(197, 24);
            showInfoToolStripMenuItem.Text = "Show Info";
            showInfoToolStripMenuItem.Click += showInfoToolStripMenuItem_Click;
            // 
            // updateInfoToolStripMenuItem
            // 
            updateInfoToolStripMenuItem.Name = "updateInfoToolStripMenuItem";
            updateInfoToolStripMenuItem.Size = new Size(197, 24);
            updateInfoToolStripMenuItem.Text = "Update Employee";
            updateInfoToolStripMenuItem.Click += updateInfoToolStripMenuItem_Click;
            // 
            // deleteEmployeeToolStripMenuItem
            // 
            deleteEmployeeToolStripMenuItem.Name = "deleteEmployeeToolStripMenuItem";
            deleteEmployeeToolStripMenuItem.Size = new Size(197, 24);
            deleteEmployeeToolStripMenuItem.Text = "Delete Employee";
            deleteEmployeeToolStripMenuItem.Click += deleteEmployeeToolStripMenuItem_Click;
            // 
            // sendSMSToolStripMenuItem
            // 
            sendSMSToolStripMenuItem.Name = "sendSMSToolStripMenuItem";
            sendSMSToolStripMenuItem.Size = new Size(197, 24);
            sendSMSToolStripMenuItem.Text = "Send SMS";
            // 
            // sennEMAILToolStripMenuItem
            // 
            sennEMAILToolStripMenuItem.Name = "sennEMAILToolStripMenuItem";
            sennEMAILToolStripMenuItem.Size = new Size(197, 24);
            sennEMAILToolStripMenuItem.Text = "Senn EMAIL";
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
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            txtSearch.Location = new Point(1119, 366);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(373, 27);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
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
            cbFilter.Location = new Point(840, 366);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(267, 28);
            cbFilter.TabIndex = 6;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrevious.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnPrevious.Location = new Point(311, 820);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(80, 29);
            btnPrevious.TabIndex = 7;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNext.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnNext.Location = new Point(166, 819);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(80, 29);
            btnNext.TabIndex = 7;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblPageNumber
            // 
            lblPageNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPageNumber.AutoSize = true;
            lblPageNumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPageNumber.Location = new Point(266, 821);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(24, 28);
            lblPageNumber.TabIndex = 3;
            lblPageNumber.Text = "0";
            // 
            // cbPages
            // 
            cbPages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cbPages.FormattingEnabled = true;
            cbPages.Location = new Point(411, 820);
            cbPages.Name = "cbPages";
            cbPages.Size = new Size(80, 28);
            cbPages.TabIndex = 6;
            cbPages.SelectedIndexChanged += cbPages_SelectedIndexChanged;
            // 
            // cbSizePages
            // 
            cbSizePages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cbSizePages.FormattingEnabled = true;
            cbSizePages.Location = new Point(24, 820);
            cbSizePages.Name = "cbSizePages";
            cbSizePages.Size = new Size(80, 28);
            cbSizePages.TabIndex = 6;
            cbSizePages.SelectedIndexChanged += cbSizePages_SelectedIndexChanged;
            // 
            // lblTotalPages
            // 
            lblTotalPages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalPages.AutoSize = true;
            lblTotalPages.Font = new Font("Segoe UI", 9F);
            lblTotalPages.Location = new Point(119, 823);
            lblTotalPages.Name = "lblTotalPages";
            lblTotalPages.Size = new Size(17, 20);
            lblTotalPages.TabIndex = 3;
            lblTotalPages.Text = "0";
            // 
            // frmEmployeeManagements
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1504, 872);
            Controls.Add(dgvEmployees);
            Controls.Add(cbFilter);
            Controls.Add(txtSearch);
            Controls.Add(lblCount);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(cbSizePages);
            Controls.Add(cbPages);
            Controls.Add(btnAddNew);
            Controls.Add(lblTotalPages);
            Controls.Add(lblPageNumber);
            Name = "frmEmployeeManagements";
            Text = "frmUserEmployees";
            Load += frmEmployeeManagements_Load;
            Controls.SetChildIndex(lblPageNumber, 0);
            Controls.SetChildIndex(lblTotalPages, 0);
            Controls.SetChildIndex(btnAddNew, 0);
            Controls.SetChildIndex(cbPages, 0);
            Controls.SetChildIndex(cbSizePages, 0);
            Controls.SetChildIndex(btnPrevious, 0);
            Controls.SetChildIndex(btnNext, 0);
            Controls.SetChildIndex(lblCount, 0);
            Controls.SetChildIndex(txtSearch, 0);
            Controls.SetChildIndex(cbFilter, 0);
            Controls.SetChildIndex(dgvEmployees, 0);
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEmployees;
        private Label lblCount;
        private TextBox txtSearch;
        private Button btnAddNew;
        private ComboBox cbFilter;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem showInfoToolStripMenuItem;
        private ToolStripMenuItem updateInfoToolStripMenuItem;
        private ToolStripMenuItem deleteEmployeeToolStripMenuItem;
        private ToolStripMenuItem sendSMSToolStripMenuItem;
        private ToolStripMenuItem sennEMAILToolStripMenuItem;
        private Button btnPrevious;
        private Button btnNext;
        private Label lblPageNumber;
        private ComboBox cbPages;
        private ComboBox cbSizePages;
        private Label lblTotalPages;
    }
}