namespace Utilities.UserControls
{
    partial class QueryBuilder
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QueryBuilder));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.fctxtbSQL = new FastColoredTextBoxNS.FastColoredTextBox();
            this.contextMenuStrip4 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.createSelectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createUpdateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createInsertScriptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createDeleteScriptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.addToSharedVarialesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteFromSharedVariablesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.gbSchema = new System.Windows.Forms.GroupBox();
            this.btnToggleParameters = new System.Windows.Forms.Button();
            this.gbcolumns = new System.Windows.Forms.GroupBox();
            this.lbxColumns = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addWhereClauseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addWhereClauseORToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addGroupByClauseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.gbTables = new System.Windows.Forms.GroupBox();
            this.lbxTables = new System.Windows.Forms.ListBox();
            this.pnlMask = new System.Windows.Forms.Panel();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripSeparator();
            this.insertColumnsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbSQL)).BeginInit();
            this.contextMenuStrip4.SuspendLayout();
            this.gbSchema.SuspendLayout();
            this.gbcolumns.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.gbTables.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.fctxtbSQL);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(490, 466);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SQL";
            // 
            // fctxtbSQL
            // 
            this.fctxtbSQL.AutoCompleteBracketsList = new char[] {
        '(',
        ')',
        '{',
        '}',
        '[',
        ']',
        '\"',
        '\"',
        '\'',
        '\''};
            this.fctxtbSQL.AutoIndentCharsPatterns = "";
            this.fctxtbSQL.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbSQL.BackBrush = null;
            this.fctxtbSQL.CharHeight = 14;
            this.fctxtbSQL.CharWidth = 8;
            this.fctxtbSQL.CommentPrefix = "--";
            this.fctxtbSQL.ContextMenuStrip = this.contextMenuStrip4;
            this.fctxtbSQL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbSQL.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbSQL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbSQL.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbSQL.IsReplaceMode = false;
            this.fctxtbSQL.Language = FastColoredTextBoxNS.Language.SQL;
            this.fctxtbSQL.LeftBracket = '(';
            this.fctxtbSQL.Location = new System.Drawing.Point(3, 16);
            this.fctxtbSQL.Name = "fctxtbSQL";
            this.fctxtbSQL.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbSQL.RightBracket = ')';
            this.fctxtbSQL.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbSQL.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbSQL.ServiceColors")));
            this.fctxtbSQL.Size = new System.Drawing.Size(484, 447);
            this.fctxtbSQL.TabIndex = 0;
            this.fctxtbSQL.Zoom = 100;
            this.fctxtbSQL.TextChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.fctxtbSQL_TextChanged);
            this.fctxtbSQL.DragDrop += new System.Windows.Forms.DragEventHandler(this.fctxtbSQL_DragDrop);
            // 
            // contextMenuStrip4
            // 
            this.contextMenuStrip4.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip4.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.toolStripMenuItem7,
            this.toolStripMenuItem1,
            this.createSelectToolStripMenuItem,
            this.createUpdateToolStripMenuItem,
            this.createInsertScriptToolStripMenuItem,
            this.createDeleteScriptToolStripMenuItem,
            this.toolStripMenuItem2,
            this.addToSharedVarialesToolStripMenuItem,
            this.pasteFromSharedVariablesToolStripMenuItem});
            this.contextMenuStrip4.Name = "contextMenuStrip3";
            this.contextMenuStrip4.Size = new System.Drawing.Size(220, 280);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.copyToolStripMenuItem.Text = "&Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(219, 22);
            this.toolStripMenuItem3.Text = "&Paste";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(219, 22);
            this.toolStripMenuItem4.Text = "&New Guid";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(219, 22);
            this.toolStripMenuItem5.Text = "&Today";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(219, 22);
            this.toolStripMenuItem6.Text = "N&ow";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(219, 22);
            this.toolStripMenuItem7.Text = "N&ull";
            this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(216, 6);
            // 
            // createSelectToolStripMenuItem
            // 
            this.createSelectToolStripMenuItem.Name = "createSelectToolStripMenuItem";
            this.createSelectToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.createSelectToolStripMenuItem.Text = "Create &Select Script";
            this.createSelectToolStripMenuItem.Click += new System.EventHandler(this.createSelectToolStripMenuItem_Click);
            // 
            // createUpdateToolStripMenuItem
            // 
            this.createUpdateToolStripMenuItem.Name = "createUpdateToolStripMenuItem";
            this.createUpdateToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.createUpdateToolStripMenuItem.Text = "Create &Update Script";
            this.createUpdateToolStripMenuItem.Click += new System.EventHandler(this.createUpdateToolStripMenuItem_Click);
            // 
            // createInsertScriptToolStripMenuItem
            // 
            this.createInsertScriptToolStripMenuItem.Name = "createInsertScriptToolStripMenuItem";
            this.createInsertScriptToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.createInsertScriptToolStripMenuItem.Text = "Create &Insert Script";
            this.createInsertScriptToolStripMenuItem.Click += new System.EventHandler(this.createInsertScriptToolStripMenuItem_Click);
            // 
            // createDeleteScriptToolStripMenuItem
            // 
            this.createDeleteScriptToolStripMenuItem.Name = "createDeleteScriptToolStripMenuItem";
            this.createDeleteScriptToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.createDeleteScriptToolStripMenuItem.Text = "Create &Delete Script";
            this.createDeleteScriptToolStripMenuItem.Click += new System.EventHandler(this.createDeleteScriptToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(216, 6);
            // 
            // addToSharedVarialesToolStripMenuItem
            // 
            this.addToSharedVarialesToolStripMenuItem.Name = "addToSharedVarialesToolStripMenuItem";
            this.addToSharedVarialesToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.addToSharedVarialesToolStripMenuItem.Text = "&Add to Shared Variales";
            this.addToSharedVarialesToolStripMenuItem.Click += new System.EventHandler(this.addToSharedVarialesToolStripMenuItem_Click);
            // 
            // pasteFromSharedVariablesToolStripMenuItem
            // 
            this.pasteFromSharedVariablesToolStripMenuItem.Name = "pasteFromSharedVariablesToolStripMenuItem";
            this.pasteFromSharedVariablesToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.pasteFromSharedVariablesToolStripMenuItem.Text = "Pa&ste from Shared Variables";
            this.pasteFromSharedVariablesToolStripMenuItem.Click += new System.EventHandler(this.pasteFromSharedVariablesToolStripMenuItem_Click);
            // 
            // splitter1
            // 
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitter1.Location = new System.Drawing.Point(490, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 466);
            this.splitter1.TabIndex = 1;
            this.splitter1.TabStop = false;
            // 
            // gbSchema
            // 
            this.gbSchema.Controls.Add(this.btnToggleParameters);
            this.gbSchema.Controls.Add(this.gbcolumns);
            this.gbSchema.Controls.Add(this.splitter2);
            this.gbSchema.Controls.Add(this.gbTables);
            this.gbSchema.Controls.Add(this.pnlMask);
            this.gbSchema.Dock = System.Windows.Forms.DockStyle.Right;
            this.gbSchema.Location = new System.Drawing.Point(493, 0);
            this.gbSchema.Name = "gbSchema";
            this.gbSchema.Size = new System.Drawing.Size(419, 466);
            this.gbSchema.TabIndex = 2;
            this.gbSchema.TabStop = false;
            this.gbSchema.Text = "  Schema";
            // 
            // btnToggleParameters
            // 
            this.btnToggleParameters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleParameters.Image = global::Utilities.Properties.Resources.LeftArrow_16;
            this.btnToggleParameters.Location = new System.Drawing.Point(0, 0);
            this.btnToggleParameters.Margin = new System.Windows.Forms.Padding(2);
            this.btnToggleParameters.Name = "btnToggleParameters";
            this.btnToggleParameters.Size = new System.Drawing.Size(13, 14);
            this.btnToggleParameters.TabIndex = 4;
            this.btnToggleParameters.UseVisualStyleBackColor = true;
            this.btnToggleParameters.Click += new System.EventHandler(this.btnToggleParameters_Click);
            // 
            // gbcolumns
            // 
            this.gbcolumns.Controls.Add(this.lbxColumns);
            this.gbcolumns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbcolumns.Location = new System.Drawing.Point(216, 16);
            this.gbcolumns.Name = "gbcolumns";
            this.gbcolumns.Size = new System.Drawing.Size(200, 447);
            this.gbcolumns.TabIndex = 3;
            this.gbcolumns.TabStop = false;
            this.gbcolumns.Text = "Columns";
            // 
            // lbxColumns
            // 
            this.lbxColumns.ContextMenuStrip = this.contextMenuStrip1;
            this.lbxColumns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxColumns.FormattingEnabled = true;
            this.lbxColumns.Location = new System.Drawing.Point(3, 16);
            this.lbxColumns.Name = "lbxColumns";
            this.lbxColumns.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lbxColumns.Size = new System.Drawing.Size(194, 428);
            this.lbxColumns.Sorted = true;
            this.lbxColumns.TabIndex = 0;
            this.lbxColumns.DoubleClick += new System.EventHandler(this.lbxColumns_DoubleClick);
            this.lbxColumns.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lbxColumns_MouseMove);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addWhereClauseToolStripMenuItem,
            this.addWhereClauseORToolStripMenuItem,
            this.addGroupByClauseToolStripMenuItem,
            this.toolStripMenuItem8,
            this.insertColumnsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(206, 120);
            // 
            // addWhereClauseToolStripMenuItem
            // 
            this.addWhereClauseToolStripMenuItem.Name = "addWhereClauseToolStripMenuItem";
            this.addWhereClauseToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
            this.addWhereClauseToolStripMenuItem.Text = "Add &Where clause (AND)";
            this.addWhereClauseToolStripMenuItem.Click += new System.EventHandler(this.addWhereClauseToolStripMenuItem_Click);
            // 
            // addWhereClauseORToolStripMenuItem
            // 
            this.addWhereClauseORToolStripMenuItem.Name = "addWhereClauseORToolStripMenuItem";
            this.addWhereClauseORToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
            this.addWhereClauseORToolStripMenuItem.Text = "Add W&here clause (OR)";
            this.addWhereClauseORToolStripMenuItem.Click += new System.EventHandler(this.addWhereClauseORToolStripMenuItem_Click);
            // 
            // addGroupByClauseToolStripMenuItem
            // 
            this.addGroupByClauseToolStripMenuItem.Name = "addGroupByClauseToolStripMenuItem";
            this.addGroupByClauseToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
            this.addGroupByClauseToolStripMenuItem.Text = "Add &Group By clause";
            this.addGroupByClauseToolStripMenuItem.Click += new System.EventHandler(this.addGroupByClauseToolStripMenuItem_Click);
            // 
            // splitter2
            // 
            this.splitter2.Location = new System.Drawing.Point(213, 16);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(3, 447);
            this.splitter2.TabIndex = 2;
            this.splitter2.TabStop = false;
            // 
            // gbTables
            // 
            this.gbTables.Controls.Add(this.lbxTables);
            this.gbTables.Dock = System.Windows.Forms.DockStyle.Left;
            this.gbTables.Location = new System.Drawing.Point(23, 16);
            this.gbTables.Name = "gbTables";
            this.gbTables.Size = new System.Drawing.Size(190, 447);
            this.gbTables.TabIndex = 0;
            this.gbTables.TabStop = false;
            this.gbTables.Text = "Tables";
            // 
            // lbxTables
            // 
            this.lbxTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxTables.FormattingEnabled = true;
            this.lbxTables.Location = new System.Drawing.Point(3, 16);
            this.lbxTables.Name = "lbxTables";
            this.lbxTables.Size = new System.Drawing.Size(184, 428);
            this.lbxTables.Sorted = true;
            this.lbxTables.TabIndex = 0;
            this.lbxTables.SelectedIndexChanged += new System.EventHandler(this.lbxTables_SelectedIndexChanged);
            this.lbxTables.DoubleClick += new System.EventHandler(this.lbxColumns_DoubleClick);
            this.lbxTables.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lbxColumns_MouseMove);
            // 
            // pnlMask
            // 
            this.pnlMask.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMask.Location = new System.Drawing.Point(3, 16);
            this.pnlMask.Name = "pnlMask";
            this.pnlMask.Size = new System.Drawing.Size(20, 447);
            this.pnlMask.TabIndex = 5;
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(202, 6);
            // 
            // insertColumnsToolStripMenuItem
            // 
            this.insertColumnsToolStripMenuItem.Name = "insertColumnsToolStripMenuItem";
            this.insertColumnsToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
            this.insertColumnsToolStripMenuItem.Text = "&Insert columns";
            this.insertColumnsToolStripMenuItem.Click += new System.EventHandler(this.insertColumnsToolStripMenuItem_Click);
            // 
            // QueryBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.gbSchema);
            this.Name = "QueryBuilder";
            this.Size = new System.Drawing.Size(912, 466);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbSQL)).EndInit();
            this.contextMenuStrip4.ResumeLayout(false);
            this.gbSchema.ResumeLayout(false);
            this.gbcolumns.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.gbTables.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbSQL;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox gbSchema;
        private System.Windows.Forms.GroupBox gbcolumns;
        private System.Windows.Forms.ListBox lbxColumns;
        private System.Windows.Forms.Splitter splitter2;
        private System.Windows.Forms.GroupBox gbTables;
        private System.Windows.Forms.ListBox lbxTables;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem createSelectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createUpdateToolStripMenuItem;
        private System.Windows.Forms.Button btnToggleParameters;
        private System.Windows.Forms.Panel pnlMask;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createInsertScriptToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem addToSharedVarialesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteFromSharedVariablesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createDeleteScriptToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem addWhereClauseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addGroupByClauseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addWhereClauseORToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem8;
        private System.Windows.Forms.ToolStripMenuItem insertColumnsToolStripMenuItem;
    }
}
