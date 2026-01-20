namespace Utilities.Dialogs
{
    partial class DocRepoUtilities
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DocRepoUtilities));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.cDatabase = new Utilities.UserControls.Credentials();
            this.cbxUseWindowsSecurity = new System.Windows.Forms.CheckBox();
            this.uicDocRepoDatabase = new Utilities.UserControls.UserInputControl();
            this.uicDocRepoServer = new Utilities.UserControls.UserInputControl();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.uicAWSBucket = new Utilities.UserControls.UserInputControl();
            this.uicAWSSecret = new Utilities.UserControls.UserInputControl();
            this.uicAWSId = new Utilities.UserControls.UserInputControl();
            this.uicRegion = new Utilities.UserControls.UserInputControl();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cAccelerate = new Utilities.UserControls.Credentials();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.fctxtbGetResponse = new FastColoredTextBoxNS.FastColoredTextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.uicGetCustomerId = new Utilities.UserControls.UserInputControl();
            this.btnGetUrls = new System.Windows.Forms.Button();
            this.dgvDocIds = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.uicFile = new Utilities.UserControls.UserInputControl();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnUpload = new System.Windows.Forms.Button();
            this.uicPostCustomerId = new Utilities.UserControls.UserInputControl();
            this.userInputControl3 = new Utilities.UserControls.UserInputControl();
            this.userInputControl2 = new Utilities.UserControls.UserInputControl();
            this.uicAllowedUserIds = new Utilities.UserControls.UserInputControl();
            this.fctxtbPostResponse = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.pnlFileView = new System.Windows.Forms.Panel();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.dgvIds = new System.Windows.Forms.DataGridView();
            this.Column2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.tsbtnOpenFile = new System.Windows.Forms.ToolStripButton();
            this.tsbtnLoadPaths = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnCheckAll = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnLoadFile = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnValidate = new System.Windows.Forms.ToolStripButton();
            this.tslblProgress = new System.Windows.Forms.ToolStripLabel();
            this.tspb = new System.Windows.Forms.ToolStripProgressBar();
            this.uicAllo = new Utilities.UserControls.UserInputControl();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbGetResponse)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocIds)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbPostResponse)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIds)).BeginInit();
            this.toolStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1346, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(295, 874);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Settings";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.panel1);
            this.groupBox4.Controls.Add(this.uicDocRepoDatabase);
            this.groupBox4.Controls.Add(this.uicDocRepoServer);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Location = new System.Drawing.Point(3, 298);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(289, 233);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Database";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.cDatabase);
            this.panel1.Controls.Add(this.cbxUseWindowsSecurity);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 90);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(283, 137);
            this.panel1.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnTestConnection);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 103);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(283, 34);
            this.panel2.TabIndex = 3;
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestConnection.Location = new System.Drawing.Point(181, 3);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(99, 23);
            this.btnTestConnection.TabIndex = 2;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // cDatabase
            // 
            this.cDatabase.Dock = System.Windows.Forms.DockStyle.Top;
            this.cDatabase.Location = new System.Drawing.Point(0, 20);
            this.cDatabase.Name = "cDatabase";
            this.cDatabase.Password = "";
            this.cDatabase.Size = new System.Drawing.Size(283, 83);
            this.cDatabase.TabIndex = 1;
            this.cDatabase.UserName = "";
            this.cDatabase.UserNameChanged += new System.EventHandler(this.cDatabase_UserNameChanged);
            this.cDatabase.PasswordChanged += new System.EventHandler(this.cDatabase_PasswordChanged);
            // 
            // cbxUseWindowsSecurity
            // 
            this.cbxUseWindowsSecurity.AutoSize = true;
            this.cbxUseWindowsSecurity.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbxUseWindowsSecurity.Location = new System.Drawing.Point(0, 0);
            this.cbxUseWindowsSecurity.Name = "cbxUseWindowsSecurity";
            this.cbxUseWindowsSecurity.Padding = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.cbxUseWindowsSecurity.Size = new System.Drawing.Size(283, 20);
            this.cbxUseWindowsSecurity.TabIndex = 0;
            this.cbxUseWindowsSecurity.Text = "Use Windows Security";
            this.cbxUseWindowsSecurity.UseVisualStyleBackColor = true;
            this.cbxUseWindowsSecurity.CheckedChanged += new System.EventHandler(this.cbxUseWindowsSecurity_CheckedChanged);
            // 
            // uicDocRepoDatabase
            // 
            this.uicDocRepoDatabase.ButtonText = "...";
            this.uicDocRepoDatabase.CaptionText = "Database";
            this.uicDocRepoDatabase.DisplayMember = null;
            this.uicDocRepoDatabase.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicDocRepoDatabase.Format = "{0}";
            this.uicDocRepoDatabase.HasButton = false;
            this.uicDocRepoDatabase.InputType = Utilities.UserControls.InputType.String;
            this.uicDocRepoDatabase.Items = null;
            this.uicDocRepoDatabase.Location = new System.Drawing.Point(3, 53);
            this.uicDocRepoDatabase.MultiLine = false;
            this.uicDocRepoDatabase.Name = "uicDocRepoDatabase";
            this.uicDocRepoDatabase.PasswordChar = '\0';
            this.uicDocRepoDatabase.SelectValue = false;
            this.uicDocRepoDatabase.Size = new System.Drawing.Size(283, 37);
            this.uicDocRepoDatabase.TabIndex = 1;
            this.uicDocRepoDatabase.Value = null;
            this.uicDocRepoDatabase.ValueChanged += new System.EventHandler(this.uicDocRepoDatabase_ValueChanged);
            // 
            // uicDocRepoServer
            // 
            this.uicDocRepoServer.ButtonText = "...";
            this.uicDocRepoServer.CaptionText = "Host";
            this.uicDocRepoServer.DisplayMember = null;
            this.uicDocRepoServer.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicDocRepoServer.Format = "{0}";
            this.uicDocRepoServer.HasButton = false;
            this.uicDocRepoServer.InputType = Utilities.UserControls.InputType.String;
            this.uicDocRepoServer.Items = null;
            this.uicDocRepoServer.Location = new System.Drawing.Point(3, 16);
            this.uicDocRepoServer.MultiLine = false;
            this.uicDocRepoServer.Name = "uicDocRepoServer";
            this.uicDocRepoServer.PasswordChar = '\0';
            this.uicDocRepoServer.SelectValue = false;
            this.uicDocRepoServer.Size = new System.Drawing.Size(283, 37);
            this.uicDocRepoServer.TabIndex = 0;
            this.uicDocRepoServer.Value = null;
            this.uicDocRepoServer.ValueChanged += new System.EventHandler(this.uicServer_ValueChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.uicAWSBucket);
            this.groupBox3.Controls.Add(this.uicAWSSecret);
            this.groupBox3.Controls.Add(this.uicAWSId);
            this.groupBox3.Controls.Add(this.uicRegion);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(3, 116);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(289, 182);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "AWS Credentials";
            // 
            // uicAWSBucket
            // 
            this.uicAWSBucket.ButtonText = "...";
            this.uicAWSBucket.CaptionText = "Busket";
            this.uicAWSBucket.DisplayMember = null;
            this.uicAWSBucket.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicAWSBucket.Format = "{0}";
            this.uicAWSBucket.HasButton = false;
            this.uicAWSBucket.InputType = Utilities.UserControls.InputType.String;
            this.uicAWSBucket.Items = null;
            this.uicAWSBucket.Location = new System.Drawing.Point(3, 139);
            this.uicAWSBucket.MultiLine = false;
            this.uicAWSBucket.Name = "uicAWSBucket";
            this.uicAWSBucket.PasswordChar = '\0';
            this.uicAWSBucket.SelectValue = false;
            this.uicAWSBucket.Size = new System.Drawing.Size(283, 41);
            this.uicAWSBucket.TabIndex = 4;
            this.uicAWSBucket.Value = null;
            this.uicAWSBucket.ValueChanged += new System.EventHandler(this.uicAWSBucket_ValueChanged);
            // 
            // uicAWSSecret
            // 
            this.uicAWSSecret.ButtonText = "...";
            this.uicAWSSecret.CaptionText = "Secret";
            this.uicAWSSecret.DisplayMember = null;
            this.uicAWSSecret.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicAWSSecret.Format = "{0}";
            this.uicAWSSecret.HasButton = false;
            this.uicAWSSecret.InputType = Utilities.UserControls.InputType.String;
            this.uicAWSSecret.Items = null;
            this.uicAWSSecret.Location = new System.Drawing.Point(3, 98);
            this.uicAWSSecret.MultiLine = false;
            this.uicAWSSecret.Name = "uicAWSSecret";
            this.uicAWSSecret.PasswordChar = '\0';
            this.uicAWSSecret.SelectValue = false;
            this.uicAWSSecret.Size = new System.Drawing.Size(283, 41);
            this.uicAWSSecret.TabIndex = 3;
            this.uicAWSSecret.Value = null;
            this.uicAWSSecret.ValueChanged += new System.EventHandler(this.uicAWSSecret_ValueChanged);
            // 
            // uicAWSId
            // 
            this.uicAWSId.ButtonText = "...";
            this.uicAWSId.CaptionText = "Id";
            this.uicAWSId.DisplayMember = null;
            this.uicAWSId.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicAWSId.Format = "{0}";
            this.uicAWSId.HasButton = false;
            this.uicAWSId.InputType = Utilities.UserControls.InputType.String;
            this.uicAWSId.Items = null;
            this.uicAWSId.Location = new System.Drawing.Point(3, 57);
            this.uicAWSId.MultiLine = false;
            this.uicAWSId.Name = "uicAWSId";
            this.uicAWSId.PasswordChar = '\0';
            this.uicAWSId.SelectValue = false;
            this.uicAWSId.Size = new System.Drawing.Size(283, 41);
            this.uicAWSId.TabIndex = 2;
            this.uicAWSId.Value = null;
            this.uicAWSId.ValueChanged += new System.EventHandler(this.uicAWSId_ValueChanged);
            // 
            // uicRegion
            // 
            this.uicRegion.ButtonText = "...";
            this.uicRegion.CaptionText = "Region";
            this.uicRegion.DisplayMember = null;
            this.uicRegion.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicRegion.Format = "{0}";
            this.uicRegion.HasButton = false;
            this.uicRegion.InputType = Utilities.UserControls.InputType.String;
            this.uicRegion.Items = null;
            this.uicRegion.Location = new System.Drawing.Point(3, 16);
            this.uicRegion.MultiLine = false;
            this.uicRegion.Name = "uicRegion";
            this.uicRegion.PasswordChar = '\0';
            this.uicRegion.SelectValue = false;
            this.uicRegion.Size = new System.Drawing.Size(283, 41);
            this.uicRegion.TabIndex = 1;
            this.uicRegion.Value = null;
            this.uicRegion.ValueChanged += new System.EventHandler(this.uicRegion_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cAccelerate);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(3, 16);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(289, 100);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Accelerate Credentials";
            // 
            // cAccelerate
            // 
            this.cAccelerate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cAccelerate.Location = new System.Drawing.Point(3, 16);
            this.cAccelerate.Name = "cAccelerate";
            this.cAccelerate.Password = "Password";
            this.cAccelerate.Size = new System.Drawing.Size(283, 81);
            this.cAccelerate.TabIndex = 0;
            this.cAccelerate.UserName = "User Name";
            this.cAccelerate.UserNameChanged += new System.EventHandler(this.cAccelerate_UserNameChanged);
            this.cAccelerate.PasswordChanged += new System.EventHandler(this.cAccelerate_PasswordChanged);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(295, 24);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 874);
            this.splitter1.TabIndex = 3;
            this.splitter1.TabStop = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(298, 24);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1048, 874);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox6);
            this.tabPage1.Controls.Add(this.groupBox5);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1040, 848);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "API";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.fctxtbGetResponse);
            this.groupBox6.Controls.Add(this.panel3);
            this.groupBox6.Controls.Add(this.dgvDocIds);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Location = new System.Drawing.Point(3, 370);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(1034, 475);
            this.groupBox6.TabIndex = 1;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Get Document URL";
            // 
            // fctxtbGetResponse
            // 
            this.fctxtbGetResponse.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbGetResponse.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbGetResponse.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbGetResponse.BackBrush = null;
            this.fctxtbGetResponse.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbGetResponse.CharHeight = 14;
            this.fctxtbGetResponse.CharWidth = 8;
            this.fctxtbGetResponse.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbGetResponse.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbGetResponse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbGetResponse.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbGetResponse.IsReplaceMode = false;
            this.fctxtbGetResponse.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbGetResponse.LeftBracket = '[';
            this.fctxtbGetResponse.LeftBracket2 = '{';
            this.fctxtbGetResponse.Location = new System.Drawing.Point(362, 56);
            this.fctxtbGetResponse.Name = "fctxtbGetResponse";
            this.fctxtbGetResponse.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbGetResponse.RightBracket = ']';
            this.fctxtbGetResponse.RightBracket2 = '}';
            this.fctxtbGetResponse.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbGetResponse.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbGetResponse.ServiceColors")));
            this.fctxtbGetResponse.Size = new System.Drawing.Size(669, 416);
            this.fctxtbGetResponse.TabIndex = 2;
            this.fctxtbGetResponse.Zoom = 100;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.uicGetCustomerId);
            this.panel3.Controls.Add(this.btnGetUrls);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(362, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(669, 40);
            this.panel3.TabIndex = 3;
            // 
            // uicGetCustomerId
            // 
            this.uicGetCustomerId.ButtonText = "...";
            this.uicGetCustomerId.CaptionText = "Customer Id";
            this.uicGetCustomerId.DisplayMember = null;
            this.uicGetCustomerId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uicGetCustomerId.Format = "{0}";
            this.uicGetCustomerId.HasButton = false;
            this.uicGetCustomerId.InputType = Utilities.UserControls.InputType.String;
            this.uicGetCustomerId.Items = null;
            this.uicGetCustomerId.Location = new System.Drawing.Point(0, 0);
            this.uicGetCustomerId.MultiLine = false;
            this.uicGetCustomerId.Name = "uicGetCustomerId";
            this.uicGetCustomerId.PasswordChar = '\0';
            this.uicGetCustomerId.SelectValue = false;
            this.uicGetCustomerId.Size = new System.Drawing.Size(548, 40);
            this.uicGetCustomerId.TabIndex = 1;
            this.uicGetCustomerId.Value = null;
            // 
            // btnGetUrls
            // 
            this.btnGetUrls.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnGetUrls.Location = new System.Drawing.Point(548, 0);
            this.btnGetUrls.Name = "btnGetUrls";
            this.btnGetUrls.Size = new System.Drawing.Size(121, 40);
            this.btnGetUrls.TabIndex = 2;
            this.btnGetUrls.Text = "Get Document Url(s)";
            this.btnGetUrls.UseVisualStyleBackColor = true;
            this.btnGetUrls.Click += new System.EventHandler(this.btnGetUrls_Click);
            // 
            // dgvDocIds
            // 
            this.dgvDocIds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocIds.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            this.dgvDocIds.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvDocIds.Location = new System.Drawing.Point(3, 16);
            this.dgvDocIds.Name = "dgvDocIds";
            this.dgvDocIds.Size = new System.Drawing.Size(359, 456);
            this.dgvDocIds.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "File Id";
            this.Column1.Name = "Column1";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.uicFile);
            this.groupBox5.Controls.Add(this.panel4);
            this.groupBox5.Controls.Add(this.fctxtbPostResponse);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox5.Location = new System.Drawing.Point(3, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1034, 367);
            this.groupBox5.TabIndex = 0;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Upload";
            // 
            // uicFile
            // 
            this.uicFile.ButtonText = "...";
            this.uicFile.CaptionText = "File";
            this.uicFile.DisplayMember = null;
            this.uicFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uicFile.Format = "{0}";
            this.uicFile.HasButton = true;
            this.uicFile.InputType = Utilities.UserControls.InputType.Image;
            this.uicFile.Items = null;
            this.uicFile.Location = new System.Drawing.Point(362, 16);
            this.uicFile.MultiLine = false;
            this.uicFile.Name = "uicFile";
            this.uicFile.PasswordChar = '\0';
            this.uicFile.SelectValue = false;
            this.uicFile.Size = new System.Drawing.Size(669, 294);
            this.uicFile.TabIndex = 1;
            this.uicFile.Value = null;
            this.uicFile.ButtonClicked += new System.EventHandler(this.uicFile_ButtonClicked);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnUpload);
            this.panel4.Controls.Add(this.uicPostCustomerId);
            this.panel4.Controls.Add(this.userInputControl3);
            this.panel4.Controls.Add(this.userInputControl2);
            this.panel4.Controls.Add(this.uicAllowedUserIds);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(3, 16);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(359, 294);
            this.panel4.TabIndex = 0;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(213, 196);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(140, 23);
            this.btnUpload.TabIndex = 4;
            this.btnUpload.Text = "Upload Document";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // uicPostCustomerId
            // 
            this.uicPostCustomerId.ButtonText = "...";
            this.uicPostCustomerId.CaptionText = "Customer Id";
            this.uicPostCustomerId.DisplayMember = null;
            this.uicPostCustomerId.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicPostCustomerId.Format = "{0}";
            this.uicPostCustomerId.HasButton = false;
            this.uicPostCustomerId.InputType = Utilities.UserControls.InputType.String;
            this.uicPostCustomerId.Items = null;
            this.uicPostCustomerId.Location = new System.Drawing.Point(0, 145);
            this.uicPostCustomerId.MultiLine = false;
            this.uicPostCustomerId.Name = "uicPostCustomerId";
            this.uicPostCustomerId.PasswordChar = '\0';
            this.uicPostCustomerId.SelectValue = false;
            this.uicPostCustomerId.Size = new System.Drawing.Size(359, 45);
            this.uicPostCustomerId.TabIndex = 3;
            this.uicPostCustomerId.Value = null;
            // 
            // userInputControl3
            // 
            this.userInputControl3.ButtonText = "...";
            this.userInputControl3.CaptionText = "Source System";
            this.userInputControl3.DisplayMember = null;
            this.userInputControl3.Dock = System.Windows.Forms.DockStyle.Top;
            this.userInputControl3.Format = "{0}";
            this.userInputControl3.HasButton = false;
            this.userInputControl3.InputType = Utilities.UserControls.InputType.String;
            this.userInputControl3.Items = null;
            this.userInputControl3.Location = new System.Drawing.Point(0, 105);
            this.userInputControl3.MultiLine = false;
            this.userInputControl3.Name = "userInputControl3";
            this.userInputControl3.PasswordChar = '\0';
            this.userInputControl3.SelectValue = false;
            this.userInputControl3.Size = new System.Drawing.Size(359, 40);
            this.userInputControl3.TabIndex = 2;
            this.userInputControl3.Value = null;
            // 
            // userInputControl2
            // 
            this.userInputControl2.ButtonText = "...";
            this.userInputControl2.CaptionText = "Threat Detection Only";
            this.userInputControl2.DisplayMember = null;
            this.userInputControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.userInputControl2.Format = "{0}";
            this.userInputControl2.HasButton = false;
            this.userInputControl2.InputType = Utilities.UserControls.InputType.Boolean;
            this.userInputControl2.Items = null;
            this.userInputControl2.Location = new System.Drawing.Point(0, 66);
            this.userInputControl2.MultiLine = false;
            this.userInputControl2.Name = "userInputControl2";
            this.userInputControl2.PasswordChar = '\0';
            this.userInputControl2.SelectValue = false;
            this.userInputControl2.Size = new System.Drawing.Size(359, 39);
            this.userInputControl2.TabIndex = 1;
            this.userInputControl2.Value = null;
            // 
            // uicAllowedUserIds
            // 
            this.uicAllowedUserIds.ButtonText = "...";
            this.uicAllowedUserIds.CaptionText = "Allowed User Ids";
            this.uicAllowedUserIds.DisplayMember = null;
            this.uicAllowedUserIds.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicAllowedUserIds.Format = "{0}";
            this.uicAllowedUserIds.HasButton = false;
            this.uicAllowedUserIds.InputType = Utilities.UserControls.InputType.String;
            this.uicAllowedUserIds.Items = null;
            this.uicAllowedUserIds.Location = new System.Drawing.Point(0, 0);
            this.uicAllowedUserIds.MultiLine = true;
            this.uicAllowedUserIds.Name = "uicAllowedUserIds";
            this.uicAllowedUserIds.PasswordChar = '\0';
            this.uicAllowedUserIds.SelectValue = false;
            this.uicAllowedUserIds.Size = new System.Drawing.Size(359, 66);
            this.uicAllowedUserIds.TabIndex = 0;
            this.uicAllowedUserIds.Value = null;
            // 
            // fctxtbPostResponse
            // 
            this.fctxtbPostResponse.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbPostResponse.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbPostResponse.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbPostResponse.BackBrush = null;
            this.fctxtbPostResponse.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbPostResponse.CharHeight = 14;
            this.fctxtbPostResponse.CharWidth = 8;
            this.fctxtbPostResponse.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbPostResponse.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbPostResponse.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.fctxtbPostResponse.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbPostResponse.IsReplaceMode = false;
            this.fctxtbPostResponse.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbPostResponse.LeftBracket = '[';
            this.fctxtbPostResponse.LeftBracket2 = '{';
            this.fctxtbPostResponse.Location = new System.Drawing.Point(3, 310);
            this.fctxtbPostResponse.Name = "fctxtbPostResponse";
            this.fctxtbPostResponse.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbPostResponse.RightBracket = ']';
            this.fctxtbPostResponse.RightBracket2 = '}';
            this.fctxtbPostResponse.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbPostResponse.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbPostResponse.ServiceColors")));
            this.fctxtbPostResponse.Size = new System.Drawing.Size(1028, 54);
            this.fctxtbPostResponse.TabIndex = 2;
            this.fctxtbPostResponse.Zoom = 100;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1040, 848);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Database";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.pnlFileView);
            this.tabPage3.Controls.Add(this.splitter2);
            this.tabPage3.Controls.Add(this.groupBox7);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1040, 848);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Documents";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // pnlFileView
            // 
            this.pnlFileView.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pnlFileView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFileView.Location = new System.Drawing.Point(509, 3);
            this.pnlFileView.Name = "pnlFileView";
            this.pnlFileView.Size = new System.Drawing.Size(528, 842);
            this.pnlFileView.TabIndex = 1;
            // 
            // splitter2
            // 
            this.splitter2.Location = new System.Drawing.Point(506, 3);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(3, 842);
            this.splitter2.TabIndex = 2;
            this.splitter2.TabStop = false;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.dgvIds);
            this.groupBox7.Controls.Add(this.toolStrip2);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox7.Location = new System.Drawing.Point(3, 3);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(503, 842);
            this.groupBox7.TabIndex = 0;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "File Ids";
            // 
            // dgvIds
            // 
            this.dgvIds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIds.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvIds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIds.Location = new System.Drawing.Point(3, 55);
            this.dgvIds.Name = "dgvIds";
            this.dgvIds.Size = new System.Drawing.Size(497, 784);
            this.dgvIds.TabIndex = 1;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Select";
            this.Column2.Name = "Column2";
            this.Column2.Width = 50;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Id";
            this.Column3.Name = "Column3";
            this.Column3.Width = 150;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.HeaderText = "Path";
            this.Column4.Name = "Column4";
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnOpenFile,
            this.tsbtnLoadPaths,
            this.toolStripSeparator1,
            this.tsbtnCheckAll,
            this.toolStripSeparator2,
            this.tsbtnLoadFile,
            this.tsbtnDelete,
            this.tsbtnValidate,
            this.tslblProgress,
            this.tspb});
            this.toolStrip2.Location = new System.Drawing.Point(3, 16);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(497, 39);
            this.toolStrip2.TabIndex = 0;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // tsbtnOpenFile
            // 
            this.tsbtnOpenFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenFile.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenFile.Name = "tsbtnOpenFile";
            this.tsbtnOpenFile.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenFile.Text = "Open a file containing document Ids";
            this.tsbtnOpenFile.Click += new System.EventHandler(this.tsbtnOpenFile_Click);
            // 
            // tsbtnLoadPaths
            // 
            this.tsbtnLoadPaths.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnLoadPaths.Image = global::Utilities.Properties.Resources.DownloadDatabase_32;
            this.tsbtnLoadPaths.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnLoadPaths.Name = "tsbtnLoadPaths";
            this.tsbtnLoadPaths.Size = new System.Drawing.Size(36, 36);
            this.tsbtnLoadPaths.Text = "Load the document\'s path from the database";
            this.tsbtnLoadPaths.Click += new System.EventHandler(this.tsbtnLoadPaths_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnCheckAll
            // 
            this.tsbtnCheckAll.CheckOnClick = true;
            this.tsbtnCheckAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCheckAll.Image = global::Utilities.Properties.Resources.Checkbox_Unchecked;
            this.tsbtnCheckAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCheckAll.Name = "tsbtnCheckAll";
            this.tsbtnCheckAll.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCheckAll.Text = "Check all records";
            this.tsbtnCheckAll.Click += new System.EventHandler(this.tsbtnCheckAll_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnLoadFile
            // 
            this.tsbtnLoadFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnLoadFile.Image = global::Utilities.Properties.Resources.MailReceive32;
            this.tsbtnLoadFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnLoadFile.Name = "tsbtnLoadFile";
            this.tsbtnLoadFile.Size = new System.Drawing.Size(36, 36);
            this.tsbtnLoadFile.Text = "Download the file form AWS";
            this.tsbtnLoadFile.Click += new System.EventHandler(this.tsbtnLoadFile_Click);
            // 
            // tsbtnDelete
            // 
            this.tsbtnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDelete.Image = global::Utilities.Properties.Resources.RedDelete_32;
            this.tsbtnDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDelete.Name = "tsbtnDelete";
            this.tsbtnDelete.Size = new System.Drawing.Size(36, 36);
            this.tsbtnDelete.Text = "Delete selected files";
            this.tsbtnDelete.Click += new System.EventHandler(this.tsbtnDelete_Click);
            // 
            // tsbtnValidate
            // 
            this.tsbtnValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnValidate.Image = global::Utilities.Properties.Resources.base_exclamationmark_32;
            this.tsbtnValidate.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnValidate.Name = "tsbtnValidate";
            this.tsbtnValidate.Size = new System.Drawing.Size(36, 36);
            this.tsbtnValidate.Text = "Chech if file is in the S3 bucket";
            this.tsbtnValidate.Click += new System.EventHandler(this.tsbtnValidate_Click);
            // 
            // tslblProgress
            // 
            this.tslblProgress.Name = "tslblProgress";
            this.tslblProgress.Size = new System.Drawing.Size(86, 36);
            this.tslblProgress.Text = "toolStripLabel1";
            this.tslblProgress.Visible = false;
            // 
            // tspb
            // 
            this.tspb.Name = "tspb";
            this.tspb.Size = new System.Drawing.Size(100, 36);
            this.tspb.Visible = false;
            // 
            // uicAllo
            // 
            this.uicAllo.ButtonText = "...";
            this.uicAllo.CaptionText = "Caption";
            this.uicAllo.DisplayMember = null;
            this.uicAllo.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicAllo.Format = "{0}";
            this.uicAllo.HasButton = false;
            this.uicAllo.InputType = Utilities.UserControls.InputType.String;
            this.uicAllo.Items = null;
            this.uicAllo.Location = new System.Drawing.Point(0, 0);
            this.uicAllo.MultiLine = true;
            this.uicAllo.Name = "uicAllo";
            this.uicAllo.PasswordChar = '\0';
            this.uicAllo.SelectValue = false;
            this.uicAllo.Size = new System.Drawing.Size(359, 72);
            this.uicAllo.TabIndex = 0;
            this.uicAllo.Value = null;
            // 
            // DocRepoUtilities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1346, 898);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "DocRepoUtilities";
            this.Text = "Document Repository Utilities";
            this.groupBox1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbGetResponse)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocIds)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbPostResponse)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIds)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private UserControls.UserInputControl uicDocRepoServer;
        private UserControls.UserInputControl uicAWSSecret;
        private UserControls.UserInputControl uicAWSId;
        private UserControls.UserInputControl uicRegion;
        private UserControls.Credentials cAccelerate;
        private UserControls.UserInputControl uicDocRepoDatabase;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnTestConnection;
        private UserControls.Credentials cDatabase;
        private System.Windows.Forms.CheckBox cbxUseWindowsSecurity;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvDocIds;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnGetUrls;
        private UserControls.UserInputControl uicGetCustomerId;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbGetResponse;
        private System.Windows.Forms.Panel panel4;
        private UserControls.UserInputControl uicFile;
        private UserControls.UserInputControl uicAllowedUserIds;
        private UserControls.UserInputControl uicAllo;
        private UserControls.UserInputControl userInputControl2;
        private UserControls.UserInputControl uicPostCustomerId;
        private UserControls.UserInputControl userInputControl3;
        private System.Windows.Forms.Button btnUpload;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbPostResponse;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton tsbtnOpenFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnLoadPaths;
        private System.Windows.Forms.ToolStripButton tsbtnCheckAll;
        private System.Windows.Forms.DataGridView dgvIds;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbtnLoadFile;
        private UserControls.UserInputControl uicAWSBucket;
        private System.Windows.Forms.Panel pnlFileView;
        private System.Windows.Forms.Splitter splitter2;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.ToolStripButton tsbtnValidate;
        private System.Windows.Forms.ToolStripLabel tslblProgress;
        private System.Windows.Forms.ToolStripProgressBar tspb;
    }
}