namespace Utilities.Dialogs
{
    partial class JsonLogFileViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JsonLogFileViewer));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnOpen = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbxLogEntries = new System.Windows.Forms.ListBox();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.fctxtbLogDetail = new FastColoredTextBoxNS.FastColoredTextBox();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.fctxtbErrorMessage = new FastColoredTextBoxNS.FastColoredTextBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tstxtbFilter = new System.Windows.Forms.ToolStripTextBox();
            this.tsbtnApplyFilter = new System.Windows.Forms.ToolStripButton();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbLogDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbErrorMessage)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1060, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.openToolStripMenuItem.Text = "&Open";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnOpen,
            this.toolStripSeparator1,
            this.toolStripLabel1,
            this.tstxtbFilter,
            this.tsbtnApplyFilter});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1060, 39);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnOpen
            // 
            this.tsbtnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpen.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpen.Name = "tsbtnOpen";
            this.tsbtnOpen.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpen.Text = "Open log file";
            this.tsbtnOpen.Click += new System.EventHandler(this.stbtnOpen_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tsslblCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 706);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1060, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbxLogEntries);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(313, 643);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Log Entries";
            // 
            // lbxLogEntries
            // 
            this.lbxLogEntries.DisplayMember = "Key";
            this.lbxLogEntries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxLogEntries.FormatString = "yyyy-MM-dd hh:mm:ss";
            this.lbxLogEntries.FormattingEnabled = true;
            this.lbxLogEntries.Location = new System.Drawing.Point(3, 16);
            this.lbxLogEntries.Name = "lbxLogEntries";
            this.lbxLogEntries.Size = new System.Drawing.Size(307, 624);
            this.lbxLogEntries.Sorted = true;
            this.lbxLogEntries.TabIndex = 0;
            this.lbxLogEntries.SelectedIndexChanged += new System.EventHandler(this.lbxLogEntries_SelectedIndexChanged);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(313, 63);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 643);
            this.splitter1.TabIndex = 4;
            this.splitter1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.fctxtbLogDetail);
            this.groupBox2.Controls.Add(this.splitter2);
            this.groupBox2.Controls.Add(this.fctxtbErrorMessage);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(316, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(744, 643);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Log Details";
            // 
            // fctxtbLogDetail
            // 
            this.fctxtbLogDetail.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbLogDetail.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbLogDetail.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbLogDetail.BackBrush = null;
            this.fctxtbLogDetail.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbLogDetail.CharHeight = 14;
            this.fctxtbLogDetail.CharWidth = 8;
            this.fctxtbLogDetail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbLogDetail.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbLogDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbLogDetail.IsReplaceMode = false;
            this.fctxtbLogDetail.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbLogDetail.LeftBracket = '[';
            this.fctxtbLogDetail.LeftBracket2 = '{';
            this.fctxtbLogDetail.Location = new System.Drawing.Point(3, 16);
            this.fctxtbLogDetail.Name = "fctxtbLogDetail";
            this.fctxtbLogDetail.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbLogDetail.ReadOnly = true;
            this.fctxtbLogDetail.RightBracket = ']';
            this.fctxtbLogDetail.RightBracket2 = '}';
            this.fctxtbLogDetail.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbLogDetail.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbLogDetail.ServiceColors")));
            this.fctxtbLogDetail.Size = new System.Drawing.Size(738, 471);
            this.fctxtbLogDetail.TabIndex = 0;
            this.fctxtbLogDetail.Zoom = 100;
            // 
            // splitter2
            // 
            this.splitter2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitter2.Location = new System.Drawing.Point(3, 487);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(738, 3);
            this.splitter2.TabIndex = 2;
            this.splitter2.TabStop = false;
            // 
            // fctxtbErrorMessage
            // 
            this.fctxtbErrorMessage.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbErrorMessage.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*" +
    "(?<range>:)\\s*(?<range>[^;]+);";
            this.fctxtbErrorMessage.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbErrorMessage.BackBrush = null;
            this.fctxtbErrorMessage.CharHeight = 14;
            this.fctxtbErrorMessage.CharWidth = 8;
            this.fctxtbErrorMessage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbErrorMessage.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbErrorMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.fctxtbErrorMessage.IsReplaceMode = false;
            this.fctxtbErrorMessage.Location = new System.Drawing.Point(3, 490);
            this.fctxtbErrorMessage.Name = "fctxtbErrorMessage";
            this.fctxtbErrorMessage.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbErrorMessage.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbErrorMessage.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbErrorMessage.ServiceColors")));
            this.fctxtbErrorMessage.Size = new System.Drawing.Size(738, 150);
            this.fctxtbErrorMessage.TabIndex = 1;
            this.fctxtbErrorMessage.Zoom = 100;
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(54, 36);
            this.toolStripLabel1.Text = "Contains";
            // 
            // tstxtbFilter
            // 
            this.tstxtbFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tstxtbFilter.Name = "tstxtbFilter";
            this.tstxtbFilter.Size = new System.Drawing.Size(100, 39);
            // 
            // tsbtnApplyFilter
            // 
            this.tsbtnApplyFilter.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnApplyFilter.Image = global::Utilities.Properties.Resources.FilterList_32;
            this.tsbtnApplyFilter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnApplyFilter.Name = "tsbtnApplyFilter";
            this.tsbtnApplyFilter.Size = new System.Drawing.Size(36, 36);
            this.tsbtnApplyFilter.Text = "Find Log Entries";
            this.tsbtnApplyFilter.Click += new System.EventHandler(this.tsbtnApplyFilter_Click);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(126, 17);
            this.toolStripStatusLabel1.Text = "Number of log entries:";
            // 
            // tsslblCount
            // 
            this.tsslblCount.Name = "tsslblCount";
            this.tsslblCount.Size = new System.Drawing.Size(13, 17);
            this.tsslblCount.Text = "0";
            // 
            // JsonLogFileViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 728);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "JsonLogFileViewer";
            this.Text = "Json Log File Viewer";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbLogDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbErrorMessage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnOpen;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lbxLogEntries;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox groupBox2;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbLogDetail;
        private System.Windows.Forms.Splitter splitter2;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbErrorMessage;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripTextBox tstxtbFilter;
        private System.Windows.Forms.ToolStripButton tsbtnApplyFilter;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel tsslblCount;
    }
}