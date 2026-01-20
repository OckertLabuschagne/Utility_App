namespace Utilities.Dialogs
{
    partial class RESTCommandEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RESTCommandEditor));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.rtbToken = new System.Windows.Forms.RichTextBox();
            this.toolStrip3 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbxAuthType = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel4 = new System.Windows.Forms.ToolStripLabel();
            this.tslblUserId = new System.Windows.Forms.ToolStripLabel();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gbFileMetadata = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbFilePath = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.fctxtbPayload = new FastColoredTextBoxNS.FastColoredTextBox();
            this.dgvForm = new System.Windows.Forms.DataGridView();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtnEmpty = new System.Windows.Forms.RadioButton();
            this.rbtnFile = new System.Windows.Forms.RadioButton();
            this.rbtnForm = new System.Windows.Forms.RadioButton();
            this.rbtnJson = new System.Windows.Forms.RadioButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvHeaders = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dgvParameters = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbDescription = new System.Windows.Forms.GroupBox();
            this.txtbDescription = new System.Windows.Forms.TextBox();
            this.gbUrl = new System.Windows.Forms.GroupBox();
            this.txtbUrl = new System.Windows.Forms.TextBox();
            this.cmbxVerb = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnNewCommands = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenCommands = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSaveCommands = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsbslblFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.gbCommands = new System.Windows.Forms.GroupBox();
            this.lbCommands = new System.Windows.Forms.ListBox();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAddCommand = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDeleteCommand = new System.Windows.Forms.ToolStripButton();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.gbName = new System.Windows.Forms.GroupBox();
            this.txtbName = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.toolStrip3.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.gbFileMetadata.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbPayload)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvForm)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeaders)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParameters)).BeginInit();
            this.gbDescription.SuspendLayout();
            this.gbUrl.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.gbCommands.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.gbName.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Enabled = false;
            this.tabControl1.Location = new System.Drawing.Point(244, 180);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(764, 424);
            this.tabControl1.TabIndex = 12;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.rtbToken);
            this.tabPage3.Controls.Add(this.toolStrip3);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(756, 398);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Authorization";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // rtbToken
            // 
            this.rtbToken.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbToken.Location = new System.Drawing.Point(0, 25);
            this.rtbToken.Name = "rtbToken";
            this.rtbToken.Size = new System.Drawing.Size(756, 373);
            this.rtbToken.TabIndex = 1;
            this.rtbToken.Text = "";
            // 
            // toolStrip3
            // 
            this.toolStrip3.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel2,
            this.tscmbxAuthType,
            this.toolStripSeparator4,
            this.toolStripLabel4,
            this.tslblUserId});
            this.toolStrip3.Location = new System.Drawing.Point(0, 0);
            this.toolStrip3.Name = "toolStrip3";
            this.toolStrip3.Size = new System.Drawing.Size(756, 25);
            this.toolStrip3.TabIndex = 0;
            this.toolStrip3.Text = "toolStrip3";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(31, 22);
            this.toolStripLabel2.Text = "Type";
            // 
            // tscmbxAuthType
            // 
            this.tscmbxAuthType.Items.AddRange(new object[] {
            "None",
            "API Key",
            "Bearer Token",
            "Basic"});
            this.tscmbxAuthType.Name = "tscmbxAuthType";
            this.tscmbxAuthType.Size = new System.Drawing.Size(200, 25);
            this.tscmbxAuthType.SelectedIndexChanged += new System.EventHandler(this.tscmbxAuthType_SelectedIndexChanged);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLabel4
            // 
            this.toolStripLabel4.Name = "toolStripLabel4";
            this.toolStripLabel4.Size = new System.Drawing.Size(46, 22);
            this.toolStripLabel4.Text = "User Id:";
            // 
            // tslblUserId
            // 
            this.tslblUserId.Name = "tslblUserId";
            this.tslblUserId.Size = new System.Drawing.Size(12, 22);
            this.tslblUserId.Text = "?";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.gbFileMetadata);
            this.tabPage1.Controls.Add(this.fctxtbPayload);
            this.tabPage1.Controls.Add(this.dgvForm);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(756, 398);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Payload";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // gbFileMetadata
            // 
            this.gbFileMetadata.Controls.Add(this.groupBox3);
            this.gbFileMetadata.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbFileMetadata.Location = new System.Drawing.Point(3, 42);
            this.gbFileMetadata.Name = "gbFileMetadata";
            this.gbFileMetadata.Size = new System.Drawing.Size(750, 353);
            this.gbFileMetadata.TabIndex = 16;
            this.gbFileMetadata.TabStop = false;
            this.gbFileMetadata.Text = "File Metadata";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtbFilePath);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(3, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(744, 42);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "File Name";
            // 
            // txtbFilePath
            // 
            this.txtbFilePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbFilePath.Location = new System.Drawing.Point(104, 16);
            this.txtbFilePath.Multiline = true;
            this.txtbFilePath.Name = "txtbFilePath";
            this.txtbFilePath.Size = new System.Drawing.Size(637, 23);
            this.txtbFilePath.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Left;
            this.button1.Location = new System.Drawing.Point(3, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(101, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Get File Path";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnGetFilePath_Click);
            // 
            // fctxtbPayload
            // 
            this.fctxtbPayload.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbPayload.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbPayload.AutoScrollMinSize = new System.Drawing.Size(2, 14);
            this.fctxtbPayload.BackBrush = null;
            this.fctxtbPayload.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbPayload.CharHeight = 14;
            this.fctxtbPayload.CharWidth = 8;
            this.fctxtbPayload.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbPayload.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbPayload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbPayload.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbPayload.IsReplaceMode = false;
            this.fctxtbPayload.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbPayload.LeftBracket = '[';
            this.fctxtbPayload.LeftBracket2 = '{';
            this.fctxtbPayload.Location = new System.Drawing.Point(3, 42);
            this.fctxtbPayload.Name = "fctxtbPayload";
            this.fctxtbPayload.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbPayload.RightBracket = ']';
            this.fctxtbPayload.RightBracket2 = '}';
            this.fctxtbPayload.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbPayload.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbPayload.ServiceColors")));
            this.fctxtbPayload.Size = new System.Drawing.Size(750, 353);
            this.fctxtbPayload.TabIndex = 2;
            this.fctxtbPayload.Zoom = 100;
            this.fctxtbPayload.TextChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.fctxtbPayload_TextChanged);
            // 
            // dgvForm
            // 
            this.dgvForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvForm.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column5,
            this.Column6});
            this.dgvForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvForm.Location = new System.Drawing.Point(3, 42);
            this.dgvForm.Name = "dgvForm";
            this.dgvForm.Size = new System.Drawing.Size(750, 353);
            this.dgvForm.TabIndex = 15;
            this.dgvForm.Visible = false;
            this.dgvForm.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvForm_CellEndEdit);
            this.dgvForm.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvForm_RowEnter);
            this.dgvForm.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvForm_RowsAdded);
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Field";
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column6.HeaderText = "Value";
            this.Column6.Name = "Column6";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtnEmpty);
            this.groupBox1.Controls.Add(this.rbtnFile);
            this.groupBox1.Controls.Add(this.rbtnForm);
            this.groupBox1.Controls.Add(this.rbtnJson);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(750, 39);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Payload Type";
            // 
            // rbtnEmpty
            // 
            this.rbtnEmpty.AutoSize = true;
            this.rbtnEmpty.Checked = true;
            this.rbtnEmpty.Location = new System.Drawing.Point(160, 16);
            this.rbtnEmpty.Name = "rbtnEmpty";
            this.rbtnEmpty.Size = new System.Drawing.Size(54, 17);
            this.rbtnEmpty.TabIndex = 3;
            this.rbtnEmpty.TabStop = true;
            this.rbtnEmpty.Text = "Empty";
            this.rbtnEmpty.UseVisualStyleBackColor = true;
            this.rbtnEmpty.CheckedChanged += new System.EventHandler(this.rbtnPayloadType_CheckedChanged);
            // 
            // rbtnFile
            // 
            this.rbtnFile.AutoSize = true;
            this.rbtnFile.Location = new System.Drawing.Point(113, 16);
            this.rbtnFile.Name = "rbtnFile";
            this.rbtnFile.Size = new System.Drawing.Size(41, 17);
            this.rbtnFile.TabIndex = 2;
            this.rbtnFile.Text = "File";
            this.rbtnFile.UseVisualStyleBackColor = true;
            this.rbtnFile.CheckedChanged += new System.EventHandler(this.rbtnPayloadType_CheckedChanged);
            // 
            // rbtnForm
            // 
            this.rbtnForm.AutoSize = true;
            this.rbtnForm.Location = new System.Drawing.Point(59, 16);
            this.rbtnForm.Name = "rbtnForm";
            this.rbtnForm.Size = new System.Drawing.Size(48, 17);
            this.rbtnForm.TabIndex = 1;
            this.rbtnForm.Text = "Form";
            this.rbtnForm.UseVisualStyleBackColor = true;
            this.rbtnForm.CheckedChanged += new System.EventHandler(this.rbtnPayloadType_CheckedChanged);
            // 
            // rbtnJson
            // 
            this.rbtnJson.AutoSize = true;
            this.rbtnJson.Location = new System.Drawing.Point(6, 16);
            this.rbtnJson.Name = "rbtnJson";
            this.rbtnJson.Size = new System.Drawing.Size(47, 17);
            this.rbtnJson.TabIndex = 0;
            this.rbtnJson.Text = "Json";
            this.rbtnJson.UseVisualStyleBackColor = true;
            this.rbtnJson.CheckedChanged += new System.EventHandler(this.rbtnPayloadType_CheckedChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvHeaders);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(756, 398);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Headers";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvHeaders
            // 
            this.dgvHeaders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHeaders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHeaders.Location = new System.Drawing.Point(0, 0);
            this.dgvHeaders.Name = "dgvHeaders";
            this.dgvHeaders.Size = new System.Drawing.Size(756, 398);
            this.dgvHeaders.TabIndex = 0;
            this.dgvHeaders.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHeaders_CellEndEdit);
            this.dgvHeaders.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHeaders_RowEnter);
            this.dgvHeaders.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvHeaders_RowsAdded);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Key";
            this.Column1.Name = "Column1";
            this.Column1.Width = 200;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "Value";
            this.Column2.Name = "Column2";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dgvParameters);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(756, 398);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Parameters";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvParameters
            // 
            this.dgvParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParameters.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column4});
            this.dgvParameters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParameters.Location = new System.Drawing.Point(0, 0);
            this.dgvParameters.Name = "dgvParameters";
            this.dgvParameters.Size = new System.Drawing.Size(756, 398);
            this.dgvParameters.TabIndex = 0;
            this.dgvParameters.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvParameters_CellEndEdit);
            this.dgvParameters.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvParameters_RowEnter);
            this.dgvParameters.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvParameters_RowsAdded);
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Key";
            this.Column3.Name = "Column3";
            this.Column3.Width = 200;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.HeaderText = "Value";
            this.Column4.Name = "Column4";
            // 
            // gbDescription
            // 
            this.gbDescription.Controls.Add(this.txtbDescription);
            this.gbDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbDescription.Enabled = false;
            this.gbDescription.Location = new System.Drawing.Point(244, 102);
            this.gbDescription.Name = "gbDescription";
            this.gbDescription.Size = new System.Drawing.Size(764, 39);
            this.gbDescription.TabIndex = 10;
            this.gbDescription.TabStop = false;
            this.gbDescription.Text = "Description";
            // 
            // txtbDescription
            // 
            this.txtbDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbDescription.Location = new System.Drawing.Point(3, 16);
            this.txtbDescription.Name = "txtbDescription";
            this.txtbDescription.Size = new System.Drawing.Size(758, 20);
            this.txtbDescription.TabIndex = 1;
            this.txtbDescription.TextChanged += new System.EventHandler(this.txtbDescription_TextChanged);
            // 
            // gbUrl
            // 
            this.gbUrl.Controls.Add(this.txtbUrl);
            this.gbUrl.Controls.Add(this.cmbxVerb);
            this.gbUrl.Controls.Add(this.label1);
            this.gbUrl.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbUrl.Enabled = false;
            this.gbUrl.Location = new System.Drawing.Point(244, 141);
            this.gbUrl.Name = "gbUrl";
            this.gbUrl.Size = new System.Drawing.Size(764, 39);
            this.gbUrl.TabIndex = 11;
            this.gbUrl.TabStop = false;
            this.gbUrl.Text = "URL";
            // 
            // txtbUrl
            // 
            this.txtbUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbUrl.Location = new System.Drawing.Point(102, 16);
            this.txtbUrl.Name = "txtbUrl";
            this.txtbUrl.Size = new System.Drawing.Size(659, 20);
            this.txtbUrl.TabIndex = 1;
            this.txtbUrl.TextChanged += new System.EventHandler(this.txtbUrl_TextChanged);
            // 
            // cmbxVerb
            // 
            this.cmbxVerb.Dock = System.Windows.Forms.DockStyle.Left;
            this.cmbxVerb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxVerb.FormattingEnabled = true;
            this.cmbxVerb.Items.AddRange(new object[] {
            "Get",
            "Post",
            "Put"});
            this.cmbxVerb.Location = new System.Drawing.Point(38, 16);
            this.cmbxVerb.Name = "cmbxVerb";
            this.cmbxVerb.Size = new System.Drawing.Size(64, 21);
            this.cmbxVerb.TabIndex = 3;
            this.cmbxVerb.SelectedIndexChanged += new System.EventHandler(this.cmbxVerb_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(3, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Verb:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1008, 24);
            this.menuStrip1.TabIndex = 13;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnNewCommands,
            this.tsbtnOpenCommands,
            this.tsbtnSaveCommands});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1008, 39);
            this.toolStrip1.TabIndex = 14;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnNewCommands
            // 
            this.tsbtnNewCommands.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnNewCommands.Image = global::Utilities.Properties.Resources.New_Tab_48;
            this.tsbtnNewCommands.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnNewCommands.Name = "tsbtnNewCommands";
            this.tsbtnNewCommands.Size = new System.Drawing.Size(36, 36);
            this.tsbtnNewCommands.Text = "Create a new commands file";
            this.tsbtnNewCommands.Click += new System.EventHandler(this.tsbtnNewCommands_Click);
            // 
            // tsbtnOpenCommands
            // 
            this.tsbtnOpenCommands.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenCommands.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenCommands.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenCommands.Name = "tsbtnOpenCommands";
            this.tsbtnOpenCommands.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenCommands.Text = "Open commands file";
            this.tsbtnOpenCommands.Click += new System.EventHandler(this.tsbtnOpenCommands_Click);
            // 
            // tsbtnSaveCommands
            // 
            this.tsbtnSaveCommands.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSaveCommands.Image = global::Utilities.Properties.Resources.SaveFile_32;
            this.tsbtnSaveCommands.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSaveCommands.Name = "tsbtnSaveCommands";
            this.tsbtnSaveCommands.Size = new System.Drawing.Size(36, 36);
            this.tsbtnSaveCommands.Text = "Save commands";
            this.tsbtnSaveCommands.Click += new System.EventHandler(this.tsbtnSaveCommands_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbslblFileName});
            this.statusStrip1.Location = new System.Drawing.Point(0, 604);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1008, 22);
            this.statusStrip1.TabIndex = 15;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsbslblFileName
            // 
            this.tsbslblFileName.Name = "tsbslblFileName";
            this.tsbslblFileName.Size = new System.Drawing.Size(993, 17);
            this.tsbslblFileName.Spring = true;
            this.tsbslblFileName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbCommands
            // 
            this.gbCommands.Controls.Add(this.lbCommands);
            this.gbCommands.Controls.Add(this.toolStrip2);
            this.gbCommands.Dock = System.Windows.Forms.DockStyle.Left;
            this.gbCommands.Enabled = false;
            this.gbCommands.Location = new System.Drawing.Point(0, 63);
            this.gbCommands.Name = "gbCommands";
            this.gbCommands.Size = new System.Drawing.Size(241, 541);
            this.gbCommands.TabIndex = 16;
            this.gbCommands.TabStop = false;
            this.gbCommands.Text = "Commands";
            // 
            // lbCommands
            // 
            this.lbCommands.DisplayMember = "Name";
            this.lbCommands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCommands.FormattingEnabled = true;
            this.lbCommands.Location = new System.Drawing.Point(3, 55);
            this.lbCommands.Name = "lbCommands";
            this.lbCommands.Size = new System.Drawing.Size(235, 483);
            this.lbCommands.Sorted = true;
            this.lbCommands.TabIndex = 1;
            this.lbCommands.SelectedIndexChanged += new System.EventHandler(this.lbCommands_SelectedIndexChanged);
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddCommand,
            this.tsbtnDeleteCommand});
            this.toolStrip2.Location = new System.Drawing.Point(3, 16);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(235, 39);
            this.toolStrip2.TabIndex = 0;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // tsbtnAddCommand
            // 
            this.tsbtnAddCommand.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddCommand.Image = global::Utilities.Properties.Resources.GreenAdd_32;
            this.tsbtnAddCommand.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddCommand.Name = "tsbtnAddCommand";
            this.tsbtnAddCommand.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddCommand.Text = "Add new command";
            this.tsbtnAddCommand.Click += new System.EventHandler(this.tsbtnAddCommand_Click);
            // 
            // tsbtnDeleteCommand
            // 
            this.tsbtnDeleteCommand.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDeleteCommand.Enabled = false;
            this.tsbtnDeleteCommand.Image = global::Utilities.Properties.Resources.RedDelete_32;
            this.tsbtnDeleteCommand.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDeleteCommand.Name = "tsbtnDeleteCommand";
            this.tsbtnDeleteCommand.Size = new System.Drawing.Size(36, 36);
            this.tsbtnDeleteCommand.Text = "Delete selected command";
            this.tsbtnDeleteCommand.Click += new System.EventHandler(this.tsbtnDeleteCommand_Click);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(241, 63);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 541);
            this.splitter1.TabIndex = 17;
            this.splitter1.TabStop = false;
            // 
            // gbName
            // 
            this.gbName.Controls.Add(this.txtbName);
            this.gbName.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbName.Enabled = false;
            this.gbName.Location = new System.Drawing.Point(244, 63);
            this.gbName.Name = "gbName";
            this.gbName.Size = new System.Drawing.Size(764, 39);
            this.gbName.TabIndex = 18;
            this.gbName.TabStop = false;
            this.gbName.Text = "Name";
            // 
            // txtbName
            // 
            this.txtbName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbName.Location = new System.Drawing.Point(3, 16);
            this.txtbName.Name = "txtbName";
            this.txtbName.Size = new System.Drawing.Size(758, 20);
            this.txtbName.TabIndex = 0;
            this.txtbName.TextChanged += new System.EventHandler(this.txtbName_TextChanged);
            // 
            // RESTCommandEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 626);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.gbUrl);
            this.Controls.Add(this.gbDescription);
            this.Controls.Add(this.gbName);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.gbCommands);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "RESTCommandEditor";
            this.Text = "RESTCommandEditor";
            this.Shown += new System.EventHandler(this.RESTCommandEditor_Shown);
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.toolStrip3.ResumeLayout(false);
            this.toolStrip3.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.gbFileMetadata.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbPayload)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvForm)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeaders)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParameters)).EndInit();
            this.gbDescription.ResumeLayout(false);
            this.gbDescription.PerformLayout();
            this.gbUrl.ResumeLayout(false);
            this.gbUrl.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.gbCommands.ResumeLayout(false);
            this.gbCommands.PerformLayout();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.gbName.ResumeLayout(false);
            this.gbName.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbPayload;
        private System.Windows.Forms.DataGridView dgvForm;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtnEmpty;
        private System.Windows.Forms.RadioButton rbtnFile;
        private System.Windows.Forms.RadioButton rbtnForm;
        private System.Windows.Forms.RadioButton rbtnJson;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.RichTextBox rtbToken;
        private System.Windows.Forms.ToolStrip toolStrip3;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripComboBox tscmbxAuthType;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripLabel toolStripLabel4;
        private System.Windows.Forms.ToolStripLabel tslblUserId;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvHeaders;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dgvParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.GroupBox gbDescription;
        private System.Windows.Forms.TextBox txtbDescription;
        private System.Windows.Forms.GroupBox gbUrl;
        private System.Windows.Forms.TextBox txtbUrl;
        private System.Windows.Forms.ComboBox cmbxVerb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnNewCommands;
        private System.Windows.Forms.ToolStripButton tsbtnOpenCommands;
        private System.Windows.Forms.ToolStripButton tsbtnSaveCommands;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.GroupBox gbCommands;
        private System.Windows.Forms.ListBox lbCommands;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton tsbtnAddCommand;
        private System.Windows.Forms.ToolStripButton tsbtnDeleteCommand;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox gbName;
        private System.Windows.Forms.TextBox txtbName;
        private System.Windows.Forms.ToolStripStatusLabel tsbslblFileName;
        private System.Windows.Forms.GroupBox gbFileMetadata;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbFilePath;
        private System.Windows.Forms.Button button1;
    }
}