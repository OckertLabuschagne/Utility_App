namespace Utilities.Dialogs
{
    partial class frmAccelerateCredentials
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAccelerateCredentials));
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.txtbUserAgent = new System.Windows.Forms.TextBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtbBaseURL = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtSystemUserPassword = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtbSystemUserName = new System.Windows.Forms.TextBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.txtbRedirectURL = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.groupBox12.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.txtbUserAgent);
            this.groupBox12.Location = new System.Drawing.Point(12, 147);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(341, 39);
            this.groupBox12.TabIndex = 9;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "User Agent";
            // 
            // txtbUserAgent
            // 
            this.txtbUserAgent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbUserAgent.Location = new System.Drawing.Point(3, 16);
            this.txtbUserAgent.Name = "txtbUserAgent";
            this.txtbUserAgent.Size = new System.Drawing.Size(335, 20);
            this.txtbUserAgent.TabIndex = 0;
            this.txtbUserAgent.Text = "calc-engine-api";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txtbBaseURL);
            this.groupBox7.Location = new System.Drawing.Point(12, 12);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(341, 39);
            this.groupBox7.TabIndex = 8;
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
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtSystemUserPassword);
            this.groupBox5.Location = new System.Drawing.Point(12, 102);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(341, 39);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "System User Password";
            // 
            // txtSystemUserPassword
            // 
            this.txtSystemUserPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSystemUserPassword.Location = new System.Drawing.Point(3, 16);
            this.txtSystemUserPassword.Name = "txtSystemUserPassword";
            this.txtSystemUserPassword.PasswordChar = '*';
            this.txtSystemUserPassword.Size = new System.Drawing.Size(335, 20);
            this.txtSystemUserPassword.TabIndex = 0;
            this.txtSystemUserPassword.Text = "tuqjym-tannYj-6somru";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtbSystemUserName);
            this.groupBox4.Location = new System.Drawing.Point(12, 57);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(341, 39);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "System User Name";
            // 
            // txtbSystemUserName
            // 
            this.txtbSystemUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbSystemUserName.Location = new System.Drawing.Point(3, 16);
            this.txtbSystemUserName.Name = "txtbSystemUserName";
            this.txtbSystemUserName.Size = new System.Drawing.Size(335, 20);
            this.txtbSystemUserName.TabIndex = 0;
            this.txtbSystemUserName.Text = "system-calcengine-api";
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.txtbRedirectURL);
            this.groupBox11.Location = new System.Drawing.Point(12, 192);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(341, 39);
            this.groupBox11.TabIndex = 10;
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
            this.txtbRedirectURL.Text = "https://calc-engine-api/oauth";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(282, 254);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(201, 254);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 11;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            // 
            // AccelerateCredentials
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 289);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox11);
            this.Controls.Add(this.groupBox12);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AccelerateCredentials";
            this.Text = "Accelerate Credentials";
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.TextBox txtbUserAgent;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txtbBaseURL;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtSystemUserPassword;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtbSystemUserName;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.TextBox txtbRedirectURL;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
    }
}