namespace Utilities.UserControls
{
    partial class XmlVisualizer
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XmlVisualizer));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.fctxtbCode = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tvNodes = new System.Windows.Forms.TreeView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbCode)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tvNodes);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(329, 662);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hierarchy";
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(329, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 662);
            this.splitter1.TabIndex = 1;
            this.splitter1.TabStop = false;
            // 
            // fctxtbCode
            // 
            this.fctxtbCode.AutoCompleteBracketsList = new char[] {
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
            this.fctxtbCode.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*" +
    "(?<range>:)\\s*(?<range>[^;]+);";
            this.fctxtbCode.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.fctxtbCode.BackBrush = null;
            this.fctxtbCode.CharHeight = 14;
            this.fctxtbCode.CharWidth = 8;
            this.fctxtbCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fctxtbCode.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.fctxtbCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fctxtbCode.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.fctxtbCode.IsReplaceMode = false;
            this.fctxtbCode.Language = FastColoredTextBoxNS.Language.XML;
            this.fctxtbCode.Location = new System.Drawing.Point(332, 0);
            this.fctxtbCode.Name = "fctxtbCode";
            this.fctxtbCode.Paddings = new System.Windows.Forms.Padding(0);
            this.fctxtbCode.ReadOnly = true;
            this.fctxtbCode.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.fctxtbCode.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("fctxtbCode.ServiceColors")));
            this.fctxtbCode.Size = new System.Drawing.Size(586, 662);
            this.fctxtbCode.TabIndex = 2;
            this.fctxtbCode.Zoom = 100;
            // 
            // tvNodes
            // 
            this.tvNodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvNodes.Location = new System.Drawing.Point(3, 16);
            this.tvNodes.Name = "tvNodes";
            this.tvNodes.Size = new System.Drawing.Size(323, 643);
            this.tvNodes.TabIndex = 0;
            this.tvNodes.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvNodes_AfterSelect);
            // 
            // XmlVisualizer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.fctxtbCode);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Name = "XmlVisualizer";
            this.Size = new System.Drawing.Size(918, 662);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fctxtbCode)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Splitter splitter1;
        private FastColoredTextBoxNS.FastColoredTextBox fctxtbCode;
        private System.Windows.Forms.TreeView tvNodes;
    }
}
