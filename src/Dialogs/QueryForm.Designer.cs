namespace Utilities.Dialogs
{
    partial class QueryForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QueryForm));
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.addToSharedVariablesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitter5 = new System.Windows.Forms.Splitter();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.fctxtbCellViewer = new FastColoredTextBoxNS.FastColoredTextBox();
            this.toolStrip5 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbxFields = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripLabel4 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbxDataType = new System.Windows.Forms.ToolStripComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.queryBuilder = new Utilities.UserControls.QueryBuilder();
            this.gbParameters = new System.Windows.Forms.GroupBox();
            this.dgvParameters = new System.Windows.Forms.DataGridView();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAddValues = new System.Windows.Forms.ToolStripButton();
            this.btnToggleParameters = new System.Windows.Forms.Button();
            this.pnlMask = new System.Windows.Forms.Panel();
            this.toolstrip6 = new System.Windows.Forms.ToolStrip();
            this.tsbtnExecuteQuery = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnOpenQueries = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel5 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbxQueries = new System.Windows.Forms.ToolStripComboBox();
            this.tsbtnEditQueries = new System.Windows.Forms.ToolStripButton();
            this.tsbtnQuery = new System.Windows.Forms.ToolStripButton();
            this.tsbtnCommand = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnCreateInsertScript = new System.Windows.Forms.ToolStripButton();
            this.tsbtnGetSchema = new System.Windows.Forms.ToolStripButton();
            this.tsbtnZoomOut = new System.Windows.Forms.ToolStripButton();
            this.tsbtnZoomIn = new System.Windows.Forms.ToolStripButton();
            this.tslblZoom = new System.Windows.Forms.ToolStripLabel();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.seletcAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.insertToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nowToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.todayToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.nullToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip3 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbxConnections = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslblFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblNumberOfRecords = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.groupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbCellViewer)).BeginInit();
            this.toolStrip5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.gbParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParameters)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.toolstrip6.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.toolStrip3.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.dgvData);
            this.groupBox10.Controls.Add(this.splitter5);
            this.groupBox10.Controls.Add(this.groupBox11);
            this.groupBox10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox10.Location = new System.Drawing.Point(0, 343);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(1275, 583);
            this.groupBox10.TabIndex = 7;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Results";
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvData.Location = new System.Drawing.Point(3, 16);
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.RowHeadersWidth = 51;
            this.dgvData.Size = new System.Drawing.Size(1269, 459);
            this.dgvData.TabIndex = 0;
            this.dgvData.CurrentCellChanged += new System.EventHandler(this.dgvData_CurrentCellChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.toolStripMenuItem3,
            this.addToSharedVariablesToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(199, 54);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.copyToolStripMenuItem.Text = "&Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(195, 6);
            // 
            // addToSharedVariablesToolStripMenuItem
            // 
            this.addToSharedVariablesToolStripMenuItem.Name = "addToSharedVariablesToolStripMenuItem";
            this.addToSharedVariablesToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.addToSharedVariablesToolStripMenuItem.Text = "&Add to Shared Variables";
            this.addToSharedVariablesToolStripMenuItem.Click += new System.EventHandler(this.addToSharedVariablesToolStripMenuItem_Click);
            // 
            // splitter5
            // 
            this.splitter5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitter5.Location = new System.Drawing.Point(3, 475);
            this.splitter5.Name = "splitter5";
            this.splitter5.Size = new System.Drawing.Size(1269, 3);
            this.splitter5.TabIndex = 2;
            this.splitter5.TabStop = false;
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.fctxtbCellViewer);
            this.groupBox11.Controls.Add(this.toolStrip5);
            this.groupBox11.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox11.Location = new System.Drawing.Point(3, 478);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(1269, 102);
            this.groupBox11.TabIndex = 1;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Column Visualizer";
            // 
            // fctxtbCellViewer
            // 
            this.fctxtbCellViewer.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbCellViewer.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*" +
    "(?<range>:)\\s*(?<range>[^;]+);";
            this.fctxtbCellViewer.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbCellViewer.BackBrush = null;
            this.fctxtbCellViewer.CharHeight = 14;
            this.fctxtbCellViewer.CharWidth = 8;
            this.fctxtbCellViewer.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbCellViewer.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbCellViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbCellViewer.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbCellViewer.IsReplaceMode = false;
            this.fctxtbCellViewer.Location = new System.Drawing.Point(3, 41);
            this.fctxtbCellViewer.Name = "fctxtbCellViewer";
            this.fctxtbCellViewer.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbCellViewer.ReadOnly = true;
            this.fctxtbCellViewer.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbCellViewer.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbCellViewer.ServiceColors")));
            this.fctxtbCellViewer.Size = new System.Drawing.Size(1263, 58);
            this.fctxtbCellViewer.TabIndex = 1;
            this.fctxtbCellViewer.Zoom = 100;
            // 
            // toolStrip5
            // 
            this.toolStrip5.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip5.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel3,
            this.tscmbxFields,
            this.toolStripLabel4,
            this.tscmbxDataType});
            this.toolStrip5.Location = new System.Drawing.Point(3, 16);
            this.toolStrip5.Name = "toolStrip5";
            this.toolStrip5.Size = new System.Drawing.Size(1263, 25);
            this.toolStrip5.TabIndex = 0;
            this.toolStrip5.Text = "toolStrip5";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.Size = new System.Drawing.Size(106, 22);
            this.toolStripLabel3.Text = "Available Columns";
            // 
            // tscmbxFields
            // 
            this.tscmbxFields.Name = "tscmbxFields";
            this.tscmbxFields.Size = new System.Drawing.Size(200, 25);
            this.tscmbxFields.SelectedIndexChanged += new System.EventHandler(this.tscmbxFields_SelectedIndexChanged);
            // 
            // toolStripLabel4
            // 
            this.toolStripLabel4.Name = "toolStripLabel4";
            this.toolStripLabel4.Size = new System.Drawing.Size(58, 22);
            this.toolStripLabel4.Text = "Data Type";
            // 
            // tscmbxDataType
            // 
            this.tscmbxDataType.Items.AddRange(new object[] {
            "Text",
            "Json"});
            this.tscmbxDataType.Name = "tscmbxDataType";
            this.tscmbxDataType.Size = new System.Drawing.Size(121, 25);
            this.tscmbxDataType.SelectedIndexChanged += new System.EventHandler(this.tscmbxDataType_SelectedIndexChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.splitter2);
            this.groupBox4.Controls.Add(this.queryBuilder);
            this.groupBox4.Controls.Add(this.gbParameters);
            this.groupBox4.Controls.Add(this.toolstrip6);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Location = new System.Drawing.Point(0, 25);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1275, 315);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Query";
            // 
            // splitter2
            // 
            this.splitter2.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitter2.Location = new System.Drawing.Point(950, 55);
            this.splitter2.Margin = new System.Windows.Forms.Padding(2);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(2, 257);
            this.splitter2.TabIndex = 3;
            this.splitter2.TabStop = false;
            // 
            // queryBuilder
            // 
            this.queryBuilder.Connection = null;
            this.queryBuilder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queryBuilder.Location = new System.Drawing.Point(3, 55);
            this.queryBuilder.Name = "queryBuilder";
            this.queryBuilder.Size = new System.Drawing.Size(949, 257);
            this.queryBuilder.SQL = "";
            this.queryBuilder.TabIndex = 4;
            this.queryBuilder.Zoom = 100;
            this.queryBuilder.SQLChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.queryBuilder_SQLChanged);
            this.queryBuilder.PasteFromSharedVariables += new System.EventHandler<System.EventArgs>(this.queryBuilder_PasteFromSharedVariables);
            this.queryBuilder.AddToSharedVariables += new System.EventHandler<Utilities.Models.StringEventArgs>(this.queryBuilder_AddToSharedVariables);
            // 
            // gbParameters
            // 
            this.gbParameters.Controls.Add(this.dgvParameters);
            this.gbParameters.Controls.Add(this.toolStrip1);
            this.gbParameters.Controls.Add(this.btnToggleParameters);
            this.gbParameters.Controls.Add(this.pnlMask);
            this.gbParameters.Dock = System.Windows.Forms.DockStyle.Right;
            this.gbParameters.Location = new System.Drawing.Point(952, 55);
            this.gbParameters.Margin = new System.Windows.Forms.Padding(2);
            this.gbParameters.MinimumSize = new System.Drawing.Size(15, 0);
            this.gbParameters.Name = "gbParameters";
            this.gbParameters.Padding = new System.Windows.Forms.Padding(2);
            this.gbParameters.Size = new System.Drawing.Size(320, 257);
            this.gbParameters.TabIndex = 2;
            this.gbParameters.TabStop = false;
            this.gbParameters.Text = "    Parameters";
            this.gbParameters.Resize += new System.EventHandler(this.gbParameters_Resize);
            // 
            // dgvParameters
            // 
            this.dgvParameters.AllowUserToAddRows = false;
            this.dgvParameters.AllowUserToDeleteRows = false;
            this.dgvParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParameters.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colValue});
            this.dgvParameters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParameters.Location = new System.Drawing.Point(22, 54);
            this.dgvParameters.Margin = new System.Windows.Forms.Padding(2);
            this.dgvParameters.Name = "dgvParameters";
            this.dgvParameters.RowHeadersWidth = 51;
            this.dgvParameters.RowTemplate.Height = 24;
            this.dgvParameters.Size = new System.Drawing.Size(296, 201);
            this.dgvParameters.TabIndex = 0;
            // 
            // colValue
            // 
            this.colValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colValue.HeaderText = "Value";
            this.colValue.MinimumWidth = 6;
            this.colValue.Name = "colValue";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddValues});
            this.toolStrip1.Location = new System.Drawing.Point(22, 15);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(296, 39);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnAddValues
            // 
            this.tsbtnAddValues.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddValues.Image = global::Utilities.Properties.Resources.GreenAdd_32;
            this.tsbtnAddValues.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddValues.Name = "tsbtnAddValues";
            this.tsbtnAddValues.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddValues.Text = "Add values to query";
            this.tsbtnAddValues.Click += new System.EventHandler(this.tsbtnAddValues_Click);
            // 
            // btnToggleParameters
            // 
            this.btnToggleParameters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleParameters.Image = global::Utilities.Properties.Resources.RightArrow_16;
            this.btnToggleParameters.Location = new System.Drawing.Point(0, 0);
            this.btnToggleParameters.Margin = new System.Windows.Forms.Padding(2);
            this.btnToggleParameters.Name = "btnToggleParameters";
            this.btnToggleParameters.Size = new System.Drawing.Size(13, 14);
            this.btnToggleParameters.TabIndex = 1;
            this.btnToggleParameters.UseVisualStyleBackColor = true;
            this.btnToggleParameters.Click += new System.EventHandler(this.btnToggleParameters_Click);
            // 
            // pnlMask
            // 
            this.pnlMask.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMask.Location = new System.Drawing.Point(2, 15);
            this.pnlMask.Name = "pnlMask";
            this.pnlMask.Size = new System.Drawing.Size(20, 240);
            this.pnlMask.TabIndex = 3;
            this.pnlMask.Visible = false;
            // 
            // toolstrip6
            // 
            this.toolstrip6.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolstrip6.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnExecuteQuery,
            this.toolStripSeparator4,
            this.tsbtnOpenQueries,
            this.toolStripLabel5,
            this.tscmbxQueries,
            this.tsbtnEditQueries,
            this.tsbtnQuery,
            this.tsbtnCommand,
            this.toolStripSeparator5,
            this.tsbtnCreateInsertScript,
            this.tsbtnGetSchema,
            this.tsbtnZoomOut,
            this.tsbtnZoomIn,
            this.tslblZoom});
            this.toolstrip6.Location = new System.Drawing.Point(3, 16);
            this.toolstrip6.Name = "toolstrip6";
            this.toolstrip6.Size = new System.Drawing.Size(1269, 39);
            this.toolstrip6.TabIndex = 0;
            // 
            // tsbtnExecuteQuery
            // 
            this.tsbtnExecuteQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnExecuteQuery.Enabled = false;
            this.tsbtnExecuteQuery.Image = global::Utilities.Properties.Resources.GreenRun_32;
            this.tsbtnExecuteQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnExecuteQuery.Name = "tsbtnExecuteQuery";
            this.tsbtnExecuteQuery.Size = new System.Drawing.Size(36, 36);
            this.tsbtnExecuteQuery.Text = "Execute Query";
            this.tsbtnExecuteQuery.Click += new System.EventHandler(this.tsbtnExecuteQuery_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnOpenQueries
            // 
            this.tsbtnOpenQueries.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenQueries.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenQueries.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenQueries.Name = "tsbtnOpenQueries";
            this.tsbtnOpenQueries.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenQueries.Text = "Open stored queries";
            this.tsbtnOpenQueries.Click += new System.EventHandler(this.tsbtnOpenQueries_Click);
            // 
            // toolStripLabel5
            // 
            this.toolStripLabel5.Name = "toolStripLabel5";
            this.toolStripLabel5.Size = new System.Drawing.Size(84, 36);
            this.toolStripLabel5.Text = "Stored Queries";
            // 
            // tscmbxQueries
            // 
            this.tscmbxQueries.Name = "tscmbxQueries";
            this.tscmbxQueries.Size = new System.Drawing.Size(240, 39);
            this.tscmbxQueries.Sorted = true;
            this.tscmbxQueries.SelectedIndexChanged += new System.EventHandler(this.tscmbxQueries_SelectedIndexChanged);
            // 
            // tsbtnEditQueries
            // 
            this.tsbtnEditQueries.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnEditQueries.Image = global::Utilities.Properties.Resources.TextEditor_32;
            this.tsbtnEditQueries.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnEditQueries.Name = "tsbtnEditQueries";
            this.tsbtnEditQueries.Size = new System.Drawing.Size(36, 36);
            this.tsbtnEditQueries.Text = "Edit stored queries";
            this.tsbtnEditQueries.Click += new System.EventHandler(this.tsbtnEditQueries_Click);
            // 
            // tsbtnQuery
            // 
            this.tsbtnQuery.Checked = true;
            this.tsbtnQuery.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbtnQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbtnQuery.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnQuery.Image")));
            this.tsbtnQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnQuery.Name = "tsbtnQuery";
            this.tsbtnQuery.Size = new System.Drawing.Size(43, 36);
            this.tsbtnQuery.Text = "Query";
            this.tsbtnQuery.Click += new System.EventHandler(this.tsbtnQuery_Click);
            // 
            // tsbtnCommand
            // 
            this.tsbtnCommand.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbtnCommand.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnCommand.Image")));
            this.tsbtnCommand.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCommand.Name = "tsbtnCommand";
            this.tsbtnCommand.Size = new System.Drawing.Size(68, 36);
            this.tsbtnCommand.Text = "Command";
            this.tsbtnCommand.Click += new System.EventHandler(this.tsbtnCommand_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnCreateInsertScript
            // 
            this.tsbtnCreateInsertScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCreateInsertScript.Image = global::Utilities.Properties.Resources.Script_32;
            this.tsbtnCreateInsertScript.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCreateInsertScript.Name = "tsbtnCreateInsertScript";
            this.tsbtnCreateInsertScript.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCreateInsertScript.Text = "Change data to insert script";
            this.tsbtnCreateInsertScript.Click += new System.EventHandler(this.tsbtnCreateInsertScript_Click);
            // 
            // tsbtnGetSchema
            // 
            this.tsbtnGetSchema.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnGetSchema.Image = global::Utilities.Properties.Resources.Diagram_32;
            this.tsbtnGetSchema.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnGetSchema.Name = "tsbtnGetSchema";
            this.tsbtnGetSchema.Size = new System.Drawing.Size(36, 36);
            this.tsbtnGetSchema.Text = "Get database schema";
            this.tsbtnGetSchema.Click += new System.EventHandler(this.tsbtnGetSchema_Click);
            // 
            // tsbtnZoomOut
            // 
            this.tsbtnZoomOut.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbtnZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnZoomOut.Image = global::Utilities.Properties.Resources.ZoomOut_32;
            this.tsbtnZoomOut.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnZoomOut.Name = "tsbtnZoomOut";
            this.tsbtnZoomOut.Size = new System.Drawing.Size(36, 36);
            this.tsbtnZoomOut.Text = "Zoom Out";
            this.tsbtnZoomOut.Click += new System.EventHandler(this.tsbtnZoomOut_Click);
            // 
            // tsbtnZoomIn
            // 
            this.tsbtnZoomIn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbtnZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnZoomIn.Image = global::Utilities.Properties.Resources.ZoomIn_32;
            this.tsbtnZoomIn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnZoomIn.Name = "tsbtnZoomIn";
            this.tsbtnZoomIn.Size = new System.Drawing.Size(36, 36);
            this.tsbtnZoomIn.Text = "Zoom In";
            this.tsbtnZoomIn.Click += new System.EventHandler(this.tsbtnZoomIn_Click);
            // 
            // tslblZoom
            // 
            this.tslblZoom.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblZoom.Name = "tslblZoom";
            this.tslblZoom.Size = new System.Drawing.Size(70, 36);
            this.tslblZoom.Text = "Zoom 100%";
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem1,
            this.pasteToolStripMenuItem,
            this.toolStripMenuItem1,
            this.seletcAllToolStripMenuItem,
            this.toolStripMenuItem2,
            this.insertToolStripMenuItem});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(123, 104);
            // 
            // copyToolStripMenuItem1
            // 
            this.copyToolStripMenuItem1.Name = "copyToolStripMenuItem1";
            this.copyToolStripMenuItem1.Size = new System.Drawing.Size(122, 22);
            this.copyToolStripMenuItem1.Text = "&Copy";
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.pasteToolStripMenuItem.Text = "&Paste";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(119, 6);
            // 
            // seletcAllToolStripMenuItem
            // 
            this.seletcAllToolStripMenuItem.Name = "seletcAllToolStripMenuItem";
            this.seletcAllToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.seletcAllToolStripMenuItem.Text = "&Seletc All";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(119, 6);
            // 
            // insertToolStripMenuItem
            // 
            this.insertToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.guidToolStripMenuItem,
            this.nowToolStripMenuItem1,
            this.todayToolStripMenuItem1,
            this.nullToolStripMenuItem1});
            this.insertToolStripMenuItem.Name = "insertToolStripMenuItem";
            this.insertToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.insertToolStripMenuItem.Text = "Insert";
            // 
            // guidToolStripMenuItem
            // 
            this.guidToolStripMenuItem.Name = "guidToolStripMenuItem";
            this.guidToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.guidToolStripMenuItem.Text = "&Guid";
            // 
            // nowToolStripMenuItem1
            // 
            this.nowToolStripMenuItem1.Name = "nowToolStripMenuItem1";
            this.nowToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.nowToolStripMenuItem1.Text = "&Now";
            // 
            // todayToolStripMenuItem1
            // 
            this.todayToolStripMenuItem1.Name = "todayToolStripMenuItem1";
            this.todayToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.todayToolStripMenuItem1.Text = "&Today";
            // 
            // nullToolStripMenuItem1
            // 
            this.nullToolStripMenuItem1.Name = "nullToolStripMenuItem1";
            this.nullToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.nullToolStripMenuItem1.Text = "N&ull";
            // 
            // toolStrip3
            // 
            this.toolStrip3.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel2,
            this.tscmbxConnections,
            this.toolStripSeparator3});
            this.toolStrip3.Location = new System.Drawing.Point(0, 0);
            this.toolStrip3.Name = "toolStrip3";
            this.toolStrip3.Size = new System.Drawing.Size(1275, 25);
            this.toolStrip3.TabIndex = 5;
            this.toolStrip3.Text = "toolStrip3";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(74, 22);
            this.toolStripLabel2.Text = "Connections";
            // 
            // tscmbxConnections
            // 
            this.tscmbxConnections.Name = "tscmbxConnections";
            this.tscmbxConnections.Size = new System.Drawing.Size(300, 25);
            this.tscmbxConnections.SelectedIndexChanged += new System.EventHandler(this.tscmbxConnections_SelectedIndexChanged);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // splitter1
            // 
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitter1.Location = new System.Drawing.Point(0, 340);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(1275, 3);
            this.splitter1.TabIndex = 8;
            this.splitter1.TabStop = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslblFileName});
            this.statusStrip1.Location = new System.Drawing.Point(0, 981);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1275, 22);
            this.statusStrip1.TabIndex = 9;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsslblFileName
            // 
            this.tsslblFileName.AutoSize = false;
            this.tsslblFileName.Name = "tsslblFileName";
            this.tsslblFileName.Size = new System.Drawing.Size(1260, 17);
            this.tsslblFileName.Spring = true;
            this.tsslblFileName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Location = new System.Drawing.Point(0, 926);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1275, 55);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Query Statstistics";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblNumberOfRecords);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox3.Location = new System.Drawing.Point(203, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 36);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Number of records";
            // 
            // lblNumberOfRecords
            // 
            this.lblNumberOfRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNumberOfRecords.Location = new System.Drawing.Point(3, 16);
            this.lblNumberOfRecords.Name = "lblNumberOfRecords";
            this.lblNumberOfRecords.Size = new System.Drawing.Size(194, 17);
            this.lblNumberOfRecords.TabIndex = 0;
            this.lblNumberOfRecords.Text = "label2";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblDuration);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.Location = new System.Drawing.Point(3, 16);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 36);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Duration";
            // 
            // lblDuration
            // 
            this.lblDuration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDuration.Location = new System.Drawing.Point(3, 16);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(194, 17);
            this.lblDuration.TabIndex = 0;
            this.lblDuration.Text = "label1";
            // 
            // QueryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1275, 1003);
            this.Controls.Add(this.groupBox10);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.toolStrip3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "QueryForm";
            this.Text = "Query";
            this.groupBox10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbCellViewer)).EndInit();
            this.toolStrip5.ResumeLayout(false);
            this.toolStrip5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.gbParameters.ResumeLayout(false);
            this.gbParameters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParameters)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.toolstrip6.ResumeLayout(false);
            this.toolstrip6.PerformLayout();
            this.contextMenuStrip2.ResumeLayout(false);
            this.toolStrip3.ResumeLayout(false);
            this.toolStrip3.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Splitter splitter5;
        private System.Windows.Forms.GroupBox groupBox11;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbCellViewer;
        private System.Windows.Forms.ToolStrip toolStrip5;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private System.Windows.Forms.ToolStripComboBox tscmbxFields;
        private System.Windows.Forms.ToolStripLabel toolStripLabel4;
        private System.Windows.Forms.ToolStripComboBox tscmbxDataType;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ToolStrip toolstrip6;
        private System.Windows.Forms.ToolStripButton tsbtnExecuteQuery;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbtnOpenQueries;
        private System.Windows.Forms.ToolStripLabel toolStripLabel5;
        private System.Windows.Forms.ToolStripComboBox tscmbxQueries;
        private System.Windows.Forms.ToolStripButton tsbtnEditQueries;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton tsbtnCreateInsertScript;
        private System.Windows.Forms.ToolStrip toolStrip3;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripComboBox tscmbxConnections;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslblFileName;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem seletcAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnGetSchema;
        private System.Windows.Forms.GroupBox gbParameters;
        private System.Windows.Forms.Splitter splitter2;
        private System.Windows.Forms.Button btnToggleParameters;
        private System.Windows.Forms.DataGridView dgvParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnAddValues;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem insertToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem guidToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nowToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem todayToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem nullToolStripMenuItem1;
        private Utilities.UserControls.QueryBuilder queryBuilder;
        private System.Windows.Forms.ToolStripButton tsbtnZoomOut;
        private System.Windows.Forms.ToolStripButton tsbtnZoomIn;
        private System.Windows.Forms.ToolStripLabel tslblZoom;
        private System.Windows.Forms.Panel pnlMask;
        private System.Windows.Forms.ToolStripButton tsbtnCommand;
        private System.Windows.Forms.ToolStripButton tsbtnQuery;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem addToSharedVariablesToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblNumberOfRecords;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblDuration;
    }
}