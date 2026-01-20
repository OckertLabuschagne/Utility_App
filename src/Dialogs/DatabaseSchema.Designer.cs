namespace Utilities.Dialogs
{
    partial class DatabaseSchema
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DatabaseSchema));
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.dgvDetail = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbxTables = new System.Windows.Forms.ListBox();
            this.tsTables = new System.Windows.Forms.ToolStrip();
            this.tsbtnRefreshSchema = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnCreateInserScript = new System.Windows.Forms.ToolStripButton();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetail)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tsTables.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.dgvDetail);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox7.Location = new System.Drawing.Point(385, 0);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox7.Size = new System.Drawing.Size(788, 1194);
            this.groupBox7.TabIndex = 4;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Detail";
            // 
            // dgvDetail
            // 
            this.dgvDetail.AllowUserToAddRows = false;
            this.dgvDetail.AllowUserToDeleteRows = false;
            this.dgvDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetail.Location = new System.Drawing.Point(4, 19);
            this.dgvDetail.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDetail.Name = "dgvDetail";
            this.dgvDetail.ReadOnly = true;
            this.dgvDetail.RowHeadersWidth = 51;
            this.dgvDetail.Size = new System.Drawing.Size(780, 1171);
            this.dgvDetail.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "Column Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Data Type";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 125;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbxTables);
            this.groupBox2.Controls.Add(this.tsTables);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(381, 1194);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tables";
            // 
            // lbxTables
            // 
            this.lbxTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxTables.FormattingEnabled = true;
            this.lbxTables.ItemHeight = 16;
            this.lbxTables.Location = new System.Drawing.Point(4, 58);
            this.lbxTables.Margin = new System.Windows.Forms.Padding(4);
            this.lbxTables.Name = "lbxTables";
            this.lbxTables.Size = new System.Drawing.Size(373, 1132);
            this.lbxTables.Sorted = true;
            this.lbxTables.TabIndex = 0;
            this.lbxTables.SelectedIndexChanged += new System.EventHandler(this.lbxTables_SelectedIndexChanged);
            // 
            // tsTables
            // 
            this.tsTables.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tsTables.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnRefreshSchema,
            this.toolStripSeparator1,
            this.tsbtnCreateInserScript});
            this.tsTables.Location = new System.Drawing.Point(4, 19);
            this.tsTables.Name = "tsTables";
            this.tsTables.Size = new System.Drawing.Size(373, 39);
            this.tsTables.TabIndex = 1;
            this.tsTables.Text = "Refresh Schema";
            // 
            // tsbtnRefreshSchema
            // 
            this.tsbtnRefreshSchema.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnRefreshSchema.Enabled = false;
            this.tsbtnRefreshSchema.Image = global::Utilities.Properties.Resources.Refresh_32;
            this.tsbtnRefreshSchema.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnRefreshSchema.Name = "tsbtnRefreshSchema";
            this.tsbtnRefreshSchema.Size = new System.Drawing.Size(36, 36);
            this.tsbtnRefreshSchema.Text = "Refresh Schema";
            this.tsbtnRefreshSchema.Click += new System.EventHandler(this.tsbtnRefreshSchema_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnCreateInserScript
            // 
            this.tsbtnCreateInserScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCreateInserScript.Enabled = false;
            this.tsbtnCreateInserScript.Image = global::Utilities.Properties.Resources.Script_32;
            this.tsbtnCreateInserScript.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCreateInserScript.Name = "tsbtnCreateInserScript";
            this.tsbtnCreateInserScript.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCreateInserScript.Text = "Create insert script to clipboard";
            this.tsbtnCreateInserScript.Click += new System.EventHandler(this.tsbtnCreateInserScript_Click);
            // 
            // splitter2
            // 
            this.splitter2.Location = new System.Drawing.Point(381, 0);
            this.splitter2.Margin = new System.Windows.Forms.Padding(4);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(4, 1194);
            this.splitter2.TabIndex = 5;
            this.splitter2.TabStop = false;
            // 
            // DatabaseSchema
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1173, 1194);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.splitter2);
            this.Controls.Add(this.groupBox2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DatabaseSchema";
            this.Text = "DatabaseSchema";
            this.groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetail)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tsTables.ResumeLayout(false);
            this.tsTables.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.DataGridView dgvDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lbxTables;
        private System.Windows.Forms.ToolStrip tsTables;
        private System.Windows.Forms.ToolStripButton tsbtnRefreshSchema;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnCreateInserScript;
        private System.Windows.Forms.Splitter splitter2;
    }
}