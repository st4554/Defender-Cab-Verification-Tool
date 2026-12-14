using System;
using System.Windows.Forms;
using AutoUpdaterDotNET;

namespace Defender_Cab_Verification_Tool
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Configure AutoUpdater
            AutoUpdater.CheckForUpdateEvent += AutoUpdater_CheckForUpdateEvent;
            AutoUpdater.Start("https://raw.githubusercontent.com/st4554/Defender-Cab-Verification-Tool/refs/heads/master/x64-update.xml");

            Application.Run(new MainForm());
        }

        private static void AutoUpdater_CheckForUpdateEvent(UpdateInfoEventArgs args)
        {
            if (args == null) return;

            if (args.IsUpdateAvailable)
            {
                string message = $"An update is available.\n\n" +
                                 $"Current Version: {args.CurrentVersion}\n" +
                                 $"New Version: {args.InstalledVersion}\n\n" +
                                 $"Would you like to view the changelog and update?";

                DialogResult dialogResult = MessageBox.Show(
                    message,
                    "Update Available",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    // Open changelog in default browser if available
                    if (!string.IsNullOrEmpty(args.ChangelogURL))
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(args.ChangelogURL);
                        }
                        catch { /* Ignore if browser cannot be opened */ }
                    }

                    // Download and install the update
                    AutoUpdater.DownloadUpdate(args);
                }
            }
        }
    }
}
