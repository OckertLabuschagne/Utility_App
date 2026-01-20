namespace Utilities.Dialogs
{
    partial class GetTokenDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GetTokenDialog));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnGetToken = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnCopyJWT = new System.Windows.Forms.ToolStripButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.txtbUserAgent = new System.Windows.Forms.TextBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.txtbRedirectURL = new System.Windows.Forms.TextBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtbBaseURL = new System.Windows.Forms.TextBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.txtbClientSecret = new System.Windows.Forms.TextBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.txtbClientId = new System.Windows.Forms.TextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtSystemUserPassword = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtbSystemUserName = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtbDomain = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblToken = new System.Windows.Forms.Label();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslblUserName = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslblExpirationDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox12.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnGetToken,
            this.toolStripSeparator1,
            this.tsbtnCopyJWT});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(968, 39);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnGetToken
            // 
            this.tsbtnGetToken.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnGetToken.Image = global::Utilities.Properties.Resources.Play_32;
            this.tsbtnGetToken.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnGetToken.Name = "tsbtnGetToken";
            this.tsbtnGetToken.Size = new System.Drawing.Size(36, 36);
            this.tsbtnGetToken.Text = "Get User Token";
            this.tsbtnGetToken.Click += new System.EventHandler(this.tsbtnGetToken_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // tsbtnCopyJWT
            // 
            this.tsbtnCopyJWT.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCopyJWT.Image = global::Utilities.Properties.Resources.Copy_32;
            this.tsbtnCopyJWT.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCopyJWT.Name = "tsbtnCopyJWT";
            this.tsbtnCopyJWT.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCopyJWT.Text = "Copy JWT";
            this.tsbtnCopyJWT.Click += new System.EventHandler(this.tsbtnCopyJWT_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox12);
            this.groupBox1.Controls.Add(this.groupBox11);
            this.groupBox1.Controls.Add(this.groupBox7);
            this.groupBox1.Controls.Add(this.groupBox8);
            this.groupBox1.Controls.Add(this.groupBox6);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(968, 183);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Parameters";
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.txtbUserAgent);
            this.groupBox12.Location = new System.Drawing.Point(273, 128);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(234, 39);
            this.groupBox12.TabIndex = 4;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "User Agent";
            // 
            // txtbUserAgent
            // 
            this.txtbUserAgent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbUserAgent.Location = new System.Drawing.Point(3, 16);
            this.txtbUserAgent.Name = "txtbUserAgent";
            this.txtbUserAgent.Size = new System.Drawing.Size(228, 20);
            this.txtbUserAgent.TabIndex = 0;
            this.txtbUserAgent.Text = "calc-engine-api";
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.txtbRedirectURL);
            this.groupBox11.Location = new System.Drawing.Point(620, 61);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(341, 39);
            this.groupBox11.TabIndex = 5;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Redirect URL";
            // 
            // txtbRedirectURL
            // 
            this.txtbRedirectURL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbRedirectURL.Location = new System.Drawing.Point(3, 16);
            this.txtbRedirectURL.Name = "txtbRedirectURL";
            this.txtbRedirectURL.Size = new System.Drawing.Size(335, 20);
            this.txtbRedirectURL.TabIndex = 0;
            this.txtbRedirectURL.Text = "https://ssoauth-api-dev1.ehs.dev/oauth";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txtbBaseURL);
            this.groupBox7.Location = new System.Drawing.Point(620, 19);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(341, 39);
            this.groupBox7.TabIndex = 3;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Base URL";
            // 
            // txtbBaseURL
            // 
            this.txtbBaseURL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbBaseURL.Location = new System.Drawing.Point(3, 16);
            this.txtbBaseURL.Name = "txtbBaseURL";
            this.txtbBaseURL.Size = new System.Drawing.Size(335, 20);
            this.txtbBaseURL.TabIndex = 0;
            this.txtbBaseURL.Text = "https://ssoauth-api-dev1.ehs.dev";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.groupBox9);
            this.groupBox8.Controls.Add(this.groupBox10);
            this.groupBox8.Location = new System.Drawing.Point(273, 19);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(341, 103);
            this.groupBox8.TabIndex = 4;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Authorize";
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.txtbClientSecret);
            this.groupBox9.Location = new System.Drawing.Point(6, 64);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(326, 39);
            this.groupBox9.TabIndex = 4;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Client Secret";
            // 
            // txtbClientSecret
            // 
            this.txtbClientSecret.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbClientSecret.Location = new System.Drawing.Point(3, 16);
            this.txtbClientSecret.Name = "txtbClientSecret";
            this.txtbClientSecret.PasswordChar = '*';
            this.txtbClientSecret.Size = new System.Drawing.Size(320, 20);
            this.txtbClientSecret.TabIndex = 0;
            this.txtbClientSecret.Text = "mhaDn4zsnVFveKgJx3oX1cMoLc2L5DMl6RpKZ9TArtsDEAm3R5WHWmxEsNXxbwFE";
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.txtbClientId);
            this.groupBox10.Location = new System.Drawing.Point(6, 19);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(329, 39);
            this.groupBox10.TabIndex = 3;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Client Id";
            // 
            // txtbClientId
            // 
            this.txtbClientId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbClientId.Location = new System.Drawing.Point(3, 16);
            this.txtbClientId.Name = "txtbClientId";
            this.txtbClientId.Size = new System.Drawing.Size(323, 20);
            this.txtbClientId.TabIndex = 0;
            this.txtbClientId.Text = "calcengine-api-dev";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.groupBox5);
            this.groupBox6.Controls.Add(this.groupBox4);
            this.groupBox6.Controls.Add(this.groupBox3);
            this.groupBox6.Location = new System.Drawing.Point(12, 19);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(255, 160);
            this.groupBox6.TabIndex = 3;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Authentication";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtSystemUserPassword);
            this.groupBox5.Location = new System.Drawing.Point(6, 109);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(243, 39);
            this.groupBox5.TabIndex = 2;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "System User Password";
            // 
            // txtSystemUserPassword
            // 
            this.txtSystemUserPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSystemUserPassword.Location = new System.Drawing.Point(3, 16);
            this.txtSystemUserPassword.Name = "txtSystemUserPassword";
            this.txtSystemUserPassword.PasswordChar = '*';
            this.txtSystemUserPassword.Size = new System.Drawing.Size(237, 20);
            this.txtSystemUserPassword.TabIndex = 0;
            this.txtSystemUserPassword.Text = "tuqjym-tannYj-6somru";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtbSystemUserName);
            this.groupBox4.Location = new System.Drawing.Point(9, 64);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(240, 39);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "System User Name";
            // 
            // txtbSystemUserName
            // 
            this.txtbSystemUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbSystemUserName.Location = new System.Drawing.Point(3, 16);
            this.txtbSystemUserName.Name = "txtbSystemUserName";
            this.txtbSystemUserName.Size = new System.Drawing.Size(234, 20);
            this.txtbSystemUserName.TabIndex = 0;
            this.txtbSystemUserName.Text = "system-calcengine-api";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtbDomain);
            this.groupBox3.Location = new System.Drawing.Point(6, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(243, 39);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Domain";
            // 
            // txtbDomain
            // 
            this.txtbDomain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbDomain.Location = new System.Drawing.Point(3, 16);
            this.txtbDomain.Name = "txtbDomain";
            this.txtbDomain.Size = new System.Drawing.Size(237, 20);
            this.txtbDomain.TabIndex = 0;
            this.txtbDomain.Text = "dev";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblToken);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 225);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(968, 526);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Token";
            // 
            // lblToken
            // 
            this.lblToken.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblToken.Location = new System.Drawing.Point(3, 16);
            this.lblToken.Name = "lblToken";
            this.lblToken.Size = new System.Drawing.Size(962, 507);
            this.lblToken.TabIndex = 0;
            // 
            // splitter1
            // 
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitter1.Location = new System.Drawing.Point(0, 222);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(968, 3);
            this.splitter1.TabIndex = 3;
            this.splitter1.TabStop = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tsslblUserName,
            this.toolStripStatusLabel3,
            this.tsslblExpirationDate});
            this.statusStrip1.Location = new System.Drawing.Point(0, 751);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(968, 22);
            this.statusStrip1.TabIndex = 4;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(30, 17);
            this.toolStripStatusLabel1.Text = "User";
            // 
            // tsslblUserName
            // 
            this.tsslblUserName.Name = "tsslblUserName";
            this.tsslblUserName.Size = new System.Drawing.Size(10, 17);
            this.tsslblUserName.Text = " ";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(87, 17);
            this.toolStripStatusLabel3.Text = "Expiration Date";
            // 
            // tsslblExpirationDate
            // 
            this.tsslblExpirationDate.Name = "tsslblExpirationDate";
            this.tsslblExpirationDate.Size = new System.Drawing.Size(10, 17);
            this.tsslblExpirationDate.Text = " ";
            // 
            // GetTokenDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(968, 773);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GetTokenDialog";
            this.Text = "Get JWT Token";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnGetToken;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txtbBaseURL;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtSystemUserPassword;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtbSystemUserName;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbDomain;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblToken;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.TextBox txtbClientSecret;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.TextBox txtbClientId;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.TextBox txtbRedirectURL;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.TextBox txtbUserAgent;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel tsslblUserName;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel tsslblExpirationDate;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtnCopyJWT;
    }
}