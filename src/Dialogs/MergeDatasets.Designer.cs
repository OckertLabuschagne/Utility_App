namespace Utilities.Dialogs
{
    partial class MergeDatasets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MergeDatasets));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAddFileDataset = new System.Windows.Forms.ToolStripButton();
            this.tsbtnAddDatabaseDataset = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSaveData = new System.Windows.Forms.ToolStripButton();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tcData = new System.Windows.Forms.TabControl();
            this.tpMergeDataset = new System.Windows.Forms.TabPage();
            this.dgvMerged = new System.Windows.Forms.DataGridView();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.tsbtnMerge = new System.Windows.Forms.ToolStripButton();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tcColumns = new System.Windows.Forms.TabControl();
            this.tpMergeSpec = new System.Windows.Forms.TabPage();
            this.dgvSpecifications = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgvJoins = new System.Windows.Forms.DataGridView();
            this.colPrimaryColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colForeignDataset = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colForeignColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbxMaster = new System.Windows.Forms.ComboBox();
            this.tsbtnRemoveDataset = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tcData.SuspendLayout();
            this.tpMergeDataset.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMerged)).BeginInit();
            this.toolStrip2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tcColumns.SuspendLayout();
            this.tpMergeSpec.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecifications)).BeginInit();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJoins)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddFileDataset,
            this.tsbtnAddDatabaseDataset,
            this.tsbtnRemoveDataset,
            this.toolStripSeparator1,
            this.tsbtnSaveData});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1162, 39);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnAddFileDataset
            // 
            this.tsbtnAddFileDataset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddFileDataset.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnAddFileDataset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddFileDataset.Name = "tsbtnAddFileDataset";
            this.tsbtnAddFileDataset.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddFileDataset.Text = "toolStripButton1";
            this.tsbtnAddFileDataset.Click += new System.EventHandler(this.tsbtnAddFileDataset_Click);
            // 
            // tsbtnAddDatabaseDataset
            // 
            this.tsbtnAddDatabaseDataset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddDatabaseDataset.Image = global::Utilities.Properties.Resources.DownloadDatabase_32;
            this.tsbtnAddDatabaseDataset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddDatabaseDataset.Name = "tsbtnAddDatabaseDataset";
            this.tsbtnAddDatabaseDataset.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddDatabaseDataset.Text = "toolStripButton2";
            this.tsbtnAddDatabaseDataset.Click += new System.EventHandler(this.tsbtnAddDatabaseDataset_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnSaveData
            // 
            this.tsbtnSaveData.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSaveData.Image = global::Utilities.Properties.Resources.SaveFile_32;
            this.tsbtnSaveData.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSaveData.Name = "tsbtnSaveData";
            this.tsbtnSaveData.Size = new System.Drawing.Size(36, 36);
            this.tsbtnSaveData.Text = "Save data to CSV";
            this.tsbtnSaveData.Click += new System.EventHandler(this.tsbtnSaveData_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 39);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1162, 720);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tcData);
            this.tabPage1.Controls.Add(this.splitter1);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1154, 694);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Merged Dataset";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tcData
            // 
            this.tcData.Controls.Add(this.tpMergeDataset);
            this.tcData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcData.Location = new System.Drawing.Point(484, 3);
            this.tcData.Name = "tcData";
            this.tcData.SelectedIndex = 0;
            this.tcData.Size = new System.Drawing.Size(667, 688);
            this.tcData.TabIndex = 3;
            this.tcData.SelectedIndexChanged += new System.EventHandler(this.tcData_SelectedIndexChanged);
            // 
            // tpMergeDataset
            // 
            this.tpMergeDataset.Controls.Add(this.dgvMerged);
            this.tpMergeDataset.Controls.Add(this.toolStrip2);
            this.tpMergeDataset.Location = new System.Drawing.Point(4, 22);
            this.tpMergeDataset.Name = "tpMergeDataset";
            this.tpMergeDataset.Padding = new System.Windows.Forms.Padding(3);
            this.tpMergeDataset.Size = new System.Drawing.Size(659, 662);
            this.tpMergeDataset.TabIndex = 0;
            this.tpMergeDataset.Text = "Merged Dataset";
            this.tpMergeDataset.UseVisualStyleBackColor = true;
            // 
            // dgvMerged
            // 
            this.dgvMerged.AllowUserToAddRows = false;
            this.dgvMerged.AllowUserToDeleteRows = false;
            this.dgvMerged.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMerged.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMerged.Location = new System.Drawing.Point(3, 42);
            this.dgvMerged.Name = "dgvMerged";
            this.dgvMerged.ReadOnly = true;
            this.dgvMerged.Size = new System.Drawing.Size(653, 617);
            this.dgvMerged.TabIndex = 1;
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnMerge});
            this.toolStrip2.Location = new System.Drawing.Point(3, 3);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(653, 39);
            this.toolStrip2.TabIndex = 0;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // tsbtnMerge
            // 
            this.tsbtnMerge.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnMerge.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnMerge.Image")));
            this.tsbtnMerge.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnMerge.Name = "tsbtnMerge";
            this.tsbtnMerge.Size = new System.Drawing.Size(36, 36);
            this.tsbtnMerge.Text = "Merge datasets";
            this.tsbtnMerge.Click += new System.EventHandler(this.tsbtnMerge_Click);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(481, 3);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 688);
            this.splitter1.TabIndex = 1;
            this.splitter1.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(478, 688);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Merged Configuration";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.tcColumns);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(3, 383);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(472, 302);
            this.groupBox5.TabIndex = 2;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Included Columns";
            // 
            // tcColumns
            // 
            this.tcColumns.Controls.Add(this.tpMergeSpec);
            this.tcColumns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcColumns.Location = new System.Drawing.Point(3, 16);
            this.tcColumns.Name = "tcColumns";
            this.tcColumns.SelectedIndex = 0;
            this.tcColumns.Size = new System.Drawing.Size(466, 283);
            this.tcColumns.TabIndex = 0;
            // 
            // tpMergeSpec
            // 
            this.tpMergeSpec.Controls.Add(this.dgvSpecifications);
            this.tpMergeSpec.Location = new System.Drawing.Point(4, 22);
            this.tpMergeSpec.Name = "tpMergeSpec";
            this.tpMergeSpec.Padding = new System.Windows.Forms.Padding(3);
            this.tpMergeSpec.Size = new System.Drawing.Size(458, 257);
            this.tpMergeSpec.TabIndex = 0;
            this.tpMergeSpec.Text = "Merge Specifications";
            this.tpMergeSpec.UseVisualStyleBackColor = true;
            // 
            // dgvSpecifications
            // 
            this.dgvSpecifications.AllowUserToAddRows = false;
            this.dgvSpecifications.AllowUserToDeleteRows = false;
            this.dgvSpecifications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpecifications.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.dgvSpecifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSpecifications.Location = new System.Drawing.Point(3, 3);
            this.dgvSpecifications.Name = "dgvSpecifications";
            this.dgvSpecifications.Size = new System.Drawing.Size(452, 251);
            this.dgvSpecifications.TabIndex = 0;
            this.dgvSpecifications.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSpecifications_CellEndEdit);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Dataset";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Column";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "Alias";
            this.Column3.Name = "Column3";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dgvJoins);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Location = new System.Drawing.Point(3, 58);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(472, 325);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Joins";
            // 
            // dgvJoins
            // 
            this.dgvJoins.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJoins.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPrimaryColumn,
            this.colForeignDataset,
            this.colForeignColumn});
            this.dgvJoins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJoins.Location = new System.Drawing.Point(3, 16);
            this.dgvJoins.Name = "dgvJoins";
            this.dgvJoins.Size = new System.Drawing.Size(466, 306);
            this.dgvJoins.TabIndex = 0;
            this.dgvJoins.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvJoins_CellEndEdit);
            this.dgvJoins.CurrentCellChanged += new System.EventHandler(this.dgvJoins_CurrentCellChanged);
            this.dgvJoins.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvJoins_RowsAdded);
            this.dgvJoins.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvJoins_RowsRemoved);
            // 
            // colPrimaryColumn
            // 
            this.colPrimaryColumn.HeaderText = "Primary Column";
            this.colPrimaryColumn.Name = "colPrimaryColumn";
            // 
            // colForeignDataset
            // 
            this.colForeignDataset.HeaderText = "Foreign Dataset";
            this.colForeignDataset.Name = "colForeignDataset";
            // 
            // colForeignColumn
            // 
            this.colForeignColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colForeignColumn.HeaderText = "Foreign Colomn";
            this.colForeignColumn.Name = "colForeignColumn";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmbxMaster);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(3, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(472, 42);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Primary Dataset";
            // 
            // cmbxMaster
            // 
            this.cmbxMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbxMaster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxMaster.FormattingEnabled = true;
            this.cmbxMaster.Location = new System.Drawing.Point(3, 16);
            this.cmbxMaster.Name = "cmbxMaster";
            this.cmbxMaster.Size = new System.Drawing.Size(466, 21);
            this.cmbxMaster.TabIndex = 0;
            this.cmbxMaster.SelectedIndexChanged += new System.EventHandler(this.cmbxMaster_SelectedIndexChanged);
            // 
            // tsbtnRemoveDataset
            // 
            this.tsbtnRemoveDataset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnRemoveDataset.Enabled = false;
            this.tsbtnRemoveDataset.Image = global::Utilities.Properties.Resources.RedDelete_32;
            this.tsbtnRemoveDataset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnRemoveDataset.Name = "tsbtnRemoveDataset";
            this.tsbtnRemoveDataset.Size = new System.Drawing.Size(36, 36);
            this.tsbtnRemoveDataset.Text = "Remove selected dataset";
            this.tsbtnRemoveDataset.Click += new System.EventHandler(this.tsbtnRemoveDataset_Click);
            // 
            // MergeDatasets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1162, 759);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.toolStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MergeDatasets";
            this.Text = "Merge Datasets";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tcData.ResumeLayout(false);
            this.tpMergeDataset.ResumeLayout(false);
            this.tpMergeDataset.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMerged)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.tcColumns.ResumeLayout(false);
            this.tpMergeSpec.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecifications)).EndInit();
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJoins)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnAddFileDataset;
        private System.Windows.Forms.ToolStripButton tsbtnAddDatabaseDataset;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton tsbtnMerge;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TabControl tcColumns;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dgvJoins;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbxMaster;
        private System.Windows.Forms.DataGridView dgvMerged;
        private System.Windows.Forms.TabControl tcData;
        private System.Windows.Forms.TabPage tpMergeDataset;
        private System.Windows.Forms.DataGridViewComboBoxColumn colPrimaryColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn colForeignDataset;
        private System.Windows.Forms.DataGridViewComboBoxColumn colForeignColumn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnSaveData;
        private System.Windows.Forms.TabPage tpMergeSpec;
        private System.Windows.Forms.DataGridView dgvSpecifications;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.ToolStripButton tsbtnRemoveDataset;
    }
}