using System;
using System.Drawing;
using System.Windows.Forms;

namespace lanloginpage
{
    partial class MechBOMForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel rootLayout;
        private Panel headerPanel;
        private Label lblHeading;
        private Label lblSubHeading;

        private SplitContainer mainSplit;
        private Panel leftPanel;

        private GroupBox grpProjectWorkspace;
        private Label lblProjectName;
        private TextBox txtProjectName;
        private Label lblMeterLine;
        private TextBox txtMeterLine;
        private Button btnNew;
        private Button btnRecall;

        private GroupBox grpComponentCatalog;
        private Label lblSearch;
        private TextBox txtSearch;
        private ListBox lstComponents;
        private Label lblPartName;
        private TextBox txtPartName;
        private Label lblIdentification;
        private TextBox txtIdentification;
        private Label lblRemark;
        private TextBox txtRemark;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnSavePartGlobally;
        private Button btnAddComponentToBom;

        private Panel workspacePanel;
        private Label lblActiveWorkspace;
        private DataGridView dgvBom;

        private DataGridViewCheckBoxColumn colSelect;
        private DataGridViewTextBoxColumn colSN;
        private DataGridViewTextBoxColumn colPartName;
        private DataGridViewTextBoxColumn colIdentification;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colRemark;
        private DataGridViewTextBoxColumn colComponentId;
        private DataGridViewTextBoxColumn colUom;

        private Panel bottomPanel;
        private FlowLayoutPanel bottomButtons;
        private Button btnSimpleSave;
        private Button btnFinalSave;
        private Button btnDownload;
        private Button btnMail;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MechBOMForm));
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSubHeading = new System.Windows.Forms.Label();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.grpComponentCatalog = new System.Windows.Forms.GroupBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lstComponents = new System.Windows.Forms.ListBox();
            this.lblPartName = new System.Windows.Forms.Label();
            this.txtPartName = new System.Windows.Forms.TextBox();
            this.lblIdentification = new System.Windows.Forms.Label();
            this.txtIdentification = new System.Windows.Forms.TextBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnSavePartGlobally = new System.Windows.Forms.Button();
            this.btnAddComponentToBom = new System.Windows.Forms.Button();
            this.grpProjectWorkspace = new System.Windows.Forms.GroupBox();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.lblMeterLine = new System.Windows.Forms.Label();
            this.txtMeterLine = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnRecall = new System.Windows.Forms.Button();
            this.workspacePanel = new System.Windows.Forms.Panel();
            this.dgvBom = new System.Windows.Forms.DataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colSN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdentification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComponentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblActiveWorkspace = new System.Windows.Forms.Label();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.bottomButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnMail = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnFinalSave = new System.Windows.Forms.Button();
            this.btnSimpleSave = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.grpComponentCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpProjectWorkspace.SuspendLayout();
            this.workspacePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBom)).BeginInit();
            this.bottomPanel.SuspendLayout();
            this.bottomButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.mainSplit, 0, 1);
            this.rootLayout.Controls.Add(this.bottomPanel, 0, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.rootLayout.Size = new System.Drawing.Size(1384, 821);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(72)))));
            this.headerPanel.Controls.Add(this.pictureBox1);
            this.headerPanel.Controls.Add(this.lblHeading);
            this.headerPanel.Controls.Add(this.lblSubHeading);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1384, 96);
            this.headerPanel.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(161, 16);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(656, 47);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Engineering: Mechanical BOM Console";
            // 
            // lblSubHeading
            // 
            this.lblSubHeading.AutoSize = true;
            this.lblSubHeading.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(207)))), ((int)(((byte)(225)))));
            this.lblSubHeading.Location = new System.Drawing.Point(164, 59);
            this.lblSubHeading.Name = "lblSubHeading";
            this.lblSubHeading.Size = new System.Drawing.Size(451, 21);
            this.lblSubHeading.TabIndex = 2;
            this.lblSubHeading.Text = "Project configuration, component control and final BOM archive";
            // 
            // mainSplit
            // 
            this.mainSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(225)))));
            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mainSplit.Location = new System.Drawing.Point(0, 96);
            this.mainSplit.Margin = new System.Windows.Forms.Padding(0);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.leftPanel);
            this.mainSplit.Panel1MinSize = 0;
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.workspacePanel);
            this.mainSplit.Panel2MinSize = 0;
            this.mainSplit.Size = new System.Drawing.Size(1384, 649);
            this.mainSplit.SplitterDistance = 350;
            this.mainSplit.SplitterWidth = 5;
            this.mainSplit.TabIndex = 1;
            // 
            // leftPanel
            // 
            this.leftPanel.AutoScroll = true;
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(243)))), ((int)(((byte)(247)))));
            this.leftPanel.Controls.Add(this.grpComponentCatalog);
            this.leftPanel.Controls.Add(this.grpProjectWorkspace);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(14);
            this.leftPanel.Size = new System.Drawing.Size(350, 649);
            this.leftPanel.TabIndex = 0;
            // 
            // grpComponentCatalog
            // 
            this.grpComponentCatalog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpComponentCatalog.BackColor = System.Drawing.Color.White;
            this.grpComponentCatalog.Controls.Add(this.lblSearch);
            this.grpComponentCatalog.Controls.Add(this.txtSearch);
            this.grpComponentCatalog.Controls.Add(this.lstComponents);
            this.grpComponentCatalog.Controls.Add(this.lblPartName);
            this.grpComponentCatalog.Controls.Add(this.txtPartName);
            this.grpComponentCatalog.Controls.Add(this.lblIdentification);
            this.grpComponentCatalog.Controls.Add(this.txtIdentification);
            this.grpComponentCatalog.Controls.Add(this.lblRemark);
            this.grpComponentCatalog.Controls.Add(this.txtRemark);
            this.grpComponentCatalog.Controls.Add(this.lblQuantity);
            this.grpComponentCatalog.Controls.Add(this.nudQuantity);
            this.grpComponentCatalog.Controls.Add(this.btnSavePartGlobally);
            this.grpComponentCatalog.Controls.Add(this.btnAddComponentToBom);
            this.grpComponentCatalog.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpComponentCatalog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(56)))), ((int)(((byte)(77)))));
            this.grpComponentCatalog.Location = new System.Drawing.Point(14, 204);
            this.grpComponentCatalog.Name = "grpComponentCatalog";
            this.grpComponentCatalog.Padding = new System.Windows.Forms.Padding(12);
            this.grpComponentCatalog.Size = new System.Drawing.Size(465, 480);
            this.grpComponentCatalog.TabIndex = 0;
            this.grpComponentCatalog.TabStop = false;
            this.grpComponentCatalog.Text = "Component Catalog Master File";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSearch.Location = new System.Drawing.Point(16, 36);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(60, 21);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(119, 32);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(327, 29);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lstComponents
            // 
            this.lstComponents.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstComponents.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstComponents.FormattingEnabled = true;
            this.lstComponents.ItemHeight = 20;
            this.lstComponents.Location = new System.Drawing.Point(119, 62);
            this.lstComponents.Name = "lstComponents";
            this.lstComponents.Size = new System.Drawing.Size(327, 64);
            this.lstComponents.TabIndex = 2;
            this.lstComponents.SelectedIndexChanged += new System.EventHandler(this.lstComponents_SelectedIndexChanged);
            // 
            // lblPartName
            // 
            this.lblPartName.AutoSize = true;
            this.lblPartName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPartName.Location = new System.Drawing.Point(16, 146);
            this.lblPartName.Name = "lblPartName";
            this.lblPartName.Size = new System.Drawing.Size(83, 21);
            this.lblPartName.TabIndex = 3;
            this.lblPartName.Text = "Part name:";
            // 
            // txtPartName
            // 
            this.txtPartName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPartName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPartName.Location = new System.Drawing.Point(119, 142);
            this.txtPartName.MaxLength = 100;
            this.txtPartName.Name = "txtPartName";
            this.txtPartName.Size = new System.Drawing.Size(327, 29);
            this.txtPartName.TabIndex = 4;
            // 
            // lblIdentification
            // 
            this.lblIdentification.AutoSize = true;
            this.lblIdentification.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblIdentification.Location = new System.Drawing.Point(16, 186);
            this.lblIdentification.Name = "lblIdentification";
            this.lblIdentification.Size = new System.Drawing.Size(103, 21);
            this.lblIdentification.TabIndex = 5;
            this.lblIdentification.Text = "Identification:";
            // 
            // txtIdentification
            // 
            this.txtIdentification.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdentification.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIdentification.Location = new System.Drawing.Point(119, 182);
            this.txtIdentification.MaxLength = 500;
            this.txtIdentification.Name = "txtIdentification";
            this.txtIdentification.Size = new System.Drawing.Size(327, 29);
            this.txtIdentification.TabIndex = 6;
            // 
            // lblRemark
            // 
            this.lblRemark.AutoSize = true;
            this.lblRemark.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRemark.Location = new System.Drawing.Point(16, 228);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(67, 21);
            this.lblRemark.TabIndex = 7;
            this.lblRemark.Text = "Remark:";
            // 
            // txtRemark
            // 
            this.txtRemark.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRemark.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRemark.Location = new System.Drawing.Point(119, 222);
            this.txtRemark.MaxLength = 500;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(327, 54);
            this.txtRemark.TabIndex = 8;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblQuantity.Location = new System.Drawing.Point(16, 294);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(73, 21);
            this.lblQuantity.TabIndex = 9;
            this.lblQuantity.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudQuantity.Location = new System.Drawing.Point(119, 290);
            this.nudQuantity.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(110, 29);
            this.nudQuantity.TabIndex = 10;
            this.nudQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnSavePartGlobally
            // 
            this.btnSavePartGlobally.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSavePartGlobally.BackColor = System.Drawing.Color.DimGray;
            this.btnSavePartGlobally.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePartGlobally.FlatAppearance.BorderSize = 0;
            this.btnSavePartGlobally.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePartGlobally.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSavePartGlobally.ForeColor = System.Drawing.Color.White;
            this.btnSavePartGlobally.Location = new System.Drawing.Point(16, 334);
            this.btnSavePartGlobally.Name = "btnSavePartGlobally";
            this.btnSavePartGlobally.Size = new System.Drawing.Size(430, 42);
            this.btnSavePartGlobally.TabIndex = 11;
            this.btnSavePartGlobally.Text = "Save Part Globally";
            this.btnSavePartGlobally.UseVisualStyleBackColor = false;
            this.btnSavePartGlobally.Click += new System.EventHandler(this.btnSavePartGlobally_Click);
            // 
            // btnAddComponentToBom
            // 
            this.btnAddComponentToBom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddComponentToBom.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAddComponentToBom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddComponentToBom.FlatAppearance.BorderSize = 0;
            this.btnAddComponentToBom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddComponentToBom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddComponentToBom.ForeColor = System.Drawing.Color.White;
            this.btnAddComponentToBom.Location = new System.Drawing.Point(16, 390);
            this.btnAddComponentToBom.Name = "btnAddComponentToBom";
            this.btnAddComponentToBom.Size = new System.Drawing.Size(430, 46);
            this.btnAddComponentToBom.TabIndex = 12;
            this.btnAddComponentToBom.Text = "+ Add Component to BOM";
            this.btnAddComponentToBom.UseVisualStyleBackColor = false;
            this.btnAddComponentToBom.Click += new System.EventHandler(this.btnAddComponentToBom_Click);
            // 
            // grpProjectWorkspace
            // 
            this.grpProjectWorkspace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpProjectWorkspace.BackColor = System.Drawing.Color.White;
            this.grpProjectWorkspace.Controls.Add(this.lblProjectName);
            this.grpProjectWorkspace.Controls.Add(this.txtProjectName);
            this.grpProjectWorkspace.Controls.Add(this.lblMeterLine);
            this.grpProjectWorkspace.Controls.Add(this.txtMeterLine);
            this.grpProjectWorkspace.Controls.Add(this.btnNew);
            this.grpProjectWorkspace.Controls.Add(this.btnRecall);
            this.grpProjectWorkspace.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpProjectWorkspace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(56)))), ((int)(((byte)(77)))));
            this.grpProjectWorkspace.Location = new System.Drawing.Point(14, 14);
            this.grpProjectWorkspace.Name = "grpProjectWorkspace";
            this.grpProjectWorkspace.Padding = new System.Windows.Forms.Padding(12);
            this.grpProjectWorkspace.Size = new System.Drawing.Size(465, 176);
            this.grpProjectWorkspace.TabIndex = 1;
            this.grpProjectWorkspace.TabStop = false;
            this.grpProjectWorkspace.Text = "Project Workspace Engine";
            // 
            // lblProjectName
            // 
            this.lblProjectName.AutoSize = true;
            this.lblProjectName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProjectName.Location = new System.Drawing.Point(16, 39);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(107, 21);
            this.lblProjectName.TabIndex = 0;
            this.lblProjectName.Text = "Project Name:";
            // 
            // txtProjectName
            // 
            this.txtProjectName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtProjectName.Location = new System.Drawing.Point(125, 35);
            this.txtProjectName.MaxLength = 200;
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(321, 29);
            this.txtProjectName.TabIndex = 1;
            // 
            // lblMeterLine
            // 
            this.lblMeterLine.AutoSize = true;
            this.lblMeterLine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMeterLine.Location = new System.Drawing.Point(16, 79);
            this.lblMeterLine.Name = "lblMeterLine";
            this.lblMeterLine.Size = new System.Drawing.Size(87, 21);
            this.lblMeterLine.TabIndex = 2;
            this.lblMeterLine.Text = "Meter Line:";
            // 
            // txtMeterLine
            // 
            this.txtMeterLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMeterLine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMeterLine.Location = new System.Drawing.Point(125, 75);
            this.txtMeterLine.MaxLength = 100;
            this.txtMeterLine.Name = "txtMeterLine";
            this.txtMeterLine.Size = new System.Drawing.Size(321, 29);
            this.txtMeterLine.TabIndex = 3;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(139)))), ((int)(((byte)(38)))));
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(16, 122);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(101, 36);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "Add New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnRecall
            // 
            this.btnRecall.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRecall.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecall.FlatAppearance.BorderSize = 0;
            this.btnRecall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecall.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRecall.ForeColor = System.Drawing.Color.White;
            this.btnRecall.Location = new System.Drawing.Point(125, 122);
            this.btnRecall.Name = "btnRecall";
            this.btnRecall.Size = new System.Drawing.Size(101, 36);
            this.btnRecall.TabIndex = 5;
            this.btnRecall.Text = "Recall";
            this.btnRecall.UseVisualStyleBackColor = false;
            this.btnRecall.Click += new System.EventHandler(this.btnRecall_Click);
            // 
            // workspacePanel
            // 
            this.workspacePanel.BackColor = System.Drawing.Color.White;
            this.workspacePanel.Controls.Add(this.dgvBom);
            this.workspacePanel.Controls.Add(this.lblActiveWorkspace);
            this.workspacePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspacePanel.Location = new System.Drawing.Point(0, 0);
            this.workspacePanel.Name = "workspacePanel";
            this.workspacePanel.Padding = new System.Windows.Forms.Padding(14);
            this.workspacePanel.Size = new System.Drawing.Size(1029, 649);
            this.workspacePanel.TabIndex = 0;
            // 
            // dgvBom
            // 
            this.dgvBom.AllowUserToAddRows = false;
            this.dgvBom.AllowUserToDeleteRows = false;
            this.dgvBom.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.dgvBom.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBom.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBom.BackgroundColor = System.Drawing.Color.White;
            this.dgvBom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvBom.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBom.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(75)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(75)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBom.ColumnHeadersHeight = 42;
            this.dgvBom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect,
            this.colSN,
            this.colPartName,
            this.colIdentification,
            this.colQuantity,
            this.colRemark,
            this.colComponentId,
            this.colUom});
            this.dgvBom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBom.EnableHeadersVisualStyles = false;
            this.dgvBom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvBom.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(223)))), ((int)(((byte)(231)))));
            this.dgvBom.Location = new System.Drawing.Point(14, 57);
            this.dgvBom.Name = "dgvBom";
            this.dgvBom.RowHeadersVisible = false;
            this.dgvBom.RowHeadersWidth = 51;
            this.dgvBom.RowTemplate.Height = 34;
            this.dgvBom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBom.Size = new System.Drawing.Size(1001, 578);
            this.dgvBom.TabIndex = 0;
            this.dgvBom.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBom_CellContentClick);
            this.dgvBom.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBom_CellEndEdit);
            this.dgvBom.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvBom_CellValidating);
            this.dgvBom.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvBom_CurrentCellDirtyStateChanged);
            this.dgvBom.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvBom_DataError);
            this.dgvBom.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvBom_KeyDown);
            // 
            // colSelect
            // 
            this.colSelect.FillWeight = 8F;
            this.colSelect.HeaderText = "Select";
            this.colSelect.MinimumWidth = 55;
            this.colSelect.Name = "colSelect";
            // 
            // colSN
            // 
            this.colSN.FillWeight = 8F;
            this.colSN.HeaderText = "S.N";
            this.colSN.MinimumWidth = 50;
            this.colSN.Name = "colSN";
            this.colSN.ReadOnly = true;
            // 
            // colPartName
            // 
            this.colPartName.FillWeight = 20F;
            this.colPartName.HeaderText = "Part name";
            this.colPartName.MinimumWidth = 120;
            this.colPartName.Name = "colPartName";
            this.colPartName.ReadOnly = true;
            // 
            // colIdentification
            // 
            this.colIdentification.FillWeight = 31F;
            this.colIdentification.HeaderText = "Identification";
            this.colIdentification.MinimumWidth = 170;
            this.colIdentification.Name = "colIdentification";
            this.colIdentification.ReadOnly = true;
            // 
            // colQuantity
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "0";
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            this.colQuantity.FillWeight = 13F;
            this.colQuantity.HeaderText = "Quantity";
            this.colQuantity.MinimumWidth = 85;
            this.colQuantity.Name = "colQuantity";
            // 
            // colRemark
            // 
            this.colRemark.FillWeight = 28F;
            this.colRemark.HeaderText = "Remark";
            this.colRemark.MinimumWidth = 150;
            this.colRemark.Name = "colRemark";
            // 
            // colComponentId
            // 
            this.colComponentId.HeaderText = "ComponentId";
            this.colComponentId.MinimumWidth = 6;
            this.colComponentId.Name = "colComponentId";
            this.colComponentId.Visible = false;
            // 
            // colUom
            // 
            this.colUom.HeaderText = "UOM";
            this.colUom.MinimumWidth = 6;
            this.colUom.Name = "colUom";
            this.colUom.Visible = false;
            // 
            // lblActiveWorkspace
            // 
            this.lblActiveWorkspace.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActiveWorkspace.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblActiveWorkspace.ForeColor = System.Drawing.Color.Crimson;
            this.lblActiveWorkspace.Location = new System.Drawing.Point(14, 14);
            this.lblActiveWorkspace.Name = "lblActiveWorkspace";
            this.lblActiveWorkspace.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblActiveWorkspace.Size = new System.Drawing.Size(1001, 43);
            this.lblActiveWorkspace.TabIndex = 1;
            this.lblActiveWorkspace.Text = "ACTIVE WORKSPACE: NO PROJECT TARGET";
            this.lblActiveWorkspace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bottomPanel
            // 
            this.bottomPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(72)))));
            this.bottomPanel.Controls.Add(this.bottomButtons);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottomPanel.Location = new System.Drawing.Point(0, 745);
            this.bottomPanel.Margin = new System.Windows.Forms.Padding(0);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(14, 12, 18, 10);
            this.bottomPanel.Size = new System.Drawing.Size(1384, 76);
            this.bottomPanel.TabIndex = 2;
            // 
            // bottomButtons
            // 
            this.bottomButtons.AutoSize = true;
            this.bottomButtons.Controls.Add(this.btnBack);
            this.bottomButtons.Controls.Add(this.btnMail);
            this.bottomButtons.Controls.Add(this.btnDownload);
            this.bottomButtons.Controls.Add(this.btnFinalSave);
            this.bottomButtons.Controls.Add(this.btnSimpleSave);
            this.bottomButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.bottomButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.bottomButtons.Location = new System.Drawing.Point(786, 12);
            this.bottomButtons.Name = "bottomButtons";
            this.bottomButtons.Size = new System.Drawing.Size(580, 54);
            this.bottomButtons.TabIndex = 0;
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
            this.btnBack.Location = new System.Drawing.Point(490, 2);
            this.btnBack.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 46);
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
            this.btnMail.Location = new System.Drawing.Point(382, 2);
            this.btnMail.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnMail.Name = "btnMail";
            this.btnMail.Size = new System.Drawing.Size(100, 46);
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
            this.btnDownload.Location = new System.Drawing.Point(254, 2);
            this.btnDownload.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(120, 46);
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
            this.btnFinalSave.Location = new System.Drawing.Point(126, 2);
            this.btnFinalSave.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnFinalSave.Name = "btnFinalSave";
            this.btnFinalSave.Size = new System.Drawing.Size(120, 46);
            this.btnFinalSave.TabIndex = 3;
            this.btnFinalSave.Text = "Final Save";
            this.btnFinalSave.UseVisualStyleBackColor = false;
            this.btnFinalSave.Click += new System.EventHandler(this.btnFinalSave_Click);
            // 
            // btnSimpleSave
            // 
            this.btnSimpleSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(139)))), ((int)(((byte)(38)))));
            this.btnSimpleSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimpleSave.FlatAppearance.BorderSize = 0;
            this.btnSimpleSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimpleSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSimpleSave.ForeColor = System.Drawing.Color.White;
            this.btnSimpleSave.Location = new System.Drawing.Point(8, 2);
            this.btnSimpleSave.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnSimpleSave.Name = "btnSimpleSave";
            this.btnSimpleSave.Size = new System.Drawing.Size(110, 46);
            this.btnSimpleSave.TabIndex = 4;
            this.btnSimpleSave.Text = "Simple Save";
            this.btnSimpleSave.UseVisualStyleBackColor = false;
            this.btnSimpleSave.Click += new System.EventHandler(this.btnSimpleSave_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(155, 87);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // MechBOMForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(243)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1384, 821);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1120, 680);
            this.Name = "MechBOMForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LAN Technologies - Bill of Materials Control Station";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MechBOMForm_Load);
            this.Shown += new System.EventHandler(this.MechBOMForm_Shown);
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.grpComponentCatalog.ResumeLayout(false);
            this.grpComponentCatalog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpProjectWorkspace.ResumeLayout(false);
            this.grpProjectWorkspace.PerformLayout();
            this.workspacePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBom)).EndInit();
            this.bottomPanel.ResumeLayout(false);
            this.bottomPanel.PerformLayout();
            this.bottomButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private PictureBox pictureBox1;
    }
}