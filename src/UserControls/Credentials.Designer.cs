namespace Utilities.UserControls
{
    partial class Credentials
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
            this.uicPassword = new Utilities.UserControls.UserInputControl();
            this.uicName = new Utilities.UserControls.UserInputControl();
            this.SuspendLayout();
            // 
            // uicPassword
            // 
            this.uicPassword.ButtonText = "...";
            this.uicPassword.CaptionText = "Password";
            this.uicPassword.DisplayMember = null;
            this.uicPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicPassword.Format = "{0}";
            this.uicPassword.HasButton = false;
            this.uicPassword.InputType = Utilities.UserControls.InputType.String;
            this.uicPassword.Items = null;
            this.uicPassword.Location = new System.Drawing.Point(0, 40);
            this.uicPassword.MultiLine = false;
            this.uicPassword.Name = "uicPassword";
            this.uicPassword.PasswordChar = '*';
            this.uicPassword.SelectValue = false;
            this.uicPassword.Size = new System.Drawing.Size(409, 40);
            this.uicPassword.TabIndex = 1;
            this.uicPassword.Value = null;
            this.uicPassword.ValueChanged += new System.EventHandler(this.uicPassword_ValueChanged);
            // 
            // uicName
            // 
            this.uicName.ButtonText = "...";
            this.uicName.CaptionText = "User Name";
            this.uicName.DisplayMember = null;
            this.uicName.Dock = System.Windows.Forms.DockStyle.Top;
            this.uicName.Format = "{0}";
            this.uicName.HasButton = false;
            this.uicName.InputType = Utilities.UserControls.InputType.String;
            this.uicName.Items = null;
            this.uicName.Location = new System.Drawing.Point(0, 0);
            this.uicName.MultiLine = false;
            this.uicName.Name = "uicName";
            this.uicName.PasswordChar = '\0';
            this.uicName.SelectValue = false;
            this.uicName.Size = new System.Drawing.Size(409, 40);
            this.uicName.TabIndex = 0;
            this.uicName.Value = null;
            this.uicName.ValueChanged += new System.EventHandler(this.uicName_ValueChanged);
            // 
            // Credentials
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.uicPassword);
            this.Controls.Add(this.uicName);
            this.Name = "Credentials";
            this.Size = new System.Drawing.Size(409, 83);
            this.ResumeLayout(false);

        }

        #endregion

        private UserInputControl uicName;
        private UserInputControl uicPassword;
    }
}
