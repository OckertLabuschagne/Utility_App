namespace Utilities.Dialogs
{
    partial class ContainerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContainerForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.formsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.applicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.queryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeCaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wIndowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maximizedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minimizedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.normalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnAddQuery = new System.Windows.Forms.ToolStripButton();
            this.tcbtnAddGraphQl = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.tsbtnLogFileViewer = new System.Windows.Forms.ToolStripButton();
            this.tsbtnTextUtilities = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenFileEditor = new System.Windows.Forms.ToolStripButton();
            this.tsbtnCodeCoverage = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenLogFileViewer = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenBrowser = new System.Windows.Forms.ToolStripButton();
            this.tsbtnGetToken = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenEFSeedData = new System.Windows.Forms.ToolStripButton();
            this.tsbtnMergeDatasets = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSendMessages = new System.Windows.Forms.ToolStripButton();
            this.tsbtnListener = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenPermissions = new System.Windows.Forms.ToolStripButton();
            this.tsbtnEditSharedVariables = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenDocRepo = new System.Windows.Forms.ToolStripButton();
            this.tsbtnOpenConfiguration = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.MdiWindowListItem = this.formsToolStripMenuItem;
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(962, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // formsToolStripMenuItem
            // 
            this.formsToolStripMenuItem.Name = "formsToolStripMenuItem";
            this.formsToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.formsToolStripMenuItem.Text = "&Open Forms";
            this.formsToolStripMenuItem.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.formsToolStripMenuItem_DropDownItemClicked);
            // 
            // applicationToolStripMenuItem
            // 
            this.applicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.queryToolStripMenuItem,
            this.changeCaseToolStripMenuItem});
            this.applicationToolStripMenuItem.Name = "applicationToolStripMenuItem";
            this.applicationToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.applicationToolStripMenuItem.Text = "&Application";
            // 
            // queryToolStripMenuItem
            // 
            this.queryToolStripMenuItem.Name = "queryToolStripMenuItem";
            this.queryToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
            this.queryToolStripMenuItem.Text = "&Query";
            // 
            // changeCaseToolStripMenuItem
            // 
            this.changeCaseToolStripMenuItem.Name = "changeCaseToolStripMenuItem";
            this.changeCaseToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
            this.changeCaseToolStripMenuItem.Text = "&Change Case";
            // 
            // wIndowsToolStripMenuItem
            // 
            this.wIndowsToolStripMenuItem.Name = "wIndowsToolStripMenuItem";
            this.wIndowsToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.wIndowsToolStripMenuItem.Text = "&WIndows";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maximizedToolStripMenuItem,
            this.minimizedToolStripMenuItem,
            this.normalToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // maximizedToolStripMenuItem
            // 
            this.maximizedToolStripMenuItem.Name = "maximizedToolStripMenuItem";
            this.maximizedToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.maximizedToolStripMenuItem.Text = "M&aximized all";
            // 
            // minimizedToolStripMenuItem
            // 
            this.minimizedToolStripMenuItem.Name = "minimizedToolStripMenuItem";
            this.minimizedToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.minimizedToolStripMenuItem.Text = "M&inimized all";
            // 
            // normalToolStripMenuItem
            // 
            this.normalToolStripMenuItem.Name = "normalToolStripMenuItem";
            this.normalToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.normalToolStripMenuItem.Text = "Make all &normal";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(962, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAddQuery,
            this.tcbtnAddGraphQl,
            this.toolStripButton1,
            this.tsbtnLogFileViewer,
            this.tsbtnTextUtilities,
            this.tsbtnOpenFileEditor,
            this.tsbtnCodeCoverage,
            this.tsbtnOpenLogFileViewer,
            this.tsbtnOpenBrowser,
            this.tsbtnGetToken,
            this.tsbtnOpenEFSeedData,
            this.tsbtnMergeDatasets,
            this.tsbtnSendMessages,
            this.tsbtnListener,
            this.tsbtnOpenPermissions,
            this.tsbtnEditSharedVariables,
            this.tsbtnOpenDocRepo,
            this.tsbtnOpenConfiguration,
            this.toolStripButton2});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(962, 39);
            this.toolStrip1.TabIndex = 3;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnAddQuery
            // 
            this.tsbtnAddQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAddQuery.Image = global::Utilities.Properties.Resources.Sql_32;
            this.tsbtnAddQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAddQuery.Name = "tsbtnAddQuery";
            this.tsbtnAddQuery.Size = new System.Drawing.Size(36, 36);
            this.tsbtnAddQuery.Text = "Add and open a query form";
            this.tsbtnAddQuery.Click += new System.EventHandler(this.tsbtnAddQuery_Click);
            // 
            // tcbtnAddGraphQl
            // 
            this.tcbtnAddGraphQl.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tcbtnAddGraphQl.Image = global::Utilities.Properties.Resources.GraphQl_32;
            this.tcbtnAddGraphQl.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tcbtnAddGraphQl.Name = "tcbtnAddGraphQl";
            this.tcbtnAddGraphQl.Size = new System.Drawing.Size(36, 36);
            this.tcbtnAddGraphQl.Text = "Add and open a GraphQl form";
            this.tcbtnAddGraphQl.Click += new System.EventHandler(this.tcbtnAddGraphQl_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = global::Utilities.Properties.Resources.Gear_48;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(36, 36);
            this.toolStripButton1.Text = "Add and open a HTTP client";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tsbtnLogFileViewer
            // 
            this.tsbtnLogFileViewer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnLogFileViewer.Image = global::Utilities.Properties.Resources.Log_32;
            this.tsbtnLogFileViewer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnLogFileViewer.Name = "tsbtnLogFileViewer";
            this.tsbtnLogFileViewer.Size = new System.Drawing.Size(36, 36);
            this.tsbtnLogFileViewer.Text = "Add log file viewer";
            this.tsbtnLogFileViewer.Click += new System.EventHandler(this.tsbtnLogFileViewer_Click);
            // 
            // tsbtnTextUtilities
            // 
            this.tsbtnTextUtilities.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnTextUtilities.Image = global::Utilities.Properties.Resources.Text_32;
            this.tsbtnTextUtilities.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnTextUtilities.Name = "tsbtnTextUtilities";
            this.tsbtnTextUtilities.Size = new System.Drawing.Size(36, 36);
            this.tsbtnTextUtilities.Text = "Open text utilities";
            this.tsbtnTextUtilities.Click += new System.EventHandler(this.tsbtnTextUtilities_Click);
            // 
            // tsbtnOpenFileEditor
            // 
            this.tsbtnOpenFileEditor.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenFileEditor.Image = global::Utilities.Properties.Resources.OpenFile_32;
            this.tsbtnOpenFileEditor.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenFileEditor.Name = "tsbtnOpenFileEditor";
            this.tsbtnOpenFileEditor.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenFileEditor.Text = "toolStripButton2";
            this.tsbtnOpenFileEditor.ToolTipText = "Open Text File Editor";
            this.tsbtnOpenFileEditor.Click += new System.EventHandler(this.tsbtnOpenFileEditor_Click);
            // 
            // tsbtnCodeCoverage
            // 
            this.tsbtnCodeCoverage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnCodeCoverage.Image = global::Utilities.Properties.Resources.Test_32;
            this.tsbtnCodeCoverage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnCodeCoverage.Name = "tsbtnCodeCoverage";
            this.tsbtnCodeCoverage.Size = new System.Drawing.Size(36, 36);
            this.tsbtnCodeCoverage.Text = "Open code coverage";
            this.tsbtnCodeCoverage.Click += new System.EventHandler(this.tsbtnCodeCoverage_Click);
            // 
            // tsbtnOpenLogFileViewer
            // 
            this.tsbtnOpenLogFileViewer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenLogFileViewer.Image = global::Utilities.Properties.Resources.LogFile_32;
            this.tsbtnOpenLogFileViewer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenLogFileViewer.Name = "tsbtnOpenLogFileViewer";
            this.tsbtnOpenLogFileViewer.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenLogFileViewer.Text = "Open Log File Viewer";
            this.tsbtnOpenLogFileViewer.Click += new System.EventHandler(this.tsbtnOpenLogFileViewer_Click);
            // 
            // tsbtnOpenBrowser
            // 
            this.tsbtnOpenBrowser.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenBrowser.Image = global::Utilities.Properties.Resources.Global_Network_32;
            this.tsbtnOpenBrowser.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenBrowser.Name = "tsbtnOpenBrowser";
            this.tsbtnOpenBrowser.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenBrowser.Text = "Open Browser Window";
            this.tsbtnOpenBrowser.Click += new System.EventHandler(this.tsbtnOpenBrowser_Click);
            // 
            // tsbtnGetToken
            // 
            this.tsbtnGetToken.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnGetToken.Image = global::Utilities.Properties.Resources.secrecy_32;
            this.tsbtnGetToken.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnGetToken.Name = "tsbtnGetToken";
            this.tsbtnGetToken.Size = new System.Drawing.Size(36, 36);
            this.tsbtnGetToken.Text = "Add and open get token form";
            this.tsbtnGetToken.Click += new System.EventHandler(this.tsbtnGetToken_Click);
            // 
            // tsbtnOpenEFSeedData
            // 
            this.tsbtnOpenEFSeedData.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenEFSeedData.Image = global::Utilities.Properties.Resources.SeedDatabase_32;
            this.tsbtnOpenEFSeedData.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenEFSeedData.Name = "tsbtnOpenEFSeedData";
            this.tsbtnOpenEFSeedData.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenEFSeedData.Text = "Open EF seed data generator";
            this.tsbtnOpenEFSeedData.Click += new System.EventHandler(this.tsbtnOpenEFSeedData_Click);
            // 
            // tsbtnMergeDatasets
            // 
            this.tsbtnMergeDatasets.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnMergeDatasets.Image = global::Utilities.Properties.Resources.ArrowJoinLeft_32;
            this.tsbtnMergeDatasets.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnMergeDatasets.Name = "tsbtnMergeDatasets";
            this.tsbtnMergeDatasets.Size = new System.Drawing.Size(36, 36);
            this.tsbtnMergeDatasets.Text = "Open merge datasets dialog";
            this.tsbtnMergeDatasets.Click += new System.EventHandler(this.tsbtnMergeDatasets_Click);
            // 
            // tsbtnSendMessages
            // 
            this.tsbtnSendMessages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSendMessages.Image = global::Utilities.Properties.Resources.EmailSend_32;
            this.tsbtnSendMessages.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSendMessages.Name = "tsbtnSendMessages";
            this.tsbtnSendMessages.Size = new System.Drawing.Size(36, 36);
            this.tsbtnSendMessages.Text = "Open message producer";
            this.tsbtnSendMessages.Click += new System.EventHandler(this.tsbtnSendMessages_Click);
            // 
            // tsbtnListener
            // 
            this.tsbtnListener.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnListener.Image = global::Utilities.Properties.Resources.MailReceive32;
            this.tsbtnListener.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnListener.Name = "tsbtnListener";
            this.tsbtnListener.Size = new System.Drawing.Size(36, 36);
            this.tsbtnListener.Text = "Open message listener";
            this.tsbtnListener.Click += new System.EventHandler(this.tsbtnListener_Click);
            // 
            // tsbtnOpenPermissions
            // 
            this.tsbtnOpenPermissions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenPermissions.Image = global::Utilities.Properties.Resources.Keys_48;
            this.tsbtnOpenPermissions.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenPermissions.Name = "tsbtnOpenPermissions";
            this.tsbtnOpenPermissions.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenPermissions.Text = "Open permissions script form";
            this.tsbtnOpenPermissions.Click += new System.EventHandler(this.tsbtnOpenPermissions_Click);
            // 
            // tsbtnEditSharedVariables
            // 
            this.tsbtnEditSharedVariables.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbtnEditSharedVariables.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnEditSharedVariables.Image = global::Utilities.Properties.Resources.EditDocument_32;
            this.tsbtnEditSharedVariables.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnEditSharedVariables.Name = "tsbtnEditSharedVariables";
            this.tsbtnEditSharedVariables.Size = new System.Drawing.Size(36, 36);
            this.tsbtnEditSharedVariables.Text = "EditShared Variables";
            this.tsbtnEditSharedVariables.Click += new System.EventHandler(this.tsbtnEditSharedVariables_Click);
            // 
            // tsbtnOpenDocRepo
            // 
            this.tsbtnOpenDocRepo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenDocRepo.Image = global::Utilities.Properties.Resources.Zerode_Plump_Folder_My_documents_48;
            this.tsbtnOpenDocRepo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenDocRepo.Name = "tsbtnOpenDocRepo";
            this.tsbtnOpenDocRepo.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenDocRepo.Text = "Open Document Repository Utilities";
            this.tsbtnOpenDocRepo.Click += new System.EventHandler(this.tsbtnOpenDocRepo_Click);
            // 
            // tsbtnOpenConfiguration
            // 
            this.tsbtnOpenConfiguration.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnOpenConfiguration.Image = global::Utilities.Properties.Resources.Settings_32;
            this.tsbtnOpenConfiguration.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnOpenConfiguration.Name = "tsbtnOpenConfiguration";
            this.tsbtnOpenConfiguration.Size = new System.Drawing.Size(36, 36);
            this.tsbtnOpenConfiguration.Text = "Open configuration editor";
            this.tsbtnOpenConfiguration.Click += new System.EventHandler(this.tsbtnOpenConfiguration_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(36, 36);
            this.toolStripButton2.Text = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.tsbtnConfigUtilities_Click);
            // 
            // ContainerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ContainerForm";
            this.Text = "Utilities";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem applicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem queryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeCaseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wIndowsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem maximizedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem minimizedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem normalToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnAddQuery;
        private System.Windows.Forms.ToolStripButton tcbtnAddGraphQl;
        private System.Windows.Forms.ToolStripButton tsbtnLogFileViewer;
        private System.Windows.Forms.ToolStripButton tsbtnTextUtilities;
        private System.Windows.Forms.ToolStripButton tsbtnCodeCoverage;
        private System.Windows.Forms.ToolStripButton tsbtnOpenLogFileViewer;
        private System.Windows.Forms.ToolStripButton tsbtnOpenBrowser;
        private System.Windows.Forms.ToolStripMenuItem formsToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbtnOpenEFSeedData;
        private System.Windows.Forms.ToolStripButton tsbtnMergeDatasets;
        private System.Windows.Forms.ToolStripButton tsbtnSendMessages;
        private System.Windows.Forms.ToolStripButton tsbtnListener;
        private System.Windows.Forms.ToolStripButton tsbtnOpenPermissions;
        private System.Windows.Forms.ToolStripButton tsbtnEditSharedVariables;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton tsbtnGetToken;
        private System.Windows.Forms.ToolStripButton tsbtnOpenFileEditor;
        private System.Windows.Forms.ToolStripButton tsbtnOpenDocRepo;
        private System.Windows.Forms.ToolStripButton tsbtnOpenConfiguration;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
    }
}