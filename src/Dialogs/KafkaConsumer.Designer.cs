namespace Utilities.Dialogs
{
    partial class KafkaConsumer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KafkaConsumer));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtbPassword = new System.Windows.Forms.TextBox();
            this.btnViewText = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtbUserName = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbGroupId = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtbServer = new System.Windows.Forms.TextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnConsume = new System.Windows.Forms.ToolStripButton();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.fctxtbMessage = new FastColoredTextBoxNS.FastColoredTextBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtbTopic = new System.Windows.Forms.TextBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnViewMessage = new System.Windows.Forms.ToolStripButton();
            this.groupBox1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbMessage)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1047, 119);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuration";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtbPassword);
            this.groupBox5.Controls.Add(this.btnViewText);
            this.groupBox5.Location = new System.Drawing.Point(612, 67);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(359, 42);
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
            this.txtbPassword.Size = new System.Drawing.Size(325, 20);
            this.txtbPassword.TabIndex = 0;
            this.txtbPassword.TextChanged += new System.EventHandler(this.txtbPassword_TextChanged);
            // 
            // btnViewText
            // 
            this.btnViewText.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnViewText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewText.Image = global::Utilities.Properties.Resources.Search_16;
            this.btnViewText.Location = new System.Drawing.Point(328, 16);
            this.btnViewText.Name = "btnViewText";
            this.btnViewText.Size = new System.Drawing.Size(28, 23);
            this.btnViewText.TabIndex = 1;
            this.btnViewText.UseVisualStyleBackColor = true;
            this.btnViewText.Click += new System.EventHandler(this.btnViewText_Click);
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
            this.txtbGroupId.TextChanged += new System.EventHandler(this.txtbGroupId_TextChanged);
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
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnConsume,
            this.toolStripSeparator1,
            this.tsbtnViewMessage});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1047, 39);
            this.toolStrip1.TabIndex = 3;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnConsume
            // 
            this.tsbtnConsume.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnConsume.Image = global::Utilities.Properties.Resources.MailReceive32;
            this.tsbtnConsume.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnConsume.Name = "tsbtnConsume";
            this.tsbtnConsume.Size = new System.Drawing.Size(36, 36);
            this.tsbtnConsume.Text = "Start listening";
            this.tsbtnConsume.Click += new System.EventHandler(this.tsbtnConsume_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.fctxtbMessage);
            this.groupBox6.Controls.Add(this.groupBox7);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Location = new System.Drawing.Point(0, 158);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(1047, 478);
            this.groupBox6.TabIndex = 4;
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
            this.fctxtbMessage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbMessage.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbMessage.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbMessage.IsReplaceMode = false;
            this.fctxtbMessage.Language = FastColoredTextBoxNS.Language.JSON;
            this.fctxtbMessage.LeftBracket = '[';
            this.fctxtbMessage.LeftBracket2 = '{';
            this.fctxtbMessage.Location = new System.Drawing.Point(3, 58);
            this.fctxtbMessage.Name = "fctxtbMessage";
            this.fctxtbMessage.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbMessage.RightBracket = ']';
            this.fctxtbMessage.RightBracket2 = '}';
            this.fctxtbMessage.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbMessage.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbMessage.ServiceColors")));
            this.fctxtbMessage.Size = new System.Drawing.Size(1041, 417);
            this.fctxtbMessage.TabIndex = 2;
            this.fctxtbMessage.Zoom = 100;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txtbTopic);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox7.Location = new System.Drawing.Point(3, 16);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(1041, 42);
            this.groupBox7.TabIndex = 1;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Topic";
            // 
            // txtbTopic
            // 
            this.txtbTopic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbTopic.Location = new System.Drawing.Point(3, 16);
            this.txtbTopic.Name = "txtbTopic";
            this.txtbTopic.Size = new System.Drawing.Size(1035, 20);
            this.txtbTopic.TabIndex = 0;
            this.txtbTopic.TextChanged += new System.EventHandler(this.txtbTopic_TextChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnViewMessage
            // 
            this.tsbtnViewMessage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnViewMessage.Image = global::Utilities.Properties.Resources.Search_32;
            this.tsbtnViewMessage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnViewMessage.Name = "tsbtnViewMessage";
            this.tsbtnViewMessage.Size = new System.Drawing.Size(36, 36);
            this.tsbtnViewMessage.Text = "toolStripButton1";
            this.tsbtnViewMessage.Click += new System.EventHandler(this.tsbtnViewMessage_Click);
            // 
            // KafkaConsumer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 636);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "KafkaConsumer";
            this.Text = "Kafka Consumer";
            this.groupBox1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbMessage)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtbPassword;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtbUserName;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbGroupId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtbServer;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnConsume;
        private System.Windows.Forms.GroupBox groupBox6;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbMessage;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txtbTopic;
        private System.Windows.Forms.Button btnViewText;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnViewMessage;
    }
}