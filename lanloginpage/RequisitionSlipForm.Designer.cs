using System;
using System.Drawing;
using System.Windows.Forms;

namespace lanloginpage
{
    partial class RequisitionSlipForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel rootLayout;
        private Panel headerPanel;
        private Label lblTitle;

        private TableLayoutPanel infoLayout;
        private FlowLayoutPanel projectPanel;
        private Label lblProjectSearch;
        private TextBox txtProjectSearch;
        private Button btnSearchProjects;
        private ComboBox cmbProjects;
        private Button btnLoadProject;

        private FlowLayoutPanel slipPanel;
        private Label lblSlipSearch;
        private TextBox txtSlipSearch;
        private Button btnRecallSlip;
        private Label lblSlipNo;
        private TextBox txtSlipNo;
        private Label lblSlipDate;
        private DateTimePicker dtpSlipDate;
        private Label lblKitQty;
        private NumericUpDown nudKitQty;

        private FlowLayoutPanel detailPanel;
        private Label lblDepartment;
        private TextBox txtDepartment;
        private Label lblProduct;
        private TextBox txtProduct;
        private Label lblProjectInfo;

        private DataGridView dgvSlip;

        private DataGridViewTextBoxColumn colSN;
        private DataGridViewTextBoxColumn colMaterialDescription;
        private DataGridViewTextBoxColumn colIdentification;
        private DataGridViewTextBoxColumn colBomQuantity;
        private DataGridViewTextBoxColumn colUom;
        private DataGridViewTextBoxColumn colRequiredQuantity;
        private DataGridViewTextBoxColumn colQuantityIssued;
        private DataGridViewTextBoxColumn colRemark;
        private DataGridViewTextBoxColumn colComponentId;
        private DataGridViewTextBoxColumn colSlipDetailId;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RequisitionSlipForm));
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.infoLayout = new System.Windows.Forms.TableLayoutPanel();
            this.projectPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblProjectSearch = new System.Windows.Forms.Label();
            this.txtProjectSearch = new System.Windows.Forms.TextBox();
            this.btnSearchProjects = new System.Windows.Forms.Button();
            this.cmbProjects = new System.Windows.Forms.ComboBox();
            this.btnLoadProject = new System.Windows.Forms.Button();
            this.slipPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSlipSearch = new System.Windows.Forms.Label();
            this.txtSlipSearch = new System.Windows.Forms.TextBox();
            this.btnRecallSlip = new System.Windows.Forms.Button();
            this.lblSlipNo = new System.Windows.Forms.Label();
            this.txtSlipNo = new System.Windows.Forms.TextBox();
            this.lblSlipDate = new System.Windows.Forms.Label();
            this.dtpSlipDate = new System.Windows.Forms.DateTimePicker();
            this.lblKitQty = new System.Windows.Forms.Label();
            this.nudKitQty = new System.Windows.Forms.NumericUpDown();
            this.detailPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.txtProduct = new System.Windows.Forms.TextBox();
            this.lblProjectInfo = new System.Windows.Forms.Label();
            this.dgvSlip = new System.Windows.Forms.DataGridView();
            this.colSN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdentification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBomQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequiredQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantityIssued = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComponentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlipDetailId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bottomButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnMail = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnFinalSave = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.infoLayout.SuspendLayout();
            this.projectPanel.SuspendLayout();
            this.slipPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKitQty)).BeginInit();
            this.detailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlip)).BeginInit();
            this.bottomButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.infoLayout, 0, 1);
            this.rootLayout.Controls.Add(this.detailPanel, 0, 2);
            this.rootLayout.Controls.Add(this.dgvSlip, 0, 3);
            this.rootLayout.Controls.Add(this.bottomButtons, 0, 4);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 5;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.rootLayout.Size = new System.Drawing.Size(1250, 780);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(72)))));
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(3, 3);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1244, 64);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(22, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(367, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Material Requisition Slip";
            // 
            // infoLayout
            // 
            this.infoLayout.ColumnCount = 1;
            this.infoLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.infoLayout.Controls.Add(this.projectPanel, 0, 0);
            this.infoLayout.Controls.Add(this.slipPanel, 0, 1);
            this.infoLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoLayout.Location = new System.Drawing.Point(3, 73);
            this.infoLayout.Name = "infoLayout";
            this.infoLayout.RowCount = 2;
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.infoLayout.Size = new System.Drawing.Size(1244, 106);
            this.infoLayout.TabIndex = 1;
            // 
            // projectPanel
            // 
            this.projectPanel.Controls.Add(this.lblProjectSearch);
            this.projectPanel.Controls.Add(this.txtProjectSearch);
            this.projectPanel.Controls.Add(this.btnSearchProjects);
            this.projectPanel.Controls.Add(this.cmbProjects);
            this.projectPanel.Controls.Add(this.btnLoadProject);
            this.projectPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.projectPanel.Location = new System.Drawing.Point(3, 3);
            this.projectPanel.Name = "projectPanel";
            this.projectPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 4);
            this.projectPanel.Size = new System.Drawing.Size(1238, 47);
            this.projectPanel.TabIndex = 0;
            this.projectPanel.WrapContents = false;
            // 
            // lblProjectSearch
            // 
            this.lblProjectSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProjectSearch.Location = new System.Drawing.Point(20, 12);
            this.lblProjectSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProjectSearch.Name = "lblProjectSearch";
            this.lblProjectSearch.Size = new System.Drawing.Size(105, 28);
            this.lblProjectSearch.TabIndex = 0;
            this.lblProjectSearch.Text = "Project Search";
            this.lblProjectSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProjectSearch
            // 
            this.txtProjectSearch.Location = new System.Drawing.Point(132, 15);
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
            this.btnSearchProjects.Location = new System.Drawing.Point(361, 12);
            this.btnSearchProjects.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnSearchProjects.Name = "btnSearchProjects";
            this.btnSearchProjects.Size = new System.Drawing.Size(90, 30);
            this.btnSearchProjects.TabIndex = 2;
            this.btnSearchProjects.Text = "Search";
            this.btnSearchProjects.UseVisualStyleBackColor = false;
            this.btnSearchProjects.Click += new System.EventHandler(this.btnSearchProjects_Click);
            // 
            // cmbProjects
            // 
            this.cmbProjects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProjects.Location = new System.Drawing.Point(460, 15);
            this.cmbProjects.Name = "cmbProjects";
            this.cmbProjects.Size = new System.Drawing.Size(280, 28);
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
            this.btnLoadProject.Location = new System.Drawing.Point(749, 12);
            this.btnLoadProject.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnLoadProject.Name = "btnLoadProject";
            this.btnLoadProject.Size = new System.Drawing.Size(120, 30);
            this.btnLoadProject.TabIndex = 4;
            this.btnLoadProject.Text = "Load Project";
            this.btnLoadProject.UseVisualStyleBackColor = false;
            this.btnLoadProject.Click += new System.EventHandler(this.btnLoadProject_Click);
            // 
            // slipPanel
            // 
            this.slipPanel.Controls.Add(this.lblSlipSearch);
            this.slipPanel.Controls.Add(this.txtSlipSearch);
            this.slipPanel.Controls.Add(this.btnRecallSlip);
            this.slipPanel.Controls.Add(this.lblSlipNo);
            this.slipPanel.Controls.Add(this.txtSlipNo);
            this.slipPanel.Controls.Add(this.lblSlipDate);
            this.slipPanel.Controls.Add(this.dtpSlipDate);
            this.slipPanel.Controls.Add(this.lblKitQty);
            this.slipPanel.Controls.Add(this.nudKitQty);
            this.slipPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.slipPanel.Location = new System.Drawing.Point(3, 56);
            this.slipPanel.Name = "slipPanel";
            this.slipPanel.Padding = new System.Windows.Forms.Padding(16, 8, 16, 4);
            this.slipPanel.Size = new System.Drawing.Size(1238, 47);
            this.slipPanel.TabIndex = 1;
            this.slipPanel.WrapContents = false;
            // 
            // lblSlipSearch
            // 
            this.lblSlipSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSlipSearch.Location = new System.Drawing.Point(20, 8);
            this.lblSlipSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSlipSearch.Name = "lblSlipSearch";
            this.lblSlipSearch.Size = new System.Drawing.Size(90, 28);
            this.lblSlipSearch.TabIndex = 0;
            this.lblSlipSearch.Text = "Slip Search";
            this.lblSlipSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSlipSearch
            // 
            this.txtSlipSearch.Location = new System.Drawing.Point(117, 11);
            this.txtSlipSearch.Name = "txtSlipSearch";
            this.txtSlipSearch.Size = new System.Drawing.Size(160, 27);
            this.txtSlipSearch.TabIndex = 1;
            // 
            // btnRecallSlip
            // 
            this.btnRecallSlip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(72)))), ((int)(((byte)(105)))));
            this.btnRecallSlip.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecallSlip.FlatAppearance.BorderSize = 0;
            this.btnRecallSlip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecallSlip.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRecallSlip.ForeColor = System.Drawing.Color.White;
            this.btnRecallSlip.Location = new System.Drawing.Point(286, 8);
            this.btnRecallSlip.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnRecallSlip.Name = "btnRecallSlip";
            this.btnRecallSlip.Size = new System.Drawing.Size(105, 30);
            this.btnRecallSlip.TabIndex = 2;
            this.btnRecallSlip.Text = "Recall Slip";
            this.btnRecallSlip.UseVisualStyleBackColor = false;
            this.btnRecallSlip.Click += new System.EventHandler(this.btnRecallSlip_Click);
            // 
            // lblSlipNo
            // 
            this.lblSlipNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSlipNo.Location = new System.Drawing.Point(401, 8);
            this.lblSlipNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSlipNo.Name = "lblSlipNo";
            this.lblSlipNo.Size = new System.Drawing.Size(70, 28);
            this.lblSlipNo.TabIndex = 3;
            this.lblSlipNo.Text = "Slip No.";
            this.lblSlipNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSlipNo
            // 
            this.txtSlipNo.Location = new System.Drawing.Point(478, 11);
            this.txtSlipNo.Name = "txtSlipNo";
            this.txtSlipNo.Size = new System.Drawing.Size(145, 27);
            this.txtSlipNo.TabIndex = 4;
            // 
            // lblSlipDate
            // 
            this.lblSlipDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSlipDate.Location = new System.Drawing.Point(630, 8);
            this.lblSlipDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSlipDate.Name = "lblSlipDate";
            this.lblSlipDate.Size = new System.Drawing.Size(75, 28);
            this.lblSlipDate.TabIndex = 5;
            this.lblSlipDate.Text = "Slip Date";
            this.lblSlipDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpSlipDate
            // 
            this.dtpSlipDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSlipDate.Location = new System.Drawing.Point(712, 11);
            this.dtpSlipDate.Name = "dtpSlipDate";
            this.dtpSlipDate.Size = new System.Drawing.Size(120, 27);
            this.dtpSlipDate.TabIndex = 6;
            // 
            // lblKitQty
            // 
            this.lblKitQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKitQty.Location = new System.Drawing.Point(839, 8);
            this.lblKitQty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKitQty.Name = "lblKitQty";
            this.lblKitQty.Size = new System.Drawing.Size(65, 28);
            this.lblKitQty.TabIndex = 7;
            this.lblKitQty.Text = "Kit Qty";
            this.lblKitQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudKitQty
            // 
            this.nudKitQty.Location = new System.Drawing.Point(911, 11);
            this.nudKitQty.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudKitQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKitQty.Name = "nudKitQty";
            this.nudKitQty.Size = new System.Drawing.Size(110, 27);
            this.nudKitQty.TabIndex = 8;
            this.nudKitQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKitQty.ValueChanged += new System.EventHandler(this.nudKitQty_ValueChanged);
            // 
            // detailPanel
            // 
            this.detailPanel.Controls.Add(this.lblDepartment);
            this.detailPanel.Controls.Add(this.txtDepartment);
            this.detailPanel.Controls.Add(this.lblProduct);
            this.detailPanel.Controls.Add(this.txtProduct);
            this.detailPanel.Controls.Add(this.lblProjectInfo);
            this.detailPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailPanel.Location = new System.Drawing.Point(3, 185);
            this.detailPanel.Name = "detailPanel";
            this.detailPanel.Padding = new System.Windows.Forms.Padding(16, 10, 16, 6);
            this.detailPanel.Size = new System.Drawing.Size(1244, 52);
            this.detailPanel.TabIndex = 2;
            this.detailPanel.WrapContents = false;
            // 
            // lblDepartment
            // 
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDepartment.Location = new System.Drawing.Point(20, 10);
            this.lblDepartment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(90, 28);
            this.lblDepartment.TabIndex = 0;
            this.lblDepartment.Text = "Department";
            this.lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(117, 13);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(170, 27);
            this.txtDepartment.TabIndex = 1;
            this.txtDepartment.Text = "Production";
            // 
            // lblProduct
            // 
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduct.Location = new System.Drawing.Point(294, 10);
            this.lblProduct.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(65, 28);
            this.lblProduct.TabIndex = 2;
            this.lblProduct.Text = "Product";
            this.lblProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProduct
            // 
            this.txtProduct.Location = new System.Drawing.Point(366, 13);
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Size = new System.Drawing.Size(180, 27);
            this.txtProduct.TabIndex = 3;
            // 
            // lblProjectInfo
            // 
            this.lblProjectInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProjectInfo.ForeColor = System.Drawing.Color.Crimson;
            this.lblProjectInfo.Location = new System.Drawing.Point(552, 10);
            this.lblProjectInfo.Name = "lblProjectInfo";
            this.lblProjectInfo.Size = new System.Drawing.Size(520, 38);
            this.lblProjectInfo.TabIndex = 4;
            this.lblProjectInfo.Text = "PROJECT: NONE\nMETER: NONE";
            this.lblProjectInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvSlip
            // 
            this.dgvSlip.AllowUserToAddRows = false;
            this.dgvSlip.AllowUserToDeleteRows = false;
            this.dgvSlip.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSlip.BackgroundColor = System.Drawing.Color.White;
            this.dgvSlip.ColumnHeadersHeight = 38;
            this.dgvSlip.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSN,
            this.colMaterialDescription,
            this.colIdentification,
            this.colBomQuantity,
            this.colUom,
            this.colRequiredQuantity,
            this.colQuantityIssued,
            this.colRemark,
            this.colComponentId,
            this.colSlipDetailId});
            this.dgvSlip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSlip.EnableHeadersVisualStyles = false;
            this.dgvSlip.Location = new System.Drawing.Point(3, 243);
            this.dgvSlip.Name = "dgvSlip";
            this.dgvSlip.RowHeadersVisible = false;
            this.dgvSlip.RowHeadersWidth = 51;
            this.dgvSlip.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSlip.Size = new System.Drawing.Size(1244, 466);
            this.dgvSlip.TabIndex = 3;
            this.dgvSlip.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSlip_CellEndEdit);
            this.dgvSlip.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvSlip_DataError);
            // 
            // colSN
            // 
            this.colSN.FillWeight = 7F;
            this.colSN.HeaderText = "S.No.";
            this.colSN.MinimumWidth = 6;
            this.colSN.Name = "colSN";
            this.colSN.ReadOnly = true;
            // 
            // colMaterialDescription
            // 
            this.colMaterialDescription.FillWeight = 26F;
            this.colMaterialDescription.HeaderText = "Material Description";
            this.colMaterialDescription.MinimumWidth = 6;
            this.colMaterialDescription.Name = "colMaterialDescription";
            this.colMaterialDescription.ReadOnly = true;
            // 
            // colIdentification
            // 
            this.colIdentification.FillWeight = 22F;
            this.colIdentification.HeaderText = "Identification";
            this.colIdentification.MinimumWidth = 6;
            this.colIdentification.Name = "colIdentification";
            this.colIdentification.ReadOnly = true;
            // 
            // colBomQuantity
            // 
            this.colBomQuantity.FillWeight = 10F;
            this.colBomQuantity.HeaderText = "BOM Qty";
            this.colBomQuantity.MinimumWidth = 6;
            this.colBomQuantity.Name = "colBomQuantity";
            // 
            // colUom
            // 
            this.colUom.FillWeight = 8F;
            this.colUom.HeaderText = "UOM";
            this.colUom.MinimumWidth = 6;
            this.colUom.Name = "colUom";
            this.colUom.ReadOnly = true;
            // 
            // colRequiredQuantity
            // 
            this.colRequiredQuantity.FillWeight = 12F;
            this.colRequiredQuantity.HeaderText = "Required Qty";
            this.colRequiredQuantity.MinimumWidth = 6;
            this.colRequiredQuantity.Name = "colRequiredQuantity";
            this.colRequiredQuantity.ReadOnly = true;
            // 
            // colQuantityIssued
            // 
            this.colQuantityIssued.FillWeight = 12F;
            this.colQuantityIssued.HeaderText = "Qty Issued";
            this.colQuantityIssued.MinimumWidth = 6;
            this.colQuantityIssued.Name = "colQuantityIssued";
            // 
            // colRemark
            // 
            this.colRemark.FillWeight = 18F;
            this.colRemark.HeaderText = "Remark";
            this.colRemark.MinimumWidth = 6;
            this.colRemark.Name = "colRemark";
            // 
            // colComponentId
            // 
            this.colComponentId.HeaderText = "ComponentId";
            this.colComponentId.MinimumWidth = 6;
            this.colComponentId.Name = "colComponentId";
            this.colComponentId.Visible = false;
            // 
            // colSlipDetailId
            // 
            this.colSlipDetailId.HeaderText = "SlipDetailId";
            this.colSlipDetailId.MinimumWidth = 6;
            this.colSlipDetailId.Name = "colSlipDetailId";
            this.colSlipDetailId.Visible = false;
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
            this.bottomButtons.Location = new System.Drawing.Point(3, 715);
            this.bottomButtons.Name = "bottomButtons";
            this.bottomButtons.Padding = new System.Windows.Forms.Padding(12, 10, 18, 8);
            this.bottomButtons.Size = new System.Drawing.Size(1244, 62);
            this.bottomButtons.TabIndex = 4;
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
            this.btnBack.Location = new System.Drawing.Point(1124, 12);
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
            this.btnMail.Location = new System.Drawing.Point(1016, 12);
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
            this.btnDownload.Location = new System.Drawing.Point(888, 12);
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
            this.btnFinalSave.Location = new System.Drawing.Point(760, 12);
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
            this.btnSave.Location = new System.Drawing.Point(642, 12);
            this.btnSave.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 44);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // RequisitionSlipForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 780);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1150, 680);
            this.Name = "RequisitionSlipForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LAN Technologies - Material Requisition Slip";
            this.Shown += new System.EventHandler(this.RequisitionSlipForm_Shown);
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.infoLayout.ResumeLayout(false);
            this.projectPanel.ResumeLayout(false);
            this.projectPanel.PerformLayout();
            this.slipPanel.ResumeLayout(false);
            this.slipPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKitQty)).EndInit();
            this.detailPanel.ResumeLayout(false);
            this.detailPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlip)).EndInit();
            this.bottomButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}