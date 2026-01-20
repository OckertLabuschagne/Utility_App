namespace Utilities.Dialogs
{
    partial class ConfigFileEditorConfig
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigFileEditorConfig));
            this.uicRepositoryPath = new Utilities.UserControls.UserInputControl();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.uicSVNURI = new Utilities.UserControls.UserInputControl();
            this.uicSVNComment = new Utilities.UserControls.UserInputControl();
            this.uicSVNUserName = new Utilities.UserControls.UserInputControl();
            this.uicSVNPassword = new Utilities.UserControls.UserInputControl();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOk = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uicRepositoryPath
            // 
            this.uicRepositoryPath.ButtonText = "...";
            this.uicRepositoryPath.CaptionText = "Repository Path";
            this.uicRepositoryPath.DisplayMember = null;
            this.uicRepositoryPath.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicRepositoryPath.Format = "{0}";
            this.uicRepositoryPath.HasButton = false;
            this.uicRepositoryPath.InputType = Utilities.UserControls.InputType.String;
            this.uicRepositoryPath.Items = null;
            this.uicRepositoryPath.Location = new System.Drawing.Point(0, 0);
            this.uicRepositoryPath.MultiLine = false;
            this.uicRepositoryPath.Name = "uicRepositoryPath";
            this.uicRepositoryPath.PasswordChar = '\0';
            this.uicRepositoryPath.SelectValue = false;
            this.uicRepositoryPath.Size = new System.Drawing.Size(512, 42);
            this.uicRepositoryPath.TabIndex = 0;
            this.uicRepositoryPath.Value = null;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.uicSVNPassword);
            this.groupBox1.Controls.Add(this.uicSVNUserName);
            this.groupBox1.Controls.Add(this.uicSVNComment);
            this.groupBox1.Controls.Add(this.uicSVNURI);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(512, 190);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SVN";
            // 
            // uicSVNURI
            // 
            this.uicSVNURI.ButtonText = "...";
            this.uicSVNURI.CaptionText = "Base URI";
            this.uicSVNURI.DisplayMember = null;
            this.uicSVNURI.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicSVNURI.Format = "{0}";
            this.uicSVNURI.HasButton = false;
            this.uicSVNURI.InputType = Utilities.UserControls.InputType.String;
            this.uicSVNURI.Items = null;
            this.uicSVNURI.Location = new System.Drawing.Point(3, 16);
            this.uicSVNURI.MultiLine = false;
            this.uicSVNURI.Name = "uicSVNURI";
            this.uicSVNURI.PasswordChar = '\0';
            this.uicSVNURI.SelectValue = false;
            this.uicSVNURI.Size = new System.Drawing.Size(506, 42);
            this.uicSVNURI.TabIndex = 0;
            this.uicSVNURI.Value = null;
            // 
            // uicSVNComment
            // 
            this.uicSVNComment.ButtonText = "...";
            this.uicSVNComment.CaptionText = "Commitment comment";
            this.uicSVNComment.DisplayMember = null;
            this.uicSVNComment.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicSVNComment.Format = "{0}";
            this.uicSVNComment.HasButton = false;
            this.uicSVNComment.InputType = Utilities.UserControls.InputType.String;
            this.uicSVNComment.Items = null;
            this.uicSVNComment.Location = new System.Drawing.Point(3, 58);
            this.uicSVNComment.MultiLine = false;
            this.uicSVNComment.Name = "uicSVNComment";
            this.uicSVNComment.PasswordChar = '\0';
            this.uicSVNComment.SelectValue = false;
            this.uicSVNComment.Size = new System.Drawing.Size(506, 42);
            this.uicSVNComment.TabIndex = 1;
            this.uicSVNComment.Value = null;
            // 
            // uicSVNUserName
            // 
            this.uicSVNUserName.ButtonText = "...";
            this.uicSVNUserName.CaptionText = "User Name";
            this.uicSVNUserName.DisplayMember = null;
            this.uicSVNUserName.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicSVNUserName.Format = "{0}";
            this.uicSVNUserName.HasButton = false;
            this.uicSVNUserName.InputType = Utilities.UserControls.InputType.String;
            this.uicSVNUserName.Items = null;
            this.uicSVNUserName.Location = new System.Drawing.Point(3, 100);
            this.uicSVNUserName.MultiLine = false;
            this.uicSVNUserName.Name = "uicSVNUserName";
            this.uicSVNUserName.PasswordChar = '\0';
            this.uicSVNUserName.SelectValue = false;
            this.uicSVNUserName.Size = new System.Drawing.Size(506, 42);
            this.uicSVNUserName.TabIndex = 2;
            this.uicSVNUserName.Value = null;
            // 
            // uicSVNPassword
            // 
            this.uicSVNPassword.ButtonText = "...";
            this.uicSVNPassword.CaptionText = "Password";
            this.uicSVNPassword.DisplayMember = null;
            this.uicSVNPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicSVNPassword.Format = "{0}";
            this.uicSVNPassword.HasButton = false;
            this.uicSVNPassword.InputType = Utilities.UserControls.InputType.String;
            this.uicSVNPassword.Items = null;
            this.uicSVNPassword.Location = new System.Drawing.Point(3, 142);
            this.uicSVNPassword.MultiLine = false;
            this.uicSVNPassword.Name = "uicSVNPassword";
            this.uicSVNPassword.PasswordChar = '*';
            this.uicSVNPassword.SelectValue = false;
            this.uicSVNPassword.Size = new System.Drawing.Size(506, 42);
            this.uicSVNPassword.TabIndex = 3;
            this.uicSVNPassword.Value = null;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnOk);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 232);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(512, 51);
            this.panel1.TabIndex = 2;
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(425, 16);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // ConfigFileEditorConfig
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 283);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.uicRepositoryPath);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ConfigFileEditorConfig";
            this.Text = "Config File Editor Setup";
            this.groupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.UserInputControl uicRepositoryPath;
        private System.Windows.Forms.GroupBox groupBox1;
        private UserControls.UserInputControl uicSVNPassword;
        private UserControls.UserInputControl uicSVNUserName;
        private UserControls.UserInputControl uicSVNComment;
        private UserControls.UserInputControl uicSVNURI;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOk;
    }
}