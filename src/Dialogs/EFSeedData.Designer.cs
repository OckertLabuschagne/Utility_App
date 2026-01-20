namespace Utilities.Dialogs
{
    partial class EFSeedData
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EFSeedData));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openDataFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getDataFromDatabaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.codeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnOpenDataFile = new System.Windows.Forms.ToolStripButton();
            this.tsbtnGetDataFromDatabase = new System.Windows.Forms.ToolStripButton();
            this.tsbtnRemoveDataset = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbxPrimaryDataset = new System.Windows.Forms.ToolStripComboBox();
            this.tsbtnCreateCode = new System.Windows.Forms.ToolStripButton();
            this.tsbtnRunAll = new System.Windows.Forms.ToolStripButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.gbFieldDetail = new System.Windows.Forms.GroupBox();
            this.gbSequence = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbSequenceIncrement = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtbSequenceSeed = new System.Windows.Forms.TextBox();
            this.gbFieldData = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.cmbxFields = new System.Windows.Forms.ComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cmbxDataSets = new System.Windows.Forms.ComboBox();
            this.gbParseGuid = new System.Windows.Forms.GroupBox();
            this.txtbGuidSeed = new System.Windows.Forms.TextBox();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpCode = new System.Windows.Forms.TabPage();
            this.fastColoredTextBox1 = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tsbtnCreateSql = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.tstxtbTableName = new System.Windows.Forms.ToolStripTextBox();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbFieldDetail.SuspendLayout();
            this.gbSequence.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gbFieldData.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.gbParseGuid.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tpCode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fastColoredTextBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.codeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1378, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openDataFileToolStripMenuItem,
            this.getDataFromDatabaseToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.fileToolStripMenuItem.Text = "&Data";
            // 
            // openDataFileToolStripMenuItem
            // 
            this.openDataFileToolStripMenuItem.Name = "openDataFileToolStripMenuItem";
            this.openDataFileToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.openDataFileToolStripMenuItem.Text = "&Open data file";
            this.openDataFileToolStripMenuItem.Click += new System.EventHandler(this.tsbtnOpenDataFile_Click);
            // 
            // getDataFromDatabaseToolStripMenuItem
            // 
            this.getDataFromDatabaseToolStripMenuItem.Name = "getDataFromDatabaseToolStripMenuItem";
            this.getDataFromDatabaseToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.getDataFromDatabaseToolStripMenuItem.Text = "&Get data from database";
            // 
            // codeToolStripMenuItem
            // 
            this.codeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.generateToolStripMenuItem});
            this.codeToolStripMenuItem.Name = "codeToolStripMenuItem";
            this.codeToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.codeToolStripMenuItem.Text = "&Code";
            // 
            // generateToolStripMenuItem
            // 
            this.generateToolStripMenuItem.Name = "generateToolStripMenuItem";
            this.generateToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.generateToolStripMenuItem.Text = "&Generate";
            this.generateToolStripMenuItem.Click += new System.EventHandler(this.tsbtnCreateCode_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 895);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1378, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnOpenDataFile,
            this.tsbtnGetDataFromDatabase,
            this.tsbtnRemoveDataset,
            this.toolStripSeparator1,
            this.toolStripLabel1,
            this.tscmbxPrimaryDataset,
            this.tsbtnCreateCode,
            this.tsbtnRunAll,
            this.toolStripSeparator2,
            this.toolStripLabel2,
            this.tstxtbTableName,
            this.tsbtnCreateSql});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1378, 39);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnOpenDataFile
            // 
            this.tsbtnOpenDataFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenDataFile.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenDataFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenDataFile.Name = "tsbtnOpenDataFile";
            this.tsbtnOpenDataFile.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenDataFile.Text = "Open data file";
            this.tsbtnOpenDataFile.Click += new System.EventHandler(this.tsbtnOpenDataFile_Click);
            // 
            // tsbtnGetDataFromDatabase
            // 
            this.tsbtnGetDataFromDatabase.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnGetDataFromDatabase.Image = global::Utilities.Properties.Resources.DownloadDatabase_32;
            this.tsbtnGetDataFromDatabase.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnGetDataFromDatabase.Name = "tsbtnGetDataFromDatabase";
            this.tsbtnGetDataFromDatabase.Size = new System.Drawing.Size(36, 36);
            this.tsbtnGetDataFromDatabase.Text = "Get dataset from database";
            this.tsbtnGetDataFromDatabase.ToolTipText = "Get data from database";
            this.tsbtnGetDataFromDatabase.Click += new System.EventHandler(this.tsbtnGetDataFromDatabase_Click);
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
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(92, 36);
            this.toolStripLabel1.Text = "Primary data set";
            // 
            // tscmbxPrimaryDataset
            // 
            this.tscmbxPrimaryDataset.Name = "tscmbxPrimaryDataset";
            this.tscmbxPrimaryDataset.Size = new System.Drawing.Size(250, 39);
            this.tscmbxPrimaryDataset.SelectedIndexChanged += new System.EventHandler(this.tscmbxPrimaryDataset_SelectedIndexChanged);
            // 
            // tsbtnCreateCode
            // 
            this.tsbtnCreateCode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCreateCode.Enabled = false;
            this.tsbtnCreateCode.Image = global::Utilities.Properties.Resources.ActionRun_32;
            this.tsbtnCreateCode.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCreateCode.Name = "tsbtnCreateCode";
            this.tsbtnCreateCode.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCreateCode.Text = "Create code";
            this.tsbtnCreateCode.Click += new System.EventHandler(this.tsbtnCreateCode_Click);
            // 
            // tsbtnRunAll
            // 
            this.tsbtnRunAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnRunAll.Enabled = false;
            this.tsbtnRunAll.Image = global::Utilities.Properties.Resources.Play_32;
            this.tsbtnRunAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnRunAll.Name = "tsbtnRunAll";
            this.tsbtnRunAll.Size = new System.Drawing.Size(36, 36);
            this.tsbtnRunAll.Text = "Run for all open files";
            this.tsbtnRunAll.Click += new System.EventHandler(this.tsbtnRunAll_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Controls.Add(this.gbFieldDetail);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(580, 832);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Field Definitions";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 16);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(574, 668);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_RowEnter);
            this.dataGridView1.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridView1_RowsAdded);
            this.dataGridView1.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dataGridView1_RowsRemoved);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Field Name";
            this.Column1.Name = "Column1";
            this.Column1.Width = 200;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "Data source";
            this.Column2.Items.AddRange(new object[] {
            "Parse Guid",
            "Parse Guid Data Column",
            "New Guid",
            "True",
            "False",
            "Get Offset Date time",
            "Sequence",
            "Data Column"});
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // gbFieldDetail
            // 
            this.gbFieldDetail.Controls.Add(this.gbSequence);
            this.gbFieldDetail.Controls.Add(this.gbFieldData);
            this.gbFieldDetail.Controls.Add(this.gbParseGuid);
            this.gbFieldDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbFieldDetail.Location = new System.Drawing.Point(3, 684);
            this.gbFieldDetail.Name = "gbFieldDetail";
            this.gbFieldDetail.Size = new System.Drawing.Size(574, 145);
            this.gbFieldDetail.TabIndex = 1;
            this.gbFieldDetail.TabStop = false;
            this.gbFieldDetail.Text = "Field Detail";
            // 
            // gbSequence
            // 
            this.gbSequence.Controls.Add(this.groupBox3);
            this.gbSequence.Controls.Add(this.groupBox2);
            this.gbSequence.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbSequence.Location = new System.Drawing.Point(3, 160);
            this.gbSequence.Name = "gbSequence";
            this.gbSequence.Size = new System.Drawing.Size(568, 61);
            this.gbSequence.TabIndex = 2;
            this.gbSequence.TabStop = false;
            this.gbSequence.Text = "Sequence";
            this.gbSequence.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtbSequenceIncrement);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox3.Location = new System.Drawing.Point(248, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(245, 42);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Increment";
            // 
            // txtbSequenceIncrement
            // 
            this.txtbSequenceIncrement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbSequenceIncrement.Location = new System.Drawing.Point(3, 16);
            this.txtbSequenceIncrement.Name = "txtbSequenceIncrement";
            this.txtbSequenceIncrement.Size = new System.Drawing.Size(239, 20);
            this.txtbSequenceIncrement.TabIndex = 0;
            this.txtbSequenceIncrement.TextChanged += new System.EventHandler(this.txtbSequenceIncrement_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtbSequenceSeed);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.Location = new System.Drawing.Point(3, 16);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(245, 42);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Seed";
            // 
            // txtbSequenceSeed
            // 
            this.txtbSequenceSeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbSequenceSeed.Location = new System.Drawing.Point(3, 16);
            this.txtbSequenceSeed.Name = "txtbSequenceSeed";
            this.txtbSequenceSeed.Size = new System.Drawing.Size(239, 20);
            this.txtbSequenceSeed.TabIndex = 0;
            this.txtbSequenceSeed.TextChanged += new System.EventHandler(this.txtbSequenceSeed_TextChanged);
            // 
            // gbFieldData
            // 
            this.gbFieldData.Controls.Add(this.groupBox5);
            this.gbFieldData.Controls.Add(this.groupBox4);
            this.gbFieldData.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbFieldData.Location = new System.Drawing.Point(3, 57);
            this.gbFieldData.Name = "gbFieldData";
            this.gbFieldData.Size = new System.Drawing.Size(568, 103);
            this.gbFieldData.TabIndex = 1;
            this.gbFieldData.TabStop = false;
            this.gbFieldData.Text = "Field Data";
            this.gbFieldData.Visible = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.cmbxFields);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox5.Location = new System.Drawing.Point(3, 58);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(562, 42);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Field";
            // 
            // cmbxFields
            // 
            this.cmbxFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbxFields.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxFields.FormattingEnabled = true;
            this.cmbxFields.Location = new System.Drawing.Point(3, 16);
            this.cmbxFields.Name = "cmbxFields";
            this.cmbxFields.Size = new System.Drawing.Size(556, 21);
            this.cmbxFields.TabIndex = 0;
            this.cmbxFields.SelectedIndexChanged += new System.EventHandler(this.cmbxFields_SelectedIndexChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbxDataSets);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Location = new System.Drawing.Point(3, 16);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(562, 42);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Data set";
            // 
            // cmbxDataSets
            // 
            this.cmbxDataSets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbxDataSets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxDataSets.FormattingEnabled = true;
            this.cmbxDataSets.Location = new System.Drawing.Point(3, 16);
            this.cmbxDataSets.Name = "cmbxDataSets";
            this.cmbxDataSets.Size = new System.Drawing.Size(556, 21);
            this.cmbxDataSets.TabIndex = 0;
            this.cmbxDataSets.SelectedIndexChanged += new System.EventHandler(this.cmbxDataSets_SelectedIndexChanged);
            // 
            // gbParseGuid
            // 
            this.gbParseGuid.Controls.Add(this.txtbGuidSeed);
            this.gbParseGuid.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbParseGuid.Location = new System.Drawing.Point(3, 16);
            this.gbParseGuid.Name = "gbParseGuid";
            this.gbParseGuid.Size = new System.Drawing.Size(568, 41);
            this.gbParseGuid.TabIndex = 0;
            this.gbParseGuid.TabStop = false;
            this.gbParseGuid.Text = "Parse Guid Seed";
            this.gbParseGuid.Visible = false;
            // 
            // txtbGuidSeed
            // 
            this.txtbGuidSeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbGuidSeed.Location = new System.Drawing.Point(3, 16);
            this.txtbGuidSeed.Name = "txtbGuidSeed";
            this.txtbGuidSeed.Size = new System.Drawing.Size(562, 20);
            this.txtbGuidSeed.TabIndex = 0;
            this.txtbGuidSeed.TextChanged += new System.EventHandler(this.txtbGuidSeed_TextChanged);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(580, 63);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 832);
            this.splitter1.TabIndex = 4;
            this.splitter1.TabStop = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpCode);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(583, 63);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(795, 832);
            this.tabControl1.TabIndex = 5;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tpCode
            // 
            this.tpCode.Controls.Add(this.fastColoredTextBox1);
            this.tpCode.Location = new System.Drawing.Point(4, 22);
            this.tpCode.Name = "tpCode";
            this.tpCode.Padding = new System.Windows.Forms.Padding(3);
            this.tpCode.Size = new System.Drawing.Size(787, 806);
            this.tpCode.TabIndex = 1;
            this.tpCode.Text = "Code";
            this.tpCode.UseVisualStyleBackColor = true;
            // 
            // fastColoredTextBox1
            // 
            this.fastColoredTextBox1.AutoCompleteBracketsList = new char[] {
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
            this.fastColoredTextBox1.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:" +
    "]*(?<range>:)\\s*(?<range>[^;]+);\r\n";
            this.fastColoredTextBox1.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fastColoredTextBox1.BackBrush = null;
            this.fastColoredTextBox1.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fastColoredTextBox1.CharHeight = 14;
            this.fastColoredTextBox1.CharWidth = 8;
            this.fastColoredTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fastColoredTextBox1.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fastColoredTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fastColoredTextBox1.IsReplaceMode = false;
            this.fastColoredTextBox1.Language = FastColoredTextBoxNS.Language.CSharp;
            this.fastColoredTextBox1.LeftBracket = '(';
            this.fastColoredTextBox1.LeftBracket2 = '{';
            this.fastColoredTextBox1.Location = new System.Drawing.Point(3, 3);
            this.fastColoredTextBox1.Name = "fastColoredTextBox1";
            this.fastColoredTextBox1.Paddings = new System.Windows.Forms.Padding(0);
            this.fastColoredTextBox1.RightBracket = ')';
            this.fastColoredTextBox1.RightBracket2 = '}';
            this.fastColoredTextBox1.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fastColoredTextBox1.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fastColoredTextBox1.ServiceColors")));
            this.fastColoredTextBox1.Size = new System.Drawing.Size(781, 800);
            this.fastColoredTextBox1.TabIndex = 0;
            this.fastColoredTextBox1.Zoom = 100;
            // 
            // tsbtnCreateSql
            // 
            this.tsbtnCreateSql.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCreateSql.Image = global::Utilities.Properties.Resources.Script_32;
            this.tsbtnCreateSql.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCreateSql.Name = "tsbtnCreateSql";
            this.tsbtnCreateSql.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCreateSql.Text = "Create Insert SQL script";
            this.tsbtnCreateSql.Click += new System.EventHandler(this.tsbtnCreateSql_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 39);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(67, 36);
            this.toolStripLabel2.Text = "Table name";
            // 
            // tstxtbTableName
            // 
            this.tstxtbTableName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tstxtbTableName.Name = "tstxtbTableName";
            this.tstxtbTableName.Size = new System.Drawing.Size(300, 39);
            // 
            // EFSeedData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1378, 917);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "EFSeedData";
            this.Text = "EF Seed Data Factory";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbFieldDetail.ResumeLayout(false);
            this.gbSequence.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbFieldData.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.gbParseGuid.ResumeLayout(false);
            this.gbParseGuid.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tpCode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fastColoredTextBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openDataFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem codeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generateToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnOpenDataFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnCreateCode;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gbFieldDetail;
        private System.Windows.Forms.GroupBox gbFieldData;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ComboBox cmbxFields;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ComboBox cmbxDataSets;
        private System.Windows.Forms.GroupBox gbParseGuid;
        private System.Windows.Forms.TextBox txtbGuidSeed;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpCode;
        private FastColoredTextBoxNS.FastColoredTextBox fastColoredTextBox1;
        private System.Windows.Forms.ToolStripMenuItem getDataFromDatabaseToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnGetDataFromDatabase;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripComboBox tscmbxPrimaryDataset;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column2;
        private System.Windows.Forms.GroupBox gbSequence;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbSequenceIncrement;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtbSequenceSeed;
        private System.Windows.Forms.ToolStripButton tsbtnRemoveDataset;
        private System.Windows.Forms.ToolStripButton tsbtnRunAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripTextBox tstxtbTableName;
        private System.Windows.Forms.ToolStripButton tsbtnCreateSql;
    }
}