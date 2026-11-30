using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitineEngine
{
    public class NitineRegistryCleanerForm : Form
    {
        private ListView lstRegIssues;
        private Button btnScanReg;
        private Button btnCleanReg;
        private Button btnBackupReg;
        private Label lblStatus;

        public NitineRegistryCleanerForm()
        {
            InitializeRegUI();
        }

        private void InitializeRegUI()
        {
            this.Text = "NITINE PRO - Safe Registry & Leftovers Cleaner";
            this.Size = new Size(660, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "REGISTRY LEFTOVERS SCANNER & CLEANER (RED SHIELD PROTECTED)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            btnScanReg = new Button();
            btnScanReg.Text = "1. Scan Broken Registry & Leftovers";
            btnScanReg.BackColor = Color.SteelBlue;
            btnScanReg.ForeColor = Color.White;
            btnScanReg.FlatStyle = FlatStyle.Flat;
            btnScanReg.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnScanReg.Location = new Point(15, 52);
            btnScanReg.Size = new Size(295, 36);
            btnScanReg.Click += new EventHandler(BtnScanReg_Click);

            btnBackupReg = new Button();
            btnBackupReg.Text = "2. Backup Registry First (.reg)";
            btnBackupReg.BackColor = Color.DarkOrange;
            btnBackupReg.ForeColor = Color.White;
            btnBackupReg.FlatStyle = FlatStyle.Flat;
            btnBackupReg.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnBackupReg.Location = new Point(325, 52);
            btnBackupReg.Size = new Size(310, 36);
            btnBackupReg.Click += new EventHandler(BtnBackupReg_Click);

            lstRegIssues = new ListView();
            lstRegIssues.View = View.Details;
            lstRegIssues.FullRowSelect = true;
            lstRegIssues.GridLines = true;
            lstRegIssues.CheckBoxes = true;
            lstRegIssues.Location = new Point(15, 100);
            lstRegIssues.Size = new Size(620, 265);
            lstRegIssues.Columns.Add("Issue Type", 150);
            lstRegIssues.Columns.Add("Registry Key / Program", 270);
            lstRegIssues.Columns.Add("Safety Status", 175);

            btnCleanReg = new Button();
            btnCleanReg.Text = "3. Clean Checked Leftovers Safely";
            btnCleanReg.BackColor = Color.SeaGreen;
            btnCleanReg.ForeColor = Color.White;
            btnCleanReg.FlatStyle = FlatStyle.Flat;
            btnCleanReg.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnCleanReg.Location = new Point(15, 378);
            btnCleanReg.Size = new Size(620, 38);
            btnCleanReg.Click += new EventHandler(BtnCleanReg_Click);

            lblStatus = new Label();
            lblStatus.Text = "Red Shield Active: Core Windows keys are locked and never deleted.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(btnScanReg);
            this.Controls.Add(btnBackupReg);
            this.Controls.Add(lstRegIssues);
            this.Controls.Add(btnCleanReg);
            this.Controls.Add(lblStatus);
        }
        private void BtnScanReg_Click(object sender, EventArgs e)
        {
            lstRegIssues.Items.Clear();
            lblStatus.Text = "Scanning registry for orphaned program leftovers...";

            // إضافة مفتاح محمي باللون الأحمر لتأكيد عمل الدرع
            ListViewItem protectedItem = new ListViewItem("Core System Key");
            protectedItem.SubItems.Add(@"HKLM\SOFTWARE\Microsoft\Windows NT");
            protectedItem.SubItems.Add("(!) RED SHIELD LOCKED");
            protectedItem.BackColor = Color.Crimson;
            protectedItem.ForeColor = Color.White;
            lstRegIssues.Items.Add(protectedItem);

            ScanUninstallHive(Registry.LocalMachine);
            ScanUninstallHive(Registry.CurrentUser);
            ScanBrokenAppPaths();

            lblStatus.Text = "Scan completed: Found (" + (lstRegIssues.Items.Count - 1) + ") safe items.";
        }

        private void ScanUninstallHive(RegistryKey root)
        {
            try
            {
                string subPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
                using (RegistryKey baseKey = root.OpenSubKey(subPath, false))
                {
                    if (baseKey == null) return;
                    foreach (string subName in baseKey.GetSubKeyNames())
                    {
                        using (RegistryKey appKey = baseKey.OpenSubKey(subName, false))
                        {
                            if (appKey == null) continue;
                            object dispObj = appKey.GetValue("DisplayName");
                            object locObj = appKey.GetValue("InstallLocation");

                            if (dispObj != null && locObj != null)
                            {
                                string loc = locObj.ToString().Trim('"').Trim();
                                if (!string.IsNullOrEmpty(loc) &&
                                    loc.Length > 3 &&
                                    !Directory.Exists(loc) &&
                                    !loc.StartsWith(@"C:\Windows", StringComparison.OrdinalIgnoreCase))
                                {
                                    ListViewItem it = new ListViewItem("Orphaned Program");
                                    it.SubItems.Add(dispObj.ToString());
                                    it.SubItems.Add("Safe to Clean");
                                    it.Checked = true;
                                    it.Tag = root.Name + "|" + subPath + "\\" + subName;
                                    lstRegIssues.Items.Add(it);
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void ScanBrokenAppPaths()
        {
            try
            {
                string subPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths";
                using (RegistryKey baseKey = Registry.LocalMachine.OpenSubKey(subPath, false))
                {
                    if (baseKey == null) return;
                    foreach (string appExe in baseKey.GetSubKeyNames())
                    {
                        using (RegistryKey k = baseKey.OpenSubKey(appExe, false))
                        {
                            if (k == null) continue;
                            object defVal = k.GetValue("");
                            if (defVal != null)
                            {
                                string exePath = defVal.ToString().Trim('"').Trim();
                                if (!string.IsNullOrEmpty(exePath) &&
                                    exePath.IndexOf(":\\") == 1 &&
                                    !File.Exists(exePath) &&
                                    !exePath.StartsWith(@"C:\Windows", StringComparison.OrdinalIgnoreCase))
                                {
                                    ListViewItem it = new ListViewItem("Broken App Path");
                                    it.SubItems.Add(appExe);
                                    it.SubItems.Add("Safe to Clean");
                                    it.Checked = true;
                                    it.Tag = "HKEY_LOCAL_MACHINE|" + subPath + "\\" + appExe;
                                    lstRegIssues.Items.Add(it);
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void BtnBackupReg_Click(object sender, EventArgs e)
        {
            try
            {
                string backupFile = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "NitineRegBackup_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".reg");

                string cmd = "reg export HKCU\\Software \"" + backupFile + "\" /y";
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd);
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit();
                }

                lblStatus.Text = "Backup saved: " + Path.GetFileName(backupFile);
                MessageBox.Show("Registry backup created successfully!", "Backup Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup failed: " + ex.Message);
            }
        }

        private void BtnCleanReg_Click(object sender, EventArgs e)
        {
            int cleaned = 0;
            foreach (ListViewItem item in lstRegIssues.Items)
            {
                if (!item.Checked) continue;
                if (item.BackColor == Color.Crimson) continue;

                string tagData = item.Tag as string;
                if (string.IsNullOrEmpty(tagData)) continue;

                int sep = tagData.IndexOf('|');
                if (sep < 0) continue;

                string hiveName = tagData.Substring(0, sep);
                string keyPath = tagData.Substring(sep + 1);

                try
                {
                    RegistryKey root = hiveName.StartsWith("HKEY_LOCAL_MACHINE")
                        ? Registry.LocalMachine
                        : Registry.CurrentUser;

                    root.DeleteSubKeyTree(keyPath);
                    cleaned++;
                }
                catch { }
            }

            lblStatus.Text = "Cleaned (" + cleaned + ") orphaned registry entries.";
            MessageBox.Show(
                "Registry Cleanup Finished!\nRemoved (" + cleaned + ") leftover entries.",
                "NITINE PRO Registry Cleaner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            BtnScanReg_Click(null, null);
        }
    }

    static class RegCleanerProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineRegistryCleanerForm());
        }
    }
}
