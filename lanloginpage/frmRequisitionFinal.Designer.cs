using System;
using System.Drawing;
using System.Windows.Forms;

namespace lanloginpage
{
    partial class frmRequisitionFinal
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel rootLayout;
        private Panel headerPanel;
        private Label lblTitle;

        private FlowLayoutPanel topPanel;
        private Label lblProjectSearch;
        private TextBox txtProjectSearch;
        private Button btnSearchProjects;
        private ComboBox cmbProjects;
        private Button btnLoadProject;
        private Label lblActiveProject;

        private DataGridView dgvFinal;

        private DataGridViewTextBoxColumn colSN;
        private DataGridViewTextBoxColumn colProjectName;
        private DataGridViewTextBoxColumn colMaterialDescription;
        private DataGridViewTextBoxColumn colIdentification;
        private DataGridViewTextBoxColumn colUom;
        private DataGridViewTextBoxColumn colTotalRequired;
        private DataGridViewTextBoxColumn colTotalIssued;
        private DataGridViewTextBoxColumn colBalance;
        private DataGridViewTextBoxColumn colRemarks;
        private DataGridViewTextBoxColumn colProjectId;
        private DataGridViewTextBoxColumn colComponentId;
        private DataGridViewTextBoxColumn colFinalId;

        private FlowLayoutPanel bottomButtons;
        private Button btnSave;
        private Button btnFinalSave;
        private Button btnDownload;
        private Button btnMail;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRequisitionFinal));
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.topPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblProjectSearch = new System.Windows.Forms.Label();
            this.txtProjectSearch = new System.Windows.Forms.TextBox();
            this.btnSearchProjects = new System.Windows.Forms.Button();
            this.cmbProjects = new System.Windows.Forms.ComboBox();
            this.btnLoadProject = new System.Windows.Forms.Button();
            this.lblActiveProject = new System.Windows.Forms.Label();
            this.dgvFinal = new System.Windows.Forms.DataGridView();
            this.colSN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProjectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdentification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalRequired = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalIssued = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProjectId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComponentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFinalId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bottomButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnMail = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnFinalSave = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinal)).BeginInit();
            this.bottomButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.topPanel, 0, 1);
            this.rootLayout.Controls.Add(this.dgvFinal, 0, 2);
            this.rootLayout.Controls.Add(this.bottomButtons, 0, 3);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 4;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.rootLayout.Size = new System.Drawing.Size(1200, 760);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(72)))));
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1200, 72);
            this.headerPanel.TabIndex = 0;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(22, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(381, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Material Requisition Final";
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.topPanel.Controls.Add(this.lblProjectSearch);
            this.topPanel.Controls.Add(this.txtProjectSearch);
            this.topPanel.Controls.Add(this.btnSearchProjects);
            this.topPanel.Controls.Add(this.cmbProjects);
            this.topPanel.Controls.Add(this.btnLoadProject);
            this.topPanel.Controls.Add(this.lblActiveProject);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topPanel.Location = new System.Drawing.Point(0, 72);
            this.topPanel.Margin = new System.Windows.Forms.Padding(0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(16, 18, 16, 8);
            this.topPanel.Size = new System.Drawing.Size(1200, 76);
            this.topPanel.TabIndex = 1;
            this.topPanel.WrapContents = false;
            // 
            // lblProjectSearch
            // 
            this.lblProjectSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProjectSearch.Location = new System.Drawing.Point(20, 18);
            this.lblProjectSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProjectSearch.Name = "lblProjectSearch";
            this.lblProjectSearch.Size = new System.Drawing.Size(115, 30);
            this.lblProjectSearch.TabIndex = 0;
            this.lblProjectSearch.Text = "Project Search";
            this.lblProjectSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProjectSearch
            // 
            this.txtProjectSearch.Location = new System.Drawing.Point(143, 21);
            this.txtProjectSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 0);
            this.txtProjectSearch.Name = "txtProjectSearch";
            this.txtProjectSearch.Size = new System.Drawing.Size(220, 27);
            this.txtProjectSearch.TabIndex = 1;
            // 
            // btnSearchProjects
            // 
            this.btnSearchProjects.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(72)))), ((int)(((byte)(105)))));
            this.btnSearchProjects.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchProjects.FlatAppearance.BorderSize = 0;
            this.btnSearchProjects.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchProjects.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchProjects.ForeColor = System.Drawing.Color.White;
            this.btnSearchProjects.Location = new System.Drawing.Point(373, 18);
            this.btnSearchProjects.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnSearchProjects.Name = "btnSearchProjects";
            this.btnSearchProjects.Size = new System.Drawing.Size(92, 30);
            this.btnSearchProjects.TabIndex = 2;
            this.btnSearchProjects.Text = "Search";
            this.btnSearchProjects.UseVisualStyleBackColor = false;
            this.btnSearchProjects.Click += new System.EventHandler(this.btnSearchProjects_Click);
            // 
            // cmbProjects
            // 
            this.cmbProjects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProjects.Location = new System.Drawing.Point(477, 21);
            this.cmbProjects.Margin = new System.Windows.Forms.Padding(6, 3, 4, 0);
            this.cmbProjects.Name = "cmbProjects";
            this.cmbProjects.Size = new System.Drawing.Size(270, 28);
            this.cmbProjects.TabIndex = 3;
            // 
            // btnLoadProject
            // 
            this.btnLoadProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(72)))), ((int)(((byte)(105)))));
            this.btnLoadProject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadProject.FlatAppearance.BorderSize = 0;
            this.btnLoadProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadProject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadProject.ForeColor = System.Drawing.Color.White;
            this.btnLoadProject.Location = new System.Drawing.Point(757, 18);
            this.btnLoadProject.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnLoadProject.Name = "btnLoadProject";
            this.btnLoadProject.Size = new System.Drawing.Size(120, 30);
            this.btnLoadProject.TabIndex = 4;
            this.btnLoadProject.Text = "Load Project";
            this.btnLoadProject.UseVisualStyleBackColor = false;
            this.btnLoadProject.Click += new System.EventHandler(this.btnLoadProject_Click);
            // 
            // lblActiveProject
            // 
            this.lblActiveProject.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblActiveProject.ForeColor = System.Drawing.Color.Crimson;
            this.lblActiveProject.Location = new System.Drawing.Point(893, 18);
            this.lblActiveProject.Margin = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.lblActiveProject.Name = "lblActiveProject";
            this.lblActiveProject.Size = new System.Drawing.Size(430, 32);
            this.lblActiveProject.TabIndex = 5;
            this.lblActiveProject.Text = "ACTIVE PROJECT: NONE";
            this.lblActiveProject.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvFinal
            // 
            this.dgvFinal.AllowUserToAddRows = false;
            this.dgvFinal.AllowUserToDeleteRows = false;
            this.dgvFinal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFinal.BackgroundColor = System.Drawing.Color.White;
            this.dgvFinal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFinal.ColumnHeadersHeight = 38;
            this.dgvFinal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSN,
            this.colProjectName,
            this.colMaterialDescription,
            this.colIdentification,
            this.colUom,
            this.colTotalRequired,
            this.colTotalIssued,
            this.colBalance,
            this.colRemarks,
            this.colProjectId,
            this.colComponentId,
            this.colFinalId});
            this.dgvFinal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFinal.EnableHeadersVisualStyles = false;
            this.dgvFinal.Location = new System.Drawing.Point(3, 151);
            this.dgvFinal.MultiSelect = false;
            this.dgvFinal.Name = "dgvFinal";
            this.dgvFinal.RowHeadersVisible = false;
            this.dgvFinal.RowHeadersWidth = 51;
            this.dgvFinal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFinal.Size = new System.Drawing.Size(1194, 538);
            this.dgvFinal.TabIndex = 2;
            this.dgvFinal.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFinal_CellEndEdit);
            this.dgvFinal.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvFinal_DataError);
            // 
            // colSN
            // 
            this.colSN.FillWeight = 7F;
            this.colSN.HeaderText = "S.No.";
            this.colSN.MinimumWidth = 6;
            this.colSN.Name = "colSN";
            this.colSN.ReadOnly = true;
            // 
            // colProjectName
            // 
            this.colProjectName.FillWeight = 18F;
            this.colProjectName.HeaderText = "Project Name";
            this.colProjectName.MinimumWidth = 6;
            this.colProjectName.Name = "colProjectName";
            this.colProjectName.ReadOnly = true;
            // 
            // colMaterialDescription
            // 
            this.colMaterialDescription.FillWeight = 28F;
            this.colMaterialDescription.HeaderText = "Component / Material Description";
            this.colMaterialDescription.MinimumWidth = 6;
            this.colMaterialDescription.Name = "colMaterialDescription";
            this.colMaterialDescription.ReadOnly = true;
            // 
            // colIdentification
            // 
            this.colIdentification.FillWeight = 20F;
            this.colIdentification.HeaderText = "Identification";
            this.colIdentification.MinimumWidth = 6;
            this.colIdentification.Name = "colIdentification";
            this.colIdentification.ReadOnly = true;
            // 
            // colUom
            // 
            this.colUom.FillWeight = 8F;
            this.colUom.HeaderText = "UOM";
            this.colUom.MinimumWidth = 6;
            this.colUom.Name = "colUom";
            this.colUom.ReadOnly = true;
            // 
            // colTotalRequired
            // 
            this.colTotalRequired.FillWeight = 13F;
            this.colTotalRequired.HeaderText = "Total Required";
            this.colTotalRequired.MinimumWidth = 6;
            this.colTotalRequired.Name = "colTotalRequired";
            // 
            // colTotalIssued
            // 
            this.colTotalIssued.FillWeight = 13F;
            this.colTotalIssued.HeaderText = "Total Issued";
            this.colTotalIssued.MinimumWidth = 6;
            this.colTotalIssued.Name = "colTotalIssued";
            // 
            // colBalance
            // 
            this.colBalance.FillWeight = 13F;
            this.colBalance.HeaderText = "Balance / Pending";
            this.colBalance.MinimumWidth = 6;
            this.colBalance.Name = "colBalance";
            // 
            // colRemarks
            // 
            this.colRemarks.FillWeight = 18F;
            this.colRemarks.HeaderText = "Remarks";
            this.colRemarks.MinimumWidth = 6;
            this.colRemarks.Name = "colRemarks";
            // 
            // colProjectId
            // 
            this.colProjectId.HeaderText = "ProjectId";
            this.colProjectId.MinimumWidth = 6;
            this.colProjectId.Name = "colProjectId";
            this.colProjectId.Visible = false;
            // 
            // colComponentId
            // 
            this.colComponentId.HeaderText = "ComponentId";
            this.colComponentId.MinimumWidth = 6;
            this.colComponentId.Name = "colComponentId";
            this.colComponentId.Visible = false;
            // 
            // colFinalId
            // 
            this.colFinalId.HeaderText = "FinalId";
            this.colFinalId.MinimumWidth = 6;
            this.colFinalId.Name = "colFinalId";
            this.colFinalId.Visible = false;
            // 
            // bottomButtons
            // 
            this.bottomButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(72)))));
            this.bottomButtons.Controls.Add(this.btnBack);
            this.bottomButtons.Controls.Add(this.btnMail);
            this.bottomButtons.Controls.Add(this.btnDownload);
            this.bottomButtons.Controls.Add(this.btnFinalSave);
            this.bottomButtons.Controls.Add(this.btnSave);
            this.bottomButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottomButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.bottomButtons.Location = new System.Drawing.Point(0, 692);
            this.bottomButtons.Margin = new System.Windows.Forms.Padding(0);
            this.bottomButtons.Name = "bottomButtons";
            this.bottomButtons.Padding = new System.Windows.Forms.Padding(12, 10, 18, 8);
            this.bottomButtons.Size = new System.Drawing.Size(1200, 68);
            this.bottomButtons.TabIndex = 3;
            this.bottomButtons.WrapContents = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(105)))), ((int)(((byte)(115)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(1080, 12);
            this.btnBack.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 44);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnMail
            // 
            this.btnMail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(74)))), ((int)(((byte)(160)))));
            this.btnMail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMail.FlatAppearance.BorderSize = 0;
            this.btnMail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMail.ForeColor = System.Drawing.Color.White;
            this.btnMail.Location = new System.Drawing.Point(972, 12);
            this.btnMail.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnMail.Name = "btnMail";
            this.btnMail.Size = new System.Drawing.Size(100, 44);
            this.btnMail.TabIndex = 1;
            this.btnMail.Text = "Mail";
            this.btnMail.UseVisualStyleBackColor = false;
            this.btnMail.Click += new System.EventHandler(this.btnMail_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnDownload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownload.FlatAppearance.BorderSize = 0;
            this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownload.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDownload.ForeColor = System.Drawing.Color.White;
            this.btnDownload.Location = new System.Drawing.Point(844, 12);
            this.btnDownload.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(120, 44);
            this.btnDownload.TabIndex = 2;
            this.btnDownload.Text = "Download";
            this.btnDownload.UseVisualStyleBackColor = false;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnFinalSave
            // 
            this.btnFinalSave.BackColor = System.Drawing.Color.SeaGreen;
            this.btnFinalSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFinalSave.FlatAppearance.BorderSize = 0;
            this.btnFinalSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFinalSave.ForeColor = System.Drawing.Color.White;
            this.btnFinalSave.Location = new System.Drawing.Point(716, 12);
            this.btnFinalSave.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnFinalSave.Name = "btnFinalSave";
            this.btnFinalSave.Size = new System.Drawing.Size(120, 44);
            this.btnFinalSave.TabIndex = 3;
            this.btnFinalSave.Text = "Final Save";
            this.btnFinalSave.UseVisualStyleBackColor = false;
            this.btnFinalSave.Click += new System.EventHandler(this.btnFinalSave_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(139)))), ((int)(((byte)(38)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(598, 12);
            this.btnSave.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 44);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmRequisitionFinal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "frmRequisitionFinal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LAN Technologies - Material Requisition Final";
            this.Load += new System.EventHandler(this.frmRequisitionFinal_Load);
            this.Shown += new System.EventHandler(this.frmRequisitionFinal_Shown);
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinal)).EndInit();
            this.bottomButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}