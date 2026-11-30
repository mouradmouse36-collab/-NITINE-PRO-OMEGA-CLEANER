using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitineEngine
{
    public class NitineStartupCleanerForm : Form
    {
        private ListView lstStartup;
        private Button btnDisableStartup;
        private Button btnRefreshStartup;
        private Button btnCleanBrowsers;
        private Label lblStatus;

        public NitineStartupCleanerForm()
        {
            InitializeEasyUI();
            LoadStartupPrograms();
        }

        private void InitializeEasyUI()
        {
            this.Text = "NITINE PRO - Easy Startup & Browser Cleaner";
            this.Size = new Size(640, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "EASY SPEEDUP: STARTUP MANAGER & ONE-CLICK BROWSER CLEANER";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblTip = new Label();
            lblTip.Text = "Select slow programs that start with Windows 7 and click 'Disable Selected':";
            lblTip.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTip.Location = new Point(15, 50);
            lblTip.Size = new Size(580, 22);

            lstStartup = new ListView();
            lstStartup.View = View.Details;
            lstStartup.FullRowSelect = true;
            lstStartup.GridLines = true;
            lstStartup.Location = new Point(15, 76);
            lstStartup.Size = new Size(595, 215);
            lstStartup.Columns.Add("Program Name", 200);
            lstStartup.Columns.Add("Command / Path", 375);

            btnDisableStartup = new Button();
            btnDisableStartup.Text = "Disable Selected Startup App";
            btnDisableStartup.BackColor = Color.Crimson;
            btnDisableStartup.ForeColor = Color.White;
            btnDisableStartup.FlatStyle = FlatStyle.Flat;
            btnDisableStartup.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnDisableStartup.Location = new Point(15, 302);
            btnDisableStartup.Size = new Size(235, 38);
            btnDisableStartup.Click += new EventHandler(BtnDisableStartup_Click);

            btnRefreshStartup = new Button();
            btnRefreshStartup.Text = "Refresh List";
            btnRefreshStartup.BackColor = Color.DimGray;
            btnRefreshStartup.ForeColor = Color.White;
            btnRefreshStartup.FlatStyle = FlatStyle.Flat;
            btnRefreshStartup.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnRefreshStartup.Location = new Point(260, 302);
            btnRefreshStartup.Size = new Size(125, 38);
            btnRefreshStartup.Click += delegate { LoadStartupPrograms(); };

            btnCleanBrowsers = new Button();
            btnCleanBrowsers.Text = "1-Click Browser Cache Clean";
            btnCleanBrowsers.BackColor = Color.SeaGreen;
            btnCleanBrowsers.ForeColor = Color.White;
            btnCleanBrowsers.FlatStyle = FlatStyle.Flat;
            btnCleanBrowsers.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnCleanBrowsers.Location = new Point(395, 302);
            btnCleanBrowsers.Size = new Size(215, 38);
            btnCleanBrowsers.Click += new EventHandler(BtnCleanBrowsers_Click);

            lblStatus = new Label();
            lblStatus.Text = "Ready: Safe mode enabled for regular users.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblTip);
            this.Controls.Add(lstStartup);
            this.Controls.Add(btnDisableStartup);
            this.Controls.Add(btnRefreshStartup);
            this.Controls.Add(btnCleanBrowsers);
            this.Controls.Add(lblStatus);
        }
        private void LoadStartupPrograms()
        {
            lstStartup.Items.Clear();
            ReadRunKey(Registry.CurrentUser);
            ReadRunKey(Registry.LocalMachine);
            lblStatus.Text = "Loaded (" + lstStartup.Items.Count + ") startup programs.";
        }

        private void ReadRunKey(RegistryKey root)
        {
            try
            {
                string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                using (RegistryKey key = root.OpenSubKey(path, false))
                {
                    if (key == null) return;
                    foreach (string name in key.GetValueNames())
                    {
                        object val = key.GetValue(name);
                        if (val != null)
                        {
                            ListViewItem item = new ListViewItem(name);
                            item.SubItems.Add(val.ToString());
                            item.Tag = root;
                            lstStartup.Items.Add(item);
                        }
                    }
                }
            }
            catch { }
        }

        private void BtnDisableStartup_Click(object sender, EventArgs e)
        {
            ListViewItem selected = null;
            foreach (ListViewItem row in lstStartup.SelectedItems)
            {
                selected = row;
                break;
            }

            if (selected == null)
            {
                MessageBox.Show("Please select a program first.", "Notice");
                return;
            }

            string appName = selected.Text;
            RegistryKey root = selected.Tag as RegistryKey;

            DialogResult ans = MessageBox.Show(
                "Disable '" + appName + "' from starting with Windows?",
                "Confirm Startup Disable",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ans != DialogResult.Yes) return;

            try
            {
                string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                using (RegistryKey key = root.OpenSubKey(path, true))
                {
                    if (key != null)
                    {
                        key.DeleteValue(appName, false);
                        LoadStartupPrograms();
                        lblStatus.Text = "Disabled startup item: " + appName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Run as Administrator to disable system-wide items.\n" + ex.Message);
            }
        }

        private void BtnCleanBrowsers_Click(object sender, EventArgs e)
        {
            string localApp = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

            string chromeCache = Path.Combine(
                localApp, @"Google\Chrome\User Data\Default\Cache");
            string edgeCache = Path.Combine(
                localApp, @"Microsoft\Edge\User Data\Default\Cache");

            int deleted = 0;
            deleted += CleanDirSafe(chromeCache);
            deleted += CleanDirSafe(edgeCache);
            deleted += CleanDirSafe(Path.GetTempPath());

            lblStatus.Text = "Browser & Temp Clean Done: (" + deleted + ") files removed.";
            MessageBox.Show(
                "Cleaning Finished!\nRemoved (" + deleted + ") cache & temporary files.",
                "Easy Browser Cleaner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private int CleanDirSafe(string dir)
        {
            int c = 0;
            if (!Directory.Exists(dir)) return 0;
            foreach (string f in Directory.GetFiles(dir))
            {
                try { File.Delete(f); c++; } catch { }
            }
            return c;
        }
    }

    static class EasyCleanerProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineStartupCleanerForm());
        }
    }
}
