namespace Utilities.Dialogs
{
    partial class ConfigFIleUtilities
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigFIleUtilities));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openClientListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnOpenClientList = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chbxClient = new System.Windows.Forms.CheckedListBox();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.fctxtbExtractedValues = new FastColoredTextBoxNS.FastColoredTextBox();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAxtract = new System.Windows.Forms.ToolStripButton();
            this.tsbtnExtractAll = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSaveExtracts = new System.Windows.Forms.ToolStripButton();
            this.cbxCheckAll = new System.Windows.Forms.CheckBox();
            this.xmlvDocument = new Utilities.UserControls.XmlVisualizer();
            this.uicTarget = new Utilities.UserControls.UserInputControl();
            this.uicSVNFilePath = new Utilities.UserControls.UserInputControl();
            this.uicSVNBaseUrl = new Utilities.UserControls.UserInputControl();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslblErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslblProgress = new System.Windows.Forms.ToolStripStatusLabel();
            this.tspbProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbExtractedValues)).BeginInit();
            this.toolStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1583, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openClientListToolStripMenuItem,
            this.toolStripMenuItem1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // openClientListToolStripMenuItem
            // 
            this.openClientListToolStripMenuItem.Name = "openClientListToolStripMenuItem";
            this.openClientListToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.openClientListToolStripMenuItem.Text = "&Open Client List";
            this.openClientListToolStripMenuItem.Click += new System.EventHandler(this.tsbtnOpenClientList_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(155, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tsslblErrors,
            this.tsslblProgress,
            this.tspbProgress});
            this.statusStrip1.Location = new System.Drawing.Point(0, 636);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1583, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnOpenClientList,
            this.toolStripSeparator1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1583, 39);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnOpenClientList
            // 
            this.tsbtnOpenClientList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenClientList.Image = global::Utilities.Properties.Resources.Open_Checklist_32;
            this.tsbtnOpenClientList.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenClientList.Name = "tsbtnOpenClientList";
            this.tsbtnOpenClientList.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenClientList.Text = "toolStripButton1";
            this.tsbtnOpenClientList.Click += new System.EventHandler(this.tsbtnOpenClientList_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chbxClient);
            this.groupBox1.Controls.Add(this.cbxCheckAll);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(204, 573);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Customer codes";
            // 
            // chbxClient
            // 
            this.chbxClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chbxClient.FormattingEnabled = true;
            this.chbxClient.Location = new System.Drawing.Point(3, 33);
            this.chbxClient.Name = "chbxClient";
            this.chbxClient.Size = new System.Drawing.Size(198, 537);
            this.chbxClient.TabIndex = 0;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(204, 63);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 573);
            this.splitter1.TabIndex = 4;
            this.splitter1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.uicTarget);
            this.groupBox2.Controls.Add(this.uicSVNFilePath);
            this.groupBox2.Controls.Add(this.uicSVNBaseUrl);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(207, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1376, 115);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SVN Information";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.xmlvDocument);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox3.Location = new System.Drawing.Point(207, 178);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(769, 458);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Data Extract Nodes";
            // 
            // splitter2
            // 
            this.splitter2.Location = new System.Drawing.Point(976, 178);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(3, 458);
            this.splitter2.TabIndex = 7;
            this.splitter2.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.fctxtbExtractedValues);
            this.groupBox4.Controls.Add(this.toolStrip2);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(979, 178);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(604, 458);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Extracted Data";
            // 
            // fctxtbExtractedValues
            // 
            this.fctxtbExtractedValues.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbExtractedValues.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*" +
    "(?<range>:)\\s*(?<range>[^;]+);";
            this.fctxtbExtractedValues.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbExtractedValues.BackBrush = null;
            this.fctxtbExtractedValues.CharHeight = 14;
            this.fctxtbExtractedValues.CharWidth = 8;
            this.fctxtbExtractedValues.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbExtractedValues.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbExtractedValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbExtractedValues.IsReplaceMode = false;
            this.fctxtbExtractedValues.Language = FastColoredTextBoxNS.Language.XML;
            this.fctxtbExtractedValues.Location = new System.Drawing.Point(3, 55);
            this.fctxtbExtractedValues.Name = "fctxtbExtractedValues";
            this.fctxtbExtractedValues.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbExtractedValues.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbExtractedValues.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbExtractedValues.ServiceColors")));
            this.fctxtbExtractedValues.Size = new System.Drawing.Size(598, 400);
            this.fctxtbExtractedValues.TabIndex = 1;
            this.fctxtbExtractedValues.Zoom = 100;
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAxtract,
            this.tsbtnExtractAll,
            this.tsbtnSaveExtracts});
            this.toolStrip2.Location = new System.Drawing.Point(3, 16);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(598, 39);
            this.toolStrip2.TabIndex = 0;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // tsbtnAxtract
            // 
            this.tsbtnAxtract.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAxtract.Image = global::Utilities.Properties.Resources.Refresh_32;
            this.tsbtnAxtract.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAxtract.Name = "tsbtnAxtract";
            this.tsbtnAxtract.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAxtract.Text = "Extract value from current config";
            this.tsbtnAxtract.Click += new System.EventHandler(this.tsbtnAxtract_Click);
            // 
            // tsbtnExtractAll
            // 
            this.tsbtnExtractAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnExtractAll.Image = global::Utilities.Properties.Resources.base_exclamationmark_32;
            this.tsbtnExtractAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnExtractAll.Name = "tsbtnExtractAll";
            this.tsbtnExtractAll.Size = new System.Drawing.Size(36, 36);
            this.tsbtnExtractAll.Text = "Extract the value from all checked customers,";
            this.tsbtnExtractAll.Click += new System.EventHandler(this.tsbtnExtractAll_Click);
            // 
            // tsbtnSaveExtracts
            // 
            this.tsbtnSaveExtracts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSaveExtracts.Image = global::Utilities.Properties.Resources.SaveFile_32;
            this.tsbtnSaveExtracts.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSaveExtracts.Name = "tsbtnSaveExtracts";
            this.tsbtnSaveExtracts.Size = new System.Drawing.Size(36, 36);
            this.tsbtnSaveExtracts.Text = "Save the extracted values";
            this.tsbtnSaveExtracts.Click += new System.EventHandler(this.tsbtnSaveExtracts_Click);
            // 
            // cbxCheckAll
            // 
            this.cbxCheckAll.AutoSize = true;
            this.cbxCheckAll.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbxCheckAll.Location = new System.Drawing.Point(3, 16);
            this.cbxCheckAll.Name = "cbxCheckAll";
            this.cbxCheckAll.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.cbxCheckAll.Size = new System.Drawing.Size(198, 17);
            this.cbxCheckAll.TabIndex = 1;
            this.cbxCheckAll.Text = "Check All";
            this.cbxCheckAll.UseVisualStyleBackColor = true;
            this.cbxCheckAll.CheckedChanged += new System.EventHandler(this.cbxCheckAll_CheckedChanged);
            // 
            // xmlvDocument
            // 
            this.xmlvDocument.CheckBoxes = true;
            this.xmlvDocument.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xmlvDocument.Document = null;
            this.xmlvDocument.IncludeAttributesInTree = true;
            this.xmlvDocument.Location = new System.Drawing.Point(3, 16);
            this.xmlvDocument.Name = "xmlvDocument";
            this.xmlvDocument.Size = new System.Drawing.Size(763, 439);
            this.xmlvDocument.TabIndex = 0;
            // 
            // uicTarget
            // 
            this.uicTarget.ButtonText = "...";
            this.uicTarget.CaptionText = "Target Path";
            this.uicTarget.DisplayMember = null;
            this.uicTarget.Format = "{0}";
            this.uicTarget.HasButton = true;
            this.uicTarget.InputType = Utilities.UserControls.InputType.String;
            this.uicTarget.Items = null;
            this.uicTarget.Location = new System.Drawing.Point(6, 67);
            this.uicTarget.MultiLine = false;
            this.uicTarget.Name = "uicTarget";
            this.uicTarget.PasswordChar = '\0';
            this.uicTarget.SelectValue = false;
            this.uicTarget.Size = new System.Drawing.Size(763, 42);
            this.uicTarget.TabIndex = 2;
            this.uicTarget.Value = null;
            this.uicTarget.ValueChanged += new System.EventHandler(this.uicTarget_ValueChanged);
            this.uicTarget.ButtonClicked += new System.EventHandler(this.uicTarget_ButtonClicked);
            // 
            // uicSVNFilePath
            // 
            this.uicSVNFilePath.ButtonText = "...";
            this.uicSVNFilePath.CaptionText = "SVN File Path";
            this.uicSVNFilePath.DisplayMember = null;
            this.uicSVNFilePath.Format = "{0}";
            this.uicSVNFilePath.HasButton = false;
            this.uicSVNFilePath.InputType = Utilities.UserControls.InputType.String;
            this.uicSVNFilePath.Items = null;
            this.uicSVNFilePath.Location = new System.Drawing.Point(601, 19);
            this.uicSVNFilePath.MultiLine = false;
            this.uicSVNFilePath.Name = "uicSVNFilePath";
            this.uicSVNFilePath.PasswordChar = '\0';
            this.uicSVNFilePath.SelectValue = false;
            this.uicSVNFilePath.Size = new System.Drawing.Size(589, 42);
            this.uicSVNFilePath.TabIndex = 1;
            this.uicSVNFilePath.Value = null;
            this.uicSVNFilePath.ValueChanged += new System.EventHandler(this.uicSVNFilePath_ValueChanged);
            // 
            // uicSVNBaseUrl
            // 
            this.uicSVNBaseUrl.ButtonText = "...";
            this.uicSVNBaseUrl.CaptionText = "SVN Base URL";
            this.uicSVNBaseUrl.DisplayMember = null;
            this.uicSVNBaseUrl.Format = "{0}";
            this.uicSVNBaseUrl.HasButton = false;
            this.uicSVNBaseUrl.InputType = Utilities.UserControls.InputType.String;
            this.uicSVNBaseUrl.Items = null;
            this.uicSVNBaseUrl.Location = new System.Drawing.Point(6, 19);
            this.uicSVNBaseUrl.MultiLine = false;
            this.uicSVNBaseUrl.Name = "uicSVNBaseUrl";
            this.uicSVNBaseUrl.PasswordChar = '\0';
            this.uicSVNBaseUrl.SelectValue = false;
            this.uicSVNBaseUrl.Size = new System.Drawing.Size(589, 42);
            this.uicSVNBaseUrl.TabIndex = 0;
            this.uicSVNBaseUrl.Value = null;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(68, 17);
            this.toolStripStatusLabel1.Text = "Error Count";
            // 
            // tsslblErrors
            // 
            this.tsslblErrors.Name = "tsslblErrors";
            this.tsslblErrors.Size = new System.Drawing.Size(1071, 17);
            this.tsslblErrors.Spring = true;
            this.tsslblErrors.Text = "0";
            this.tsslblErrors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tsslblProgress
            // 
            this.tsslblProgress.Name = "tsslblProgress";
            this.tsslblProgress.Size = new System.Drawing.Size(96, 17);
            this.tsslblProgress.Text = "Procession 0 of 0";
            // 
            // tspbProgress
            // 
            this.tspbProgress.Name = "tspbProgress";
            this.tspbProgress.Size = new System.Drawing.Size(300, 16);
            // 
            // ConfigFIleUtilities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1583, 658);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.splitter2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ConfigFIleUtilities";
            this.Text = "Config FIle Batch Utilities";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbExtractedValues)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openClientListToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnOpenClientList;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckedListBox chbxClient;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Splitter splitter2;
        private UserControls.UserInputControl uicSVNBaseUrl;
        private System.Windows.Forms.GroupBox groupBox4;
        private UserControls.UserInputControl uicTarget;
        private UserControls.UserInputControl uicSVNFilePath;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbExtractedValues;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton tsbtnAxtract;
        private System.Windows.Forms.ToolStripButton tsbtnExtractAll;
        private UserControls.XmlVisualizer xmlvDocument;
        private System.Windows.Forms.ToolStripButton tsbtnSaveExtracts;
        private System.Windows.Forms.CheckBox cbxCheckAll;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel tsslblErrors;
        private System.Windows.Forms.ToolStripStatusLabel tsslblProgress;
        private System.Windows.Forms.ToolStripProgressBar tspbProgress;
    }
}