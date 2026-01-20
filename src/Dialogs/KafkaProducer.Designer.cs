namespace Utilities.Dialogs
{
    partial class KafkaProducer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KafkaProducer));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnSend = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnOpenKafkaFile = new System.Windows.Forms.ToolStripButton();
            this.tsbtnEditKafkaDefinitions = new System.Windows.Forms.ToolStripButton();
            this.tstnSave = new System.Windows.Forms.ToolStripButton();
            this.tsbtnZoomOut = new System.Windows.Forms.ToolStripButton();
            this.tsbtnZoomIn = new System.Windows.Forms.ToolStripButton();
            this.tslblZoom = new System.Windows.Forms.ToolStripLabel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtbPassword = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtbUserName = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbGroupId = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtbServer = new System.Windows.Forms.TextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.fctxtbMessage = new FastColoredTextBoxNS.FastColoredTextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gbMessage = new System.Windows.Forms.GroupBox();
            this.cmbxMessages = new System.Windows.Forms.ComboBox();
            this.gbTopic = new System.Windows.Forms.GroupBox();
            this.cmbxTopics = new System.Windows.Forms.ComboBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslblFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.insertGuidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDatenowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDateAndTimenowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbMessage)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.gbMessage.SuspendLayout();
            this.gbTopic.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnSend,
            this.toolStripSeparator1,
            this.tsbtnOpenKafkaFile,
            this.tsbtnEditKafkaDefinitions,
            this.tstnSave,
            this.tsbtnZoomOut,
            this.tsbtnZoomIn,
            this.tslblZoom});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(960, 39);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnSend
            // 
            this.tsbtnSend.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSend.Image = global::Utilities.Properties.Resources.EmailSend_32;
            this.tsbtnSend.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSend.Name = "tsbtnSend";
            this.tsbtnSend.Size = new System.Drawing.Size(36, 36);
            this.tsbtnSend.Text = "Send message";
            this.tsbtnSend.Click += new System.EventHandler(this.tsbtnSend_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnOpenKafkaFile
            // 
            this.tsbtnOpenKafkaFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenKafkaFile.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenKafkaFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenKafkaFile.Name = "tsbtnOpenKafkaFile";
            this.tsbtnOpenKafkaFile.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenKafkaFile.Text = "Open Kafka configurations";
            this.tsbtnOpenKafkaFile.Click += new System.EventHandler(this.tsbtnOpenKafkaFile_Click);
            // 
            // tsbtnEditKafkaDefinitions
            // 
            this.tsbtnEditKafkaDefinitions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnEditKafkaDefinitions.Image = global::Utilities.Properties.Resources.EditDocument_32;
            this.tsbtnEditKafkaDefinitions.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnEditKafkaDefinitions.Name = "tsbtnEditKafkaDefinitions";
            this.tsbtnEditKafkaDefinitions.Size = new System.Drawing.Size(36, 36);
            this.tsbtnEditKafkaDefinitions.Text = "toolStripButton1";
            this.tsbtnEditKafkaDefinitions.Click += new System.EventHandler(this.tsbtnEditKafkaDefinitions_Click);
            // 
            // tstnSave
            // 
            this.tstnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tstnSave.Image = global::Utilities.Properties.Resources.SaveFile_32;
            this.tstnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tstnSave.Name = "tstnSave";
            this.tstnSave.Size = new System.Drawing.Size(36, 36);
            this.tstnSave.Text = "Save definition";
            this.tstnSave.Click += new System.EventHandler(this.tstnSave_Click);
            // 
            // tsbtnZoomOut
            // 
            this.tsbtnZoomOut.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbtnZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnZoomOut.Image = global::Utilities.Properties.Resources.ZoomOut_32;
            this.tsbtnZoomOut.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnZoomOut.Name = "tsbtnZoomOut";
            this.tsbtnZoomOut.Size = new System.Drawing.Size(36, 36);
            this.tsbtnZoomOut.Text = "toolStripButton1";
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
            this.tsbtnZoomIn.Text = "toolStripButton2";
            this.tsbtnZoomIn.Click += new System.EventHandler(this.tsbtnZoomIn_Click);
            // 
            // tslblZoom
            // 
            this.tslblZoom.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblZoom.Name = "tslblZoom";
            this.tslblZoom.Size = new System.Drawing.Size(70, 36);
            this.tslblZoom.Text = "Zoom 100%";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(960, 119);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuration";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtbPassword);
            this.groupBox5.Location = new System.Drawing.Point(612, 67);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(278, 42);
            this.groupBox5.TabIndex = 3;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Password";
            // 
            // txtbPassword
            // 
            this.txtbPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbPassword.Location = new System.Drawing.Point(3, 16);
            this.txtbPassword.Name = "txtbPassword";
            this.txtbPassword.PasswordChar = '*';
            this.txtbPassword.Size = new System.Drawing.Size(272, 20);
            this.txtbPassword.TabIndex = 0;
            this.txtbPassword.TextChanged += new System.EventHandler(this.txtbPassword_TextChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtbUserName);
            this.groupBox4.Location = new System.Drawing.Point(612, 19);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(278, 42);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "User name";
            // 
            // txtbUserName
            // 
            this.txtbUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbUserName.Location = new System.Drawing.Point(3, 16);
            this.txtbUserName.Name = "txtbUserName";
            this.txtbUserName.Size = new System.Drawing.Size(272, 20);
            this.txtbUserName.TabIndex = 0;
            this.txtbUserName.TextChanged += new System.EventHandler(this.txtbUserName_TextChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtbGroupId);
            this.groupBox3.Location = new System.Drawing.Point(12, 67);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(594, 42);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Group Id";
            // 
            // txtbGroupId
            // 
            this.txtbGroupId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbGroupId.Location = new System.Drawing.Point(3, 16);
            this.txtbGroupId.Name = "txtbGroupId";
            this.txtbGroupId.Size = new System.Drawing.Size(588, 20);
            this.txtbGroupId.TabIndex = 0;
            this.txtbGroupId.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtbServer);
            this.groupBox2.Location = new System.Drawing.Point(12, 19);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(594, 42);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Server";
            // 
            // txtbServer
            // 
            this.txtbServer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbServer.Location = new System.Drawing.Point(3, 16);
            this.txtbServer.Name = "txtbServer";
            this.txtbServer.Size = new System.Drawing.Size(588, 20);
            this.txtbServer.TabIndex = 0;
            this.txtbServer.TextChanged += new System.EventHandler(this.txtbServer_TextChanged);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.fctxtbMessage);
            this.groupBox6.Controls.Add(this.gbMessage);
            this.groupBox6.Controls.Add(this.gbTopic);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Location = new System.Drawing.Point(0, 182);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(960, 618);
            this.groupBox6.TabIndex = 2;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Message";
            // 
            // fctxtbMessage
            // 
            this.fctxtbMessage.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbMessage.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbMessage.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbMessage.BackBrush = null;
            this.fctxtbMessage.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbMessage.CharHeight = 14;
            this.fctxtbMessage.CharWidth = 8;
            this.fctxtbMessage.ContextMenuStrip = this.contextMenuStrip1;
            this.fctxtbMessage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbMessage.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbMessage.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbMessage.IsReplaceMode = false;
            this.fctxtbMessage.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbMessage.LeftBracket = '[';
            this.fctxtbMessage.LeftBracket2 = '{';
            this.fctxtbMessage.Location = new System.Drawing.Point(3, 100);
            this.fctxtbMessage.Name = "fctxtbMessage";
            this.fctxtbMessage.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbMessage.RightBracket = ']';
            this.fctxtbMessage.RightBracket2 = '}';
            this.fctxtbMessage.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbMessage.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbMessage.ServiceColors")));
            this.fctxtbMessage.Size = new System.Drawing.Size(954, 515);
            this.fctxtbMessage.TabIndex = 2;
            this.fctxtbMessage.Zoom = 100;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cutToolStripMenuItem,
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.toolStripMenuItem2,
            this.insertGuidToolStripMenuItem,
            this.insertDatenowToolStripMenuItem,
            this.insertDateAndTimenowToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 186);
            // 
            // cutToolStripMenuItem
            // 
            this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            this.cutToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.cutToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.cutToolStripMenuItem.Text = "&Cut";
            this.cutToolStripMenuItem.Click += new System.EventHandler(this.cutToolStripMenuItem_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.copyToolStripMenuItem.Text = "C&opy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.pasteToolStripMenuItem.Text = "&Paste";
            this.pasteToolStripMenuItem.Click += new System.EventHandler(this.pasteToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Delete;
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.deleteToolStripMenuItem.Text = "&Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // gbMessage
            // 
            this.gbMessage.Controls.Add(this.cmbxMessages);
            this.gbMessage.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbMessage.Location = new System.Drawing.Point(3, 58);
            this.gbMessage.Name = "gbMessage";
            this.gbMessage.Size = new System.Drawing.Size(954, 42);
            this.gbMessage.TabIndex = 3;
            this.gbMessage.TabStop = false;
            this.gbMessage.Text = "Message";
            // 
            // cmbxMessages
            // 
            this.cmbxMessages.DisplayMember = "Name";
            this.cmbxMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbxMessages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxMessages.Location = new System.Drawing.Point(3, 16);
            this.cmbxMessages.Name = "cmbxMessages";
            this.cmbxMessages.Size = new System.Drawing.Size(948, 21);
            this.cmbxMessages.TabIndex = 0;
            this.cmbxMessages.SelectedIndexChanged += new System.EventHandler(this.cmbxMessages_SelectedIndexChanged);
            // 
            // gbTopic
            // 
            this.gbTopic.Controls.Add(this.cmbxTopics);
            this.gbTopic.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbTopic.Location = new System.Drawing.Point(3, 16);
            this.gbTopic.Name = "gbTopic";
            this.gbTopic.Size = new System.Drawing.Size(954, 42);
            this.gbTopic.TabIndex = 1;
            this.gbTopic.TabStop = false;
            this.gbTopic.Text = "Topic";
            // 
            // cmbxTopics
            // 
            this.cmbxTopics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbxTopics.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxTopics.Location = new System.Drawing.Point(3, 16);
            this.cmbxTopics.Name = "cmbxTopics";
            this.cmbxTopics.Size = new System.Drawing.Size(948, 21);
            this.cmbxTopics.TabIndex = 0;
            this.cmbxTopics.SelectedIndexChanged += new System.EventHandler(this.cmbxTopics_SelectedIndexChanged);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tsslblFileName});
            this.statusStrip1.Location = new System.Drawing.Point(0, 800);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(960, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(25, 17);
            this.toolStripStatusLabel1.Text = "File";
            // 
            // tsslblFileName
            // 
            this.tsslblFileName.Name = "tsslblFileName";
            this.tsslblFileName.Size = new System.Drawing.Size(920, 17);
            this.tsslblFileName.Spring = true;
            this.tsslblFileName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(960, 24);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.newToolStripMenuItem,
            this.toolStripMenuItem1,
            this.editToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.openToolStripMenuItem.Text = "&Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.tsbtnOpenKafkaFile_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveToolStripMenuItem.Text = "&Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.tstnSave_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveAsToolStripMenuItem.Text = "Save &As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.newToolStripMenuItem.Text = "&New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(111, 6);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.editToolStripMenuItem.Text = "&Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.tsbtnEditKafkaDefinitions_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(213, 6);
            // 
            // insertGuidToolStripMenuItem
            // 
            this.insertGuidToolStripMenuItem.Name = "insertGuidToolStripMenuItem";
            this.insertGuidToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.insertGuidToolStripMenuItem.Text = "Insert &Guid";
            this.insertGuidToolStripMenuItem.Click += new System.EventHandler(this.insertGuidToolStripMenuItem_Click);
            // 
            // insertDatenowToolStripMenuItem
            // 
            this.insertDatenowToolStripMenuItem.Name = "insertDatenowToolStripMenuItem";
            this.insertDatenowToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.insertDatenowToolStripMenuItem.Text = "Insert &Date (now)";
            this.insertDatenowToolStripMenuItem.Click += new System.EventHandler(this.insertDatenowToolStripMenuItem_Click);
            // 
            // insertDateAndTimenowToolStripMenuItem
            // 
            this.insertDateAndTimenowToolStripMenuItem.Name = "insertDateAndTimenowToolStripMenuItem";
            this.insertDateAndTimenowToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.insertDateAndTimenowToolStripMenuItem.Text = "Insert Date and &Time (now)";
            this.insertDateAndTimenowToolStripMenuItem.Click += new System.EventHandler(this.insertDateAndTimenowToolStripMenuItem_Click);
            // 
            // KafkaProducer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 822);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "KafkaProducer";
            this.Text = "Kafka Producer";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbMessage)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.gbMessage.ResumeLayout(false);
            this.gbTopic.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtbPassword;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtbUserName;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbGroupId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtbServer;
        private System.Windows.Forms.GroupBox groupBox6;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbMessage;
        private System.Windows.Forms.GroupBox gbTopic;
        private System.Windows.Forms.ComboBox cmbxTopics;
        private System.Windows.Forms.ToolStripButton tsbtnSend;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnOpenKafkaFile;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel tsslblFileName;
        private System.Windows.Forms.ToolStripButton tsbtnEditKafkaDefinitions;
        private System.Windows.Forms.ToolStripButton tstnSave;
        private System.Windows.Forms.ToolStripButton tsbtnZoomOut;
        private System.Windows.Forms.ToolStripButton tsbtnZoomIn;
        private System.Windows.Forms.GroupBox gbMessage;
        private System.Windows.Forms.ComboBox cmbxMessages;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel tslblZoom;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem insertGuidToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertDatenowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertDateAndTimenowToolStripMenuItem;
    }
}