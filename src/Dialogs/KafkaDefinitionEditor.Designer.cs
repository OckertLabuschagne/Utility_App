namespace Utilities.Dialogs
{
    partial class KafkaDefinitionEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KafkaDefinitionEditor));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOk = new System.Windows.Forms.Button();
            this.gbTopics = new System.Windows.Forms.GroupBox();
            this.lbxTopics = new System.Windows.Forms.ListBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAddTopic = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDeleteTopic = new System.Windows.Forms.ToolStripButton();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.fctxtbSchema = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.fctxtbPayload = new FastColoredTextBoxNS.FastColoredTextBox();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbxMessages = new System.Windows.Forms.ListBox();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAddMesage = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDeleteMessage = new System.Windows.Forms.ToolStripButton();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.insertGuidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDatenowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDateAndTimenowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.gbTopics.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbSchema)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbPayload)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnOk);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 466);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1092, 38);
            this.panel1.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(1005, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // gbTopics
            // 
            this.gbTopics.Controls.Add(this.lbxTopics);
            this.gbTopics.Controls.Add(this.toolStrip1);
            this.gbTopics.Dock = System.Windows.Forms.DockStyle.Left;
            this.gbTopics.Location = new System.Drawing.Point(0, 0);
            this.gbTopics.Name = "gbTopics";
            this.gbTopics.Size = new System.Drawing.Size(358, 466);
            this.gbTopics.TabIndex = 1;
            this.gbTopics.TabStop = false;
            this.gbTopics.Text = "Topics";
            // 
            // lbxTopics
            // 
            this.lbxTopics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxTopics.FormattingEnabled = true;
            this.lbxTopics.Location = new System.Drawing.Point(3, 55);
            this.lbxTopics.Name = "lbxTopics";
            this.lbxTopics.Size = new System.Drawing.Size(352, 408);
            this.lbxTopics.TabIndex = 1;
            this.lbxTopics.SelectedIndexChanged += new System.EventHandler(this.lbxTopics_SelectedIndexChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddTopic,
            this.tsbtnDeleteTopic});
            this.toolStrip1.Location = new System.Drawing.Point(3, 16);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(352, 39);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnAddTopic
            // 
            this.tsbtnAddTopic.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddTopic.Image = global::Utilities.Properties.Resources.GreenAdd_32;
            this.tsbtnAddTopic.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddTopic.Name = "tsbtnAddTopic";
            this.tsbtnAddTopic.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddTopic.Text = "Add a new topic";
            this.tsbtnAddTopic.Click += new System.EventHandler(this.tsbtnAddTopic_Click);
            // 
            // tsbtnDeleteTopic
            // 
            this.tsbtnDeleteTopic.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDeleteTopic.Enabled = false;
            this.tsbtnDeleteTopic.Image = global::Utilities.Properties.Resources.RedDelete_32;
            this.tsbtnDeleteTopic.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDeleteTopic.Name = "tsbtnDeleteTopic";
            this.tsbtnDeleteTopic.Size = new System.Drawing.Size(36, 36);
            this.tsbtnDeleteTopic.Text = "Delete a topic";
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(358, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 466);
            this.splitter1.TabIndex = 2;
            this.splitter1.TabStop = false;
            // 
            // fctxtbSchema
            // 
            this.fctxtbSchema.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbSchema.AutoIndentCharsPatterns = "\r\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\r\n";
            this.fctxtbSchema.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbSchema.BackBrush = null;
            this.fctxtbSchema.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbSchema.CharHeight = 14;
            this.fctxtbSchema.CharWidth = 8;
            this.fctxtbSchema.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbSchema.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbSchema.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbSchema.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbSchema.IsReplaceMode = false;
            this.fctxtbSchema.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbSchema.LeftBracket = '[';
            this.fctxtbSchema.LeftBracket2 = '{';
            this.fctxtbSchema.Location = new System.Drawing.Point(3, 3);
            this.fctxtbSchema.Name = "fctxtbSchema";
            this.fctxtbSchema.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbSchema.RightBracket = ']';
            this.fctxtbSchema.RightBracket2 = '}';
            this.fctxtbSchema.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbSchema.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbSchema.ServiceColors")));
            this.fctxtbSchema.Size = new System.Drawing.Size(717, 434);
            this.fctxtbSchema.TabIndex = 0;
            this.fctxtbSchema.Zoom = 100;
            this.fctxtbSchema.TextChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.fctxtbSchema_TextChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(361, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(731, 466);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fctxtbSchema);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(723, 440);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Schema";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Controls.Add(this.splitter2);
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(723, 440);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Messages";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.fctxtbPayload);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(206, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(514, 434);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Payload";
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
            this.fctxtbPayload.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbPayload.BackBrush = null;
            this.fctxtbPayload.BracketsHighlightStrategy = FastColoredTextBoxNS.BracketsHighlightStrategy.Strategy2;
            this.fctxtbPayload.CharHeight = 14;
            this.fctxtbPayload.CharWidth = 8;
            this.fctxtbPayload.ContextMenuStrip = this.contextMenuStrip1;
            this.fctxtbPayload.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbPayload.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbPayload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbPayload.IsReplaceMode = false;
            this.fctxtbPayload.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbPayload.LeftBracket = '[';
            this.fctxtbPayload.LeftBracket2 = '{';
            this.fctxtbPayload.Location = new System.Drawing.Point(3, 16);
            this.fctxtbPayload.Name = "fctxtbPayload";
            this.fctxtbPayload.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbPayload.RightBracket = ']';
            this.fctxtbPayload.RightBracket2 = '}';
            this.fctxtbPayload.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbPayload.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbPayload.ServiceColors")));
            this.fctxtbPayload.Size = new System.Drawing.Size(508, 415);
            this.fctxtbPayload.TabIndex = 0;
            this.fctxtbPayload.Zoom = 100;
            this.fctxtbPayload.TextChanged += new System.EventHandler<FastColoredTextBoxNS.TextChangedEventArgs>(this.fctxtbPayload_TextChanged);
            // 
            // splitter2
            // 
            this.splitter2.Location = new System.Drawing.Point(203, 3);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(3, 434);
            this.splitter2.TabIndex = 1;
            this.splitter2.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbxMessages);
            this.groupBox1.Controls.Add(this.toolStrip2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 434);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Message";
            // 
            // lbxMessages
            // 
            this.lbxMessages.DisplayMember = "Name";
            this.lbxMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxMessages.FormattingEnabled = true;
            this.lbxMessages.Location = new System.Drawing.Point(3, 55);
            this.lbxMessages.Name = "lbxMessages";
            this.lbxMessages.Size = new System.Drawing.Size(194, 376);
            this.lbxMessages.TabIndex = 2;
            this.lbxMessages.SelectedIndexChanged += new System.EventHandler(this.lbxMessages_SelectedIndexChanged);
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddMesage,
            this.tsbtnDeleteMessage});
            this.toolStrip2.Location = new System.Drawing.Point(3, 16);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(194, 39);
            this.toolStrip2.TabIndex = 1;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // tsbtnAddMesage
            // 
            this.tsbtnAddMesage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddMesage.Image = global::Utilities.Properties.Resources.GreenAdd_32;
            this.tsbtnAddMesage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddMesage.Name = "tsbtnAddMesage";
            this.tsbtnAddMesage.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddMesage.Text = "Add a new message";
            this.tsbtnAddMesage.Click += new System.EventHandler(this.tsbtnAddMesage_Click);
            // 
            // tsbtnDeleteMessage
            // 
            this.tsbtnDeleteMessage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDeleteMessage.Enabled = false;
            this.tsbtnDeleteMessage.Image = global::Utilities.Properties.Resources.RedDelete_32;
            this.tsbtnDeleteMessage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDeleteMessage.Name = "tsbtnDeleteMessage";
            this.tsbtnDeleteMessage.Size = new System.Drawing.Size(36, 36);
            this.tsbtnDeleteMessage.Text = "Delete a message";
            this.tsbtnDeleteMessage.Click += new System.EventHandler(this.tsbtnDeleteMessage_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem,
            this.toolStripMenuItem1,
            this.insertGuidToolStripMenuItem,
            this.insertDatenowToolStripMenuItem,
            this.insertDateAndTimenowToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 142);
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
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(213, 6);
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
            // KafkaDefinitionEditor
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 504);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.gbTopics);
            this.Controls.Add(this.panel1);
            this.Name = "KafkaDefinitionEditor";
            this.Text = "Kafka Definition Editor";
            this.panel1.ResumeLayout(false);
            this.gbTopics.ResumeLayout(false);
            this.gbTopics.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbSchema)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbPayload)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gbTopics;
        private System.Windows.Forms.ListBox lbxTopics;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnAddTopic;
        private System.Windows.Forms.ToolStripButton tsbtnDeleteTopic;
        private System.Windows.Forms.Splitter splitter1;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbSchema;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox2;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbPayload;
        private System.Windows.Forms.Splitter splitter2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton tsbtnAddMesage;
        private System.Windows.Forms.ToolStripButton tsbtnDeleteMessage;
        private System.Windows.Forms.ListBox lbxMessages;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem insertGuidToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertDatenowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem insertDateAndTimenowToolStripMenuItem;
    }
}