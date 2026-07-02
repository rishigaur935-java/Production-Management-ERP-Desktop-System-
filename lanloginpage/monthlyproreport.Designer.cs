namespace lanloginpage
{
    partial class monthlyproreport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(monthlyproreport));
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.btnGlobalBack = new System.Windows.Forms.Button();
            this.panelControlHeaderBar = new System.Windows.Forms.Panel();
            this.btnGlobalMail = new System.Windows.Forms.Button();
            this.btnGlobalDownload = new System.Windows.Forms.Button();
            this.btnFullFinalSave = new System.Windows.Forms.Button();
            this.btnShowTable = new System.Windows.Forms.Button();
            this.txtShowProjectQuery = new System.Windows.Forms.TextBox();
            this.lblShowQuery = new System.Windows.Forms.Label();
            this.btnAddTable = new System.Windows.Forms.Button();
            this.flowLayoutPanelContainer = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.panelControlHeaderBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(320, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(498, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Monthly Production Report";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Location = new System.Drawing.Point(20, 12);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(280, 70);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop = false;
            // 
            // btnGlobalBack
            // 
            this.btnGlobalBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGlobalBack.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnGlobalBack.Location = new System.Drawing.Point(1450, 25);
            this.btnGlobalBack.Name = "btnGlobalBack";
            this.btnGlobalBack.Size = new System.Drawing.Size(100, 40);
            this.btnGlobalBack.TabIndex = 2;
            this.btnGlobalBack.Text = "← Back";
            this.btnGlobalBack.UseVisualStyleBackColor = true;
            this.btnGlobalBack.Click += new System.EventHandler(this.btnGlobalBack_Click);
            // 
            // panelControlHeaderBar
            // 
            this.panelControlHeaderBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControlHeaderBar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelControlHeaderBar.Controls.Add(this.btnGlobalMail);
            this.panelControlHeaderBar.Controls.Add(this.btnGlobalDownload);
            this.panelControlHeaderBar.Controls.Add(this.btnFullFinalSave);
            this.panelControlHeaderBar.Controls.Add(this.btnShowTable);
            this.panelControlHeaderBar.Controls.Add(this.txtShowProjectQuery);
            this.panelControlHeaderBar.Controls.Add(this.lblShowQuery);
            this.panelControlHeaderBar.Controls.Add(this.btnAddTable);
            this.panelControlHeaderBar.Location = new System.Drawing.Point(20, 100);
            this.panelControlHeaderBar.Name = "panelControlHeaderBar";
            this.panelControlHeaderBar.Size = new System.Drawing.Size(1530, 60);
            this.panelControlHeaderBar.TabIndex = 3;
            // 
            // btnGlobalMail
            // 
            this.btnGlobalMail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGlobalMail.BackColor = System.Drawing.Color.DarkBlue;
            this.btnGlobalMail.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGlobalMail.ForeColor = System.Drawing.Color.White;
            this.btnGlobalMail.Location = new System.Drawing.Point(1155, 12);
            this.btnGlobalMail.Name = "btnGlobalMail";
            this.btnGlobalMail.Size = new System.Drawing.Size(160, 35);
            this.btnGlobalMail.TabIndex = 5;
            this.btnGlobalMail.Text = "✉ Mail Full";
            this.btnGlobalMail.UseVisualStyleBackColor = false;
            this.btnGlobalMail.Click += new System.EventHandler(this.btnGlobalMail_Click);
            // 
            // btnGlobalDownload
            // 
            this.btnGlobalDownload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGlobalDownload.BackColor = System.Drawing.Color.DarkGreen;
            this.btnGlobalDownload.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGlobalDownload.ForeColor = System.Drawing.Color.White;
            this.btnGlobalDownload.Location = new System.Drawing.Point(1325, 12);
            this.btnGlobalDownload.Name = "btnGlobalDownload";
            this.btnGlobalDownload.Size = new System.Drawing.Size(185, 35);
            this.btnGlobalDownload.TabIndex = 4;
            this.btnGlobalDownload.Text = "📥 Download Full";
            this.btnGlobalDownload.UseVisualStyleBackColor = false;
            this.btnGlobalDownload.Click += new System.EventHandler(this.btnGlobalDownload_Click);
            // 
            // btnFullFinalSave
            // 
            this.btnFullFinalSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFullFinalSave.BackColor = System.Drawing.Color.Maroon;
            this.btnFullFinalSave.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFullFinalSave.ForeColor = System.Drawing.Color.White;
            this.btnFullFinalSave.Location = new System.Drawing.Point(975, 12);
            this.btnFullFinalSave.Name = "btnFullFinalSave";
            this.btnFullFinalSave.Size = new System.Drawing.Size(170, 35);
            this.btnFullFinalSave.TabIndex = 7;
            this.btnFullFinalSave.Text = "Full Final Save";
            this.btnFullFinalSave.UseVisualStyleBackColor = false;
            this.btnFullFinalSave.Click += new System.EventHandler(this.btnFullFinalSave_Click);
            // 
            // btnShowTable
            // 
            this.btnShowTable.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnShowTable.Location = new System.Drawing.Point(600, 12);
            this.btnShowTable.Name = "btnShowTable";
            this.btnShowTable.Size = new System.Drawing.Size(100, 35);
            this.btnShowTable.TabIndex = 3;
            this.btnShowTable.Text = "Search";
            this.btnShowTable.UseVisualStyleBackColor = true;
            this.btnShowTable.Click += new System.EventHandler(this.btnShowTable_Click);
            // 
            // txtShowProjectQuery
            // 
            this.txtShowProjectQuery.Font = new System.Drawing.Font("Arial", 10F);
            this.txtShowProjectQuery.Location = new System.Drawing.Point(370, 16);
            this.txtShowProjectQuery.Name = "txtShowProjectQuery";
            this.txtShowProjectQuery.Size = new System.Drawing.Size(220, 27);
            this.txtShowProjectQuery.TabIndex = 2;
            // 
            // lblShowQuery
            // 
            this.lblShowQuery.AutoSize = true;
            this.lblShowQuery.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblShowQuery.Location = new System.Drawing.Point(210, 20);
            this.lblShowQuery.Name = "lblShowQuery";
            this.lblShowQuery.Size = new System.Drawing.Size(155, 19);
            this.lblShowQuery.TabIndex = 1;
            this.lblShowQuery.Text = "Recall/Show Table:";
            // 
            // btnAddTable
            // 
            this.btnAddTable.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddTable.Location = new System.Drawing.Point(15, 12);
            this.btnAddTable.Name = "btnAddTable";
            this.btnAddTable.Size = new System.Drawing.Size(160, 35);
            this.btnAddTable.TabIndex = 0;
            this.btnAddTable.Text = "➕ Add New";
            this.btnAddTable.UseVisualStyleBackColor = true;
            this.btnAddTable.Click += new System.EventHandler(this.btnAddTable_Click);
            // 
            // flowLayoutPanelContainer
            // 
            this.flowLayoutPanelContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelContainer.AutoScroll = true;
            this.flowLayoutPanelContainer.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanelContainer.Location = new System.Drawing.Point(20, 180);
            this.flowLayoutPanelContainer.Name = "flowLayoutPanelContainer";
            this.flowLayoutPanelContainer.Size = new System.Drawing.Size(1530, 800);
            this.flowLayoutPanelContainer.TabIndex = 4;
            // 
            // monthlyproreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1582, 1005);
            this.Controls.Add(this.flowLayoutPanelContainer);
            this.Controls.Add(this.panelControlHeaderBar);
            this.Controls.Add(this.btnGlobalBack);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.lblTitle);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "monthlyproreport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consolidated Form Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.monthlyproreport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.panelControlHeaderBar.ResumeLayout(false);
            this.panelControlHeaderBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Button btnGlobalBack;
        private System.Windows.Forms.Panel panelControlHeaderBar;
        private System.Windows.Forms.Button btnAddTable;
        private System.Windows.Forms.Label lblShowQuery;
        private System.Windows.Forms.TextBox txtShowProjectQuery;
        private System.Windows.Forms.Button btnShowTable;
        private System.Windows.Forms.Button btnFullFinalSave;
        private System.Windows.Forms.Button btnGlobalDownload;
        private System.Windows.Forms.Button btnGlobalMail;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContainer;
    }
}