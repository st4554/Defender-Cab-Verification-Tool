using System;
using System.Windows.Forms;

namespace Defender_Cab_Verification_Tool
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnCancel;
        private Button btnOpenLogs;
        private Button btnExportCsv;
        private ProgressBar progressBar;
        private Label lblProgressPercent;
        private ListView listViewResults;
        private ColumnHeader colStatus;
        private ColumnHeader colCpuArch;
        private ColumnHeader colFile;
        private ColumnHeader colThumbprint;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem exitMenuItem;
        private ToolStripMenuItem helpMenu;
        private ToolStripMenuItem aboutMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOpenLogs = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgressPercent = new System.Windows.Forms.Label();
            this.listViewResults = new System.Windows.Forms.ListView();
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCpuArch = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFile = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colThumbprint = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.themesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.darkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.systemDefaultToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.linksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.antiVirusDefinitionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.platformUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.securityCenterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.feedbackToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.githubToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.defenderToolMDLForumsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnVerifyFile = new System.Windows.Forms.Button();
            this.btnVerify = new System.Windows.Forms.Button();
            this.statusStrip.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Location = new System.Drawing.Point(428, 30);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 34);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // btnOpenLogs
            // 
            this.btnOpenLogs.Location = new System.Drawing.Point(1082, 30);
            this.btnOpenLogs.Name = "btnOpenLogs";
            this.btnOpenLogs.Size = new System.Drawing.Size(160, 34);
            this.btnOpenLogs.TabIndex = 5;
            this.btnOpenLogs.Text = "Open Logs Folder";
            this.btnOpenLogs.Click += new System.EventHandler(this.BtnOpenLogs_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(1248, 30);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(154, 34);
            this.btnExportCsv.TabIndex = 6;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.Click += new System.EventHandler(this.BtnExportCsv_Click);
            // 
            // progressBar
            // 
            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(8, 72);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(1336, 20);
            this.progressBar.TabIndex = 1;
            // 
            // lblProgressPercent
            // 
            this.lblProgressPercent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProgressPercent.Location = new System.Drawing.Point(1363, 72);
            this.lblProgressPercent.Name = "lblProgressPercent";
            this.lblProgressPercent.Size = new System.Drawing.Size(67, 23);
            this.lblProgressPercent.TabIndex = 2;
            this.lblProgressPercent.Text = "0%";
            // 
            // listViewResults
            // 
            this.listViewResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colStatus,
            this.colCpuArch,
            this.colFile,
            this.colThumbprint});
            this.listViewResults.FullRowSelect = true;
            this.listViewResults.GridLines = true;
            this.listViewResults.HideSelection = false;
            this.listViewResults.Location = new System.Drawing.Point(8, 100);
            this.listViewResults.Name = "listViewResults";
            this.listViewResults.Size = new System.Drawing.Size(1422, 496);
            this.listViewResults.TabIndex = 0;
            this.listViewResults.UseCompatibleStateImageBehavior = false;
            this.listViewResults.View = System.Windows.Forms.View.Details;
            // 
            // colStatus
            // 
            this.colStatus.Text = "Status";
            this.colStatus.Width = 71;
            // 
            // colCpuArch
            // 
            this.colCpuArch.Text = "CPU Arch";
            this.colCpuArch.Width = 84;
            // 
            // colFile
            // 
            this.colFile.Text = "File";
            this.colFile.Width = 865;
            // 
            // colThumbprint
            // 
            this.colThumbprint.Text = "File Hash (SHA-1)";
            this.colThumbprint.Width = 496;
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 599);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1442, 26);
            this.statusStrip.TabIndex = 8;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(50, 20);
            this.statusLabel.Text = "Ready";
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu,
            this.themesToolStripMenuItem,
            this.linksToolStripMenuItem,
            this.feedbackToolStripMenuItem,
            this.helpMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1442, 28);
            this.menuStrip.TabIndex = 7;
            // 
            // fileMenu
            // 
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitMenuItem});
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Size = new System.Drawing.Size(46, 24);
            this.fileMenu.Text = "File";
            // 
            // exitMenuItem
            // 
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Size = new System.Drawing.Size(116, 26);
            this.exitMenuItem.Text = "Exit";
            this.exitMenuItem.Click += new System.EventHandler(this.ExitMenuItem_Click);
            // 
            // themesToolStripMenuItem
            // 
            this.themesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lightToolStripMenuItem,
            this.darkToolStripMenuItem,
            this.systemDefaultToolStripMenuItem});
            this.themesToolStripMenuItem.Name = "themesToolStripMenuItem";
            this.themesToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.themesToolStripMenuItem.Text = "Themes";
            // 
            // lightToolStripMenuItem
            // 
            this.lightToolStripMenuItem.Name = "lightToolStripMenuItem";
            this.lightToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.lightToolStripMenuItem.Text = "Light";
            this.lightToolStripMenuItem.Click += new System.EventHandler(this.lightToolStripMenuItem_Click);
            // 
            // darkToolStripMenuItem
            // 
            this.darkToolStripMenuItem.Name = "darkToolStripMenuItem";
            this.darkToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.darkToolStripMenuItem.Text = "Dark";
            this.darkToolStripMenuItem.Click += new System.EventHandler(this.darkToolStripMenuItem_Click);
            // 
            // systemDefaultToolStripMenuItem
            // 
            this.systemDefaultToolStripMenuItem.Name = "systemDefaultToolStripMenuItem";
            this.systemDefaultToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.systemDefaultToolStripMenuItem.Text = "System Default";
            this.systemDefaultToolStripMenuItem.Click += new System.EventHandler(this.systemDefaultToolStripMenuItem_Click);
            // 
            // linksToolStripMenuItem
            // 
            this.linksToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.antiVirusDefinitionsToolStripMenuItem,
            this.platformUpdatesToolStripMenuItem,
            this.securityCenterToolStripMenuItem});
            this.linksToolStripMenuItem.Name = "linksToolStripMenuItem";
            this.linksToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            this.linksToolStripMenuItem.Text = "Links";
            // 
            // antiVirusDefinitionsToolStripMenuItem
            // 
            this.antiVirusDefinitionsToolStripMenuItem.Name = "antiVirusDefinitionsToolStripMenuItem";
            this.antiVirusDefinitionsToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.antiVirusDefinitionsToolStripMenuItem.Text = "Anti-Virus definitions";
            this.antiVirusDefinitionsToolStripMenuItem.Click += new System.EventHandler(this.antiVirusDefinitionsToolStripMenuItem_Click);
            // 
            // platformUpdatesToolStripMenuItem
            // 
            this.platformUpdatesToolStripMenuItem.Name = "platformUpdatesToolStripMenuItem";
            this.platformUpdatesToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.platformUpdatesToolStripMenuItem.Text = "Platform Updates";
            this.platformUpdatesToolStripMenuItem.Click += new System.EventHandler(this.platformUpdatesToolStripMenuItem_Click);
            // 
            // securityCenterToolStripMenuItem
            // 
            this.securityCenterToolStripMenuItem.Name = "securityCenterToolStripMenuItem";
            this.securityCenterToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.securityCenterToolStripMenuItem.Text = "Security Center";
            this.securityCenterToolStripMenuItem.Click += new System.EventHandler(this.securityCenterToolStripMenuItem_Click_1);
            // 
            // feedbackToolStripMenuItem
            // 
            this.feedbackToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.githubToolStripMenuItem,
            this.defenderToolMDLForumsToolStripMenuItem});
            this.feedbackToolStripMenuItem.Name = "feedbackToolStripMenuItem";
            this.feedbackToolStripMenuItem.Size = new System.Drawing.Size(86, 24);
            this.feedbackToolStripMenuItem.Text = "Feedback";
            // 
            // githubToolStripMenuItem
            // 
            this.githubToolStripMenuItem.Name = "githubToolStripMenuItem";
            this.githubToolStripMenuItem.Size = new System.Drawing.Size(284, 26);
            this.githubToolStripMenuItem.Text = "Github";
            this.githubToolStripMenuItem.Click += new System.EventHandler(this.githubToolStripMenuItem_Click);
            // 
            // defenderToolMDLForumsToolStripMenuItem
            // 
            this.defenderToolMDLForumsToolStripMenuItem.Name = "defenderToolMDLForumsToolStripMenuItem";
            this.defenderToolMDLForumsToolStripMenuItem.Size = new System.Drawing.Size(284, 26);
            this.defenderToolMDLForumsToolStripMenuItem.Text = "Defender Tool (MDL Forums)";
            this.defenderToolMDLForumsToolStripMenuItem.Click += new System.EventHandler(this.defenderToolMDLForumsToolStripMenuItem_Click);
            // 
            // helpMenu
            // 
            this.helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutMenuItem});
            this.helpMenu.Name = "helpMenu";
            this.helpMenu.Size = new System.Drawing.Size(55, 24);
            this.helpMenu.Text = "Help";
            // 
            // aboutMenuItem
            // 
            this.aboutMenuItem.Name = "aboutMenuItem";
            this.aboutMenuItem.Size = new System.Drawing.Size(133, 26);
            this.aboutMenuItem.Text = "About";
            this.aboutMenuItem.Click += new System.EventHandler(this.AboutMenuItem_Click_1);
            // 
            // btnVerifyFile
            // 
            this.btnVerifyFile.Location = new System.Drawing.Point(12, 30);
            this.btnVerifyFile.Name = "btnVerifyFile";
            this.btnVerifyFile.Size = new System.Drawing.Size(192, 34);
            this.btnVerifyFile.TabIndex = 9;
            this.btnVerifyFile.Text = "Verify One Defender CAB";
            this.btnVerifyFile.Click += new System.EventHandler(this.btnVerifyFile_Click);
            // 
            // btnVerify
            // 
            this.btnVerify.Location = new System.Drawing.Point(210, 30);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(212, 34);
            this.btnVerify.TabIndex = 3;
            this.btnVerify.Text = "Verify Multiple Defender CAB";
            this.btnVerify.Click += new System.EventHandler(this.BtnVerify_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1442, 625);
            this.Controls.Add(this.btnVerifyFile);
            this.Controls.Add(this.listViewResults);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblProgressPercent);
            this.Controls.Add(this.btnVerify);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOpenLogs);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Defender CAB Verification Tool v4.0.29725.0 x64";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Button btnVerifyFile;
        private ToolStripMenuItem linksToolStripMenuItem;
        private ToolStripMenuItem antiVirusDefinitionsToolStripMenuItem;
        private ToolStripMenuItem platformUpdatesToolStripMenuItem;
        private EventHandler linksToolStripMenuItem_Click;
        private ToolStripMenuItem securityCenterToolStripMenuItem;
        private EventHandler securityCenterToolStripMenuItem_Click;
        private Button btnVerify;
        private ToolStripMenuItem feedbackToolStripMenuItem;
        private ToolStripMenuItem githubToolStripMenuItem;
        private ToolStripMenuItem defenderToolMDLForumsToolStripMenuItem;
        private ToolStripMenuItem themesToolStripMenuItem;
        private ToolStripMenuItem lightToolStripMenuItem;
        private ToolStripMenuItem darkToolStripMenuItem;
        private ToolStripMenuItem systemDefaultToolStripMenuItem;
    }
}

