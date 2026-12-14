using System;
using System.Reflection;
using System.Windows.Forms;
using AutoUpdaterDotNET;

namespace Defender_Cab_Verification_Tool
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            PopulateVersion();
        }

        private void PopulateVersion()
        {
            try
            {
                var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
                var fileVersionAttr = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>();
                var productVersion = fileVersionAttr?.Version ?? assembly.GetName().Version?.ToString() ?? Application.ProductVersion;
                lblVersion.Text = "Version: " + productVersion;
            }
            catch
            {
                lblVersion.Text = "Version: unknown";
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnCheckUpdates_Click(object sender, EventArgs e)
        {
            AutoUpdater.CheckForUpdateEvent += AutoUpdater_CheckForUpdateEvent;
            AutoUpdater.Start("https://raw.githubusercontent.com/st4554/Defender-Cab-Verification-Tool/refs/heads/master/x64-update.xml");
        }

        private void AutoUpdater_CheckForUpdateEvent(UpdateInfoEventArgs args)
        {
            if (args == null)
            {
                MessageBox.Show(this, "Unable to check for updates. Please try again later.", "Update Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (args.IsUpdateAvailable)
            {
                DialogResult dialogResult = MessageBox.Show(this,
                    $"A new version {args.CurrentVersion} is available.\n\nWould you like to update now?",
                    "Update Available",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    if (AutoUpdater.DownloadUpdate(args))
                    {
                        Application.Exit();
                    }
                }
            }
            else
            {
                MessageBox.Show(this, "You are already running the latest version.", "No Update Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}