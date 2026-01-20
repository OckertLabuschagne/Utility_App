namespace Utilities.Dialogs
{
    partial class CommandEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommandEditor));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.commandsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteSelectedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnOpenCommandFile = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSaveCommandFile = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnAddNewCommand = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDeleteSelectedCommand = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbxCommands = new System.Windows.Forms.ListBox();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.gbCommand = new System.Windows.Forms.GroupBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.fctxtbCommand = new FastColoredTextBoxNS.FastColoredTextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.insertGuidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDatenowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDateAndTimenowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.pasteFromVariablesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToVariablesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.addMutationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addQueryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tscmbsAction = new System.Windows.Forms.ToolStripComboBox();
            this.tscmbxActionType = new System.Windows.Forms.ToolStripComboBox();
            this.tsbtnCreateInput = new System.Windows.Forms.ToolStripButton();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.fctxtbVariables = new FastColoredTextBoxNS.FastColoredTextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtbURL = new System.Windows.Forms.TextBox();
            this.cmsUrls = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtbDescription = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbName = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvUrls = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitter3 = new System.Windows.Forms.Splitter();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbCommand.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbCommand)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbVariables)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrls)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.commandsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1152, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.toolStripMenuItem1,
            this.closeToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.newToolStripMenuItem.Text = "&New";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.openToolStripMenuItem.Text = "&Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.tsbtnOpenCommandFile_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveToolStripMenuItem.Text = "&Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.tsbtnSaveCommandFile_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveAsToolStripMenuItem.Text = "Save &As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(111, 6);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.closeToolStripMenuItem.Text = "&Close";
            // 
            // commandsToolStripMenuItem
            // 
            this.commandsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewToolStripMenuItem,
            this.deleteSelectedToolStripMenuItem});
            this.commandsToolStripMenuItem.Name = "commandsToolStripMenuItem";
            this.commandsToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
            this.commandsToolStripMenuItem.Text = "&Commands";
            // 
            // addNewToolStripMenuItem
            // 
            this.addNewToolStripMenuItem.Name = "addNewToolStripMenuItem";
            this.addNewToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.addNewToolStripMenuItem.Text = "&Add New";
            this.addNewToolStripMenuItem.Click += new System.EventHandler(this.tsbtnAddNewCommand_Click);
            // 
            // deleteSelectedToolStripMenuItem
            // 
            this.deleteSelectedToolStripMenuItem.Enabled = false;
            this.deleteSelectedToolStripMenuItem.Name = "deleteSelectedToolStripMenuItem";
            this.deleteSelectedToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.deleteSelectedToolStripMenuItem.Text = "&Delete Selected";
            this.deleteSelectedToolStripMenuItem.Click += new System.EventHandler(this.tsbtnDeleteSelectedCommand_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnOpenCommandFile,
            this.tsbtnSaveCommandFile,
            this.toolStripSeparator1,
            this.tsbtnAddNewCommand,
            this.tsbtnDeleteSelectedCommand});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1152, 39);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnOpenCommandFile
            // 
            this.tsbtnOpenCommandFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenCommandFile.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenCommandFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenCommandFile.Name = "tsbtnOpenCommandFile";
            this.tsbtnOpenCommandFile.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenCommandFile.Text = "Open command file";
            this.tsbtnOpenCommandFile.Click += new System.EventHandler(this.tsbtnOpenCommandFile_Click);
            // 
            // tsbtnSaveCommandFile
            // 
            this.tsbtnSaveCommandFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSaveCommandFile.Image = global::Utilities.Properties.Resources.SaveFile_32;
            this.tsbtnSaveCommandFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSaveCommandFile.Name = "tsbtnSaveCommandFile";
            this.tsbtnSaveCommandFile.Size = new System.Drawing.Size(36, 36);
            this.tsbtnSaveCommandFile.Text = "Save command file";
            this.tsbtnSaveCommandFile.Click += new System.EventHandler(this.tsbtnSaveCommandFile_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnAddNewCommand
            // 
            this.tsbtnAddNewCommand.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddNewCommand.Image = global::Utilities.Properties.Resources.GreenAdd_32;
            this.tsbtnAddNewCommand.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddNewCommand.Name = "tsbtnAddNewCommand";
            this.tsbtnAddNewCommand.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddNewCommand.Text = "Add new command";
            this.tsbtnAddNewCommand.Click += new System.EventHandler(this.tsbtnAddNewCommand_Click);
            // 
            // tsbtnDeleteSelectedCommand
            // 
            this.tsbtnDeleteSelectedCommand.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDeleteSelectedCommand.Enabled = false;
            this.tsbtnDeleteSelectedCommand.Image = global::Utilities.Properties.Resources.RedDelete_32;
            this.tsbtnDeleteSelectedCommand.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDeleteSelectedCommand.Name = "tsbtnDeleteSelectedCommand";
            this.tsbtnDeleteSelectedCommand.Size = new System.Drawing.Size(36, 36);
            this.tsbtnDeleteSelectedCommand.Text = "Delete selected command";
            this.tsbtnDeleteSelectedCommand.Click += new System.EventHandler(this.tsbtnDeleteSelectedCommand_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 758);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1152, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbxCommands);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 166);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(275, 592);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Commands";
            // 
            // lbxCommands
            // 
            this.lbxCommands.DisplayMember = "Name";
            this.lbxCommands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxCommands.FormattingEnabled = true;
            this.lbxCommands.IntegralHeight = false;
            this.lbxCommands.Location = new System.Drawing.Point(3, 16);
            this.lbxCommands.Name = "lbxCommands";
            this.lbxCommands.Size = new System.Drawing.Size(269, 573);
            this.lbxCommands.Sorted = true;
            this.lbxCommands.TabIndex = 0;
            this.lbxCommands.SelectedIndexChanged += new System.EventHandler(this.lbxCommands_SelectedIndexChanged);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(275, 166);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 592);
            this.splitter1.TabIndex = 4;
            this.splitter1.TabStop = false;
            // 
            // gbCommand
            // 
            this.gbCommand.Controls.Add(this.groupBox7);
            this.gbCommand.Controls.Add(this.splitter2);
            this.gbCommand.Controls.Add(this.groupBox6);
            this.gbCommand.Controls.Add(this.groupBox5);
            this.gbCommand.Controls.Add(this.groupBox4);
            this.gbCommand.Controls.Add(this.groupBox3);
            this.gbCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCommand.Enabled = false;
            this.gbCommand.Location = new System.Drawing.Point(278, 166);
            this.gbCommand.Name = "gbCommand";
            this.gbCommand.Size = new System.Drawing.Size(874, 592);
            this.gbCommand.TabIndex = 5;
            this.gbCommand.TabStop = false;
            this.gbCommand.Text = "Command";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.fctxtbCommand);
            this.groupBox7.Controls.Add(this.toolStrip2);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox7.Location = new System.Drawing.Point(3, 151);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(516, 438);
            this.groupBox7.TabIndex = 5;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Command";
            // 
            // fctxtbCommand
            // 
            this.fctxtbCommand.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbCommand.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbCommand.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbCommand.BackBrush = null;
            this.fctxtbCommand.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbCommand.CharHeight = 14;
            this.fctxtbCommand.CharWidth = 8;
            this.fctxtbCommand.ContextMenuStrip = this.contextMenuStrip1;
            this.fctxtbCommand.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbCommand.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbCommand.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbCommand.IsReplaceMode = false;
            this.fctxtbCommand.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbCommand.LeftBracket = '[';
            this.fctxtbCommand.LeftBracket2 = '{';
            this.fctxtbCommand.Location = new System.Drawing.Point(3, 55);
            this.fctxtbCommand.Name = "fctxtbCommand";
            this.fctxtbCommand.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbCommand.RightBracket = ']';
            this.fctxtbCommand.RightBracket2 = '}';
            this.fctxtbCommand.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbCommand.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbCommand.ServiceColors")));
            this.fctxtbCommand.Size = new System.Drawing.Size(510, 380);
            this.fctxtbCommand.TabIndex = 0;
            this.fctxtbCommand.Zoom = 100;
            this.fctxtbCommand.TextChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.CommandChanged);
            this.fctxtbCommand.Leave += new System.EventHandler(this.fctxtbCommand_Leave);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem,
            this.toolStripSeparator2,
            this.insertGuidToolStripMenuItem,
            this.insertDatenowToolStripMenuItem,
            this.insertDateAndTimenowToolStripMenuItem,
            this.toolStripMenuItem2,
            this.pasteFromVariablesToolStripMenuItem,
            this.addToVariablesToolStripMenuItem,
            this.toolStripMenuItem3,
            this.addMutationToolStripMenuItem,
            this.addQueryToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 242);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.copyToolStripMenuItem.Text = "&Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.pasteToolStripMenuItem.Text = "&Paste";
            this.pasteToolStripMenuItem.Click += new System.EventHandler(this.pasteToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(213, 6);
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
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(213, 6);
            // 
            // pasteFromVariablesToolStripMenuItem
            // 
            this.pasteFromVariablesToolStripMenuItem.Name = "pasteFromVariablesToolStripMenuItem";
            this.pasteFromVariablesToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.pasteFromVariablesToolStripMenuItem.Text = "Paste From Variables";
            this.pasteFromVariablesToolStripMenuItem.Click += new System.EventHandler(this.pasteFromVariablesToolStripMenuItem_Click);
            // 
            // addToVariablesToolStripMenuItem
            // 
            this.addToVariablesToolStripMenuItem.Name = "addToVariablesToolStripMenuItem";
            this.addToVariablesToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.addToVariablesToolStripMenuItem.Text = "Add To Variables";
            this.addToVariablesToolStripMenuItem.Click += new System.EventHandler(this.addToVariablesToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(213, 6);
            // 
            // addMutationToolStripMenuItem
            // 
            this.addMutationToolStripMenuItem.Name = "addMutationToolStripMenuItem";
            this.addMutationToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.addMutationToolStripMenuItem.Text = "Add &Mutation";
            // 
            // addQueryToolStripMenuItem
            // 
            this.addQueryToolStripMenuItem.Name = "addQueryToolStripMenuItem";
            this.addQueryToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.addQueryToolStripMenuItem.Text = "Add &Query";
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.tscmbsAction,
            this.tscmbxActionType,
            this.tsbtnCreateInput});
            this.toolStrip2.Location = new System.Drawing.Point(3, 16);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(510, 39);
            this.toolStrip2.TabIndex = 1;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(42, 36);
            this.toolStripLabel1.Text = "Action";
            // 
            // tscmbsAction
            // 
            this.tscmbsAction.Items.AddRange(new object[] {
            "Mutation",
            "Query"});
            this.tscmbsAction.Name = "tscmbsAction";
            this.tscmbsAction.Size = new System.Drawing.Size(121, 39);
            this.tscmbsAction.SelectedIndexChanged += new System.EventHandler(this.tscmbxAction_SelectedIndexChanged);
            // 
            // tscmbxActionType
            // 
            this.tscmbxActionType.Name = "tscmbxActionType";
            this.tscmbxActionType.Size = new System.Drawing.Size(121, 39);
            this.tscmbxActionType.Sorted = true;
            this.tscmbxActionType.SelectedIndexChanged += new System.EventHandler(this.tscmbxActionType_SelectedIndexChanged);
            // 
            // tsbtnCreateInput
            // 
            this.tsbtnCreateInput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCreateInput.Image = global::Utilities.Properties.Resources.GreenAdd_32;
            this.tsbtnCreateInput.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCreateInput.Name = "tsbtnCreateInput";
            this.tsbtnCreateInput.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCreateInput.Text = "Create";
            this.tsbtnCreateInput.Click += new System.EventHandler(this.tsbtnCreateInput_Click);
            // 
            // splitter2
            // 
            this.splitter2.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitter2.Location = new System.Drawing.Point(519, 151);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(3, 438);
            this.splitter2.TabIndex = 4;
            this.splitter2.TabStop = false;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.fctxtbVariables);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox6.Location = new System.Drawing.Point(522, 151);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(349, 438);
            this.groupBox6.TabIndex = 3;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Variables";
            // 
            // fctxtbVariables
            // 
            this.fctxtbVariables.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbVariables.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbVariables.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbVariables.BackBrush = null;
            this.fctxtbVariables.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbVariables.CharHeight = 14;
            this.fctxtbVariables.CharWidth = 8;
            this.fctxtbVariables.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbVariables.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbVariables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbVariables.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbVariables.IsReplaceMode = false;
            this.fctxtbVariables.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbVariables.LeftBracket = '[';
            this.fctxtbVariables.LeftBracket2 = '{';
            this.fctxtbVariables.Location = new System.Drawing.Point(3, 16);
            this.fctxtbVariables.Name = "fctxtbVariables";
            this.fctxtbVariables.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbVariables.RightBracket = ']';
            this.fctxtbVariables.RightBracket2 = '}';
            this.fctxtbVariables.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbVariables.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbVariables.ServiceColors")));
            this.fctxtbVariables.Size = new System.Drawing.Size(343, 419);
            this.fctxtbVariables.TabIndex = 1;
            this.fctxtbVariables.Zoom = 100;
            this.fctxtbVariables.TextChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.CommandChanged);
            this.fctxtbVariables.Leave += new System.EventHandler(this.fctxtbVariables_Leave);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtbURL);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox5.Location = new System.Drawing.Point(3, 106);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(868, 45);
            this.groupBox5.TabIndex = 2;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "URL";
            // 
            // txtbURL
            // 
            this.txtbURL.ContextMenuStrip = this.cmsUrls;
            this.txtbURL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbURL.Location = new System.Drawing.Point(3, 16);
            this.txtbURL.Name = "txtbURL";
            this.txtbURL.Size = new System.Drawing.Size(862, 20);
            this.txtbURL.TabIndex = 0;
            this.txtbURL.TextChanged += new System.EventHandler(this.ValueChanged);
            this.txtbURL.Leave += new System.EventHandler(this.txtbURL_Leave);
            // 
            // cmsUrls
            // 
            this.cmsUrls.Name = "cmsUrls";
            this.cmsUrls.Size = new System.Drawing.Size(61, 4);
            this.cmsUrls.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.cmsUrls_ItemClicked);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtbDescription);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Location = new System.Drawing.Point(3, 61);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(868, 45);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Description";
            // 
            // txtbDescription
            // 
            this.txtbDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbDescription.Location = new System.Drawing.Point(3, 16);
            this.txtbDescription.Name = "txtbDescription";
            this.txtbDescription.Size = new System.Drawing.Size(862, 20);
            this.txtbDescription.TabIndex = 0;
            this.txtbDescription.TextChanged += new System.EventHandler(this.ValueChanged);
            this.txtbDescription.Leave += new System.EventHandler(this.txtbDescription_Leave);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtbName);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(3, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(868, 45);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Name";
            // 
            // txtbName
            // 
            this.txtbName.ContextMenuStrip = this.cmsUrls;
            this.txtbName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbName.Location = new System.Drawing.Point(3, 16);
            this.txtbName.Name = "txtbName";
            this.txtbName.Size = new System.Drawing.Size(862, 20);
            this.txtbName.TabIndex = 0;
            this.txtbName.TextChanged += new System.EventHandler(this.ValueChanged);
            this.txtbName.Leave += new System.EventHandler(this.txtbName_Leave);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvUrls);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(0, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1152, 100);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "URLs";
            // 
            // dgvUrls
            // 
            this.dgvUrls.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrls.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            this.dgvUrls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUrls.Location = new System.Drawing.Point(3, 16);
            this.dgvUrls.Name = "dgvUrls";
            this.dgvUrls.Size = new System.Drawing.Size(1146, 81);
            this.dgvUrls.TabIndex = 0;
            this.dgvUrls.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrls_CellEndEdit);
            this.dgvUrls.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvUrls_RowsAdded);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "URL";
            this.Column1.Name = "Column1";
            // 
            // splitter3
            // 
            this.splitter3.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitter3.Location = new System.Drawing.Point(0, 163);
            this.splitter3.Name = "splitter3";
            this.splitter3.Size = new System.Drawing.Size(1152, 3);
            this.splitter3.TabIndex = 7;
            this.splitter3.TabStop = false;
            // 
            // CommandEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1152, 780);
            this.Controls.Add(this.gbCommand);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.splitter3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "CommandEditor";
            this.Text = "Command Editor";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.gbCommand.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbCommand)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbVariables)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrls)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem commandsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteSelectedToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnOpenCommandFile;
        private System.Windows.Forms.ToolStripButton tsbtnSaveCommandFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnAddNewCommand;
        private System.Windows.Forms.ToolStripButton tsbtnDeleteSelectedCommand;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox gbCommand;
        private System.Windows.Forms.GroupBox groupBox7;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbCommand;
        private System.Windows.Forms.Splitter splitter2;
        private System.Windows.Forms.GroupBox groupBox6;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbVariables;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtbURL;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtbDescription;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbName;
        private System.Windows.Forms.ListBox lbxCommands;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripComboBox tscmbsAction;
        private System.Windows.Forms.ToolStripComboBox tscmbxActionType;
        private System.Windows.Forms.ToolStripButton tsbtnCreateInput;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvUrls;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Splitter splitter3;
        private System.Windows.Forms.ContextMenuStrip cmsUrls;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem insertGuidToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertDatenowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertDateAndTimenowToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem pasteFromVariablesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToVariablesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem addMutationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addQueryToolStripMenuItem;
    }
}