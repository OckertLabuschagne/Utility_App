namespace Utilities.Dialogs
{
    partial class TextUtilities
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnToUpper = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnToLower = new System.Windows.Forms.Button();
            this.txtbLower = new System.Windows.Forms.TextBox();
            this.txtbUpper = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(965, 103);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Change case";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtbLower);
            this.groupBox2.Controls.Add(this.btnToUpper);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(3, 16);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(959, 42);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // btnToUpper
            // 
            this.btnToUpper.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnToUpper.Location = new System.Drawing.Point(881, 16);
            this.btnToUpper.Name = "btnToUpper";
            this.btnToUpper.Size = new System.Drawing.Size(75, 23);
            this.btnToUpper.TabIndex = 0;
            this.btnToUpper.Text = "To Upper";
            this.btnToUpper.UseVisualStyleBackColor = true;
            this.btnToUpper.Click += new System.EventHandler(this.btnToUpper_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtbUpper);
            this.groupBox3.Controls.Add(this.btnToLower);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(3, 58);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(959, 42);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            // 
            // btnToLower
            // 
            this.btnToLower.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnToLower.Location = new System.Drawing.Point(881, 16);
            this.btnToLower.Name = "btnToLower";
            this.btnToLower.Size = new System.Drawing.Size(75, 23);
            this.btnToLower.TabIndex = 0;
            this.btnToLower.Text = "To Lower";
            this.btnToLower.UseVisualStyleBackColor = true;
            this.btnToLower.Click += new System.EventHandler(this.btnToLower_Click);
            // 
            // txtbLower
            // 
            this.txtbLower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbLower.Location = new System.Drawing.Point(3, 16);
            this.txtbLower.Name = "txtbLower";
            this.txtbLower.Size = new System.Drawing.Size(878, 20);
            this.txtbLower.TabIndex = 1;
            // 
            // txtbUpper
            // 
            this.txtbUpper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbUpper.Location = new System.Drawing.Point(3, 16);
            this.txtbUpper.Name = "txtbUpper";
            this.txtbUpper.Size = new System.Drawing.Size(878, 20);
            this.txtbUpper.TabIndex = 2;
            // 
            // TextUtilities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(965, 717);
            this.Controls.Add(this.groupBox1);
            this.Name = "TextUtilities";
            this.Text = "TextUtilities";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtbUpper;
        private System.Windows.Forms.Button btnToLower;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtbLower;
        private System.Windows.Forms.Button btnToUpper;
    }
}