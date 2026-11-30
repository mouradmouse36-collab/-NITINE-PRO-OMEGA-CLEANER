using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitineEngine
{
    public class NitineUsbGuardForm : Form
    {
        private ComboBox cmbDrives;
        private Button btnRefreshDrives;
        private Button btnUnhideCleanUsb;
        private Button btnBlockAutorun;
        private Button btnScanCustomFolder;
        private ListBox lstReport;
        private Label lblStatus;

        public NitineUsbGuardForm()
        {
            InitializeUsbUI();
            LoadAvailableDrives();
        }

        private void InitializeUsbUI()
        {
            this.Text = "NITINE PRO - USB & Shortcut Virus Shield (Win 7)";
            this.Size = new Size(560, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "USB FLASH GUARD & SHORTCUT VIRUS CLEANER (RED SHIELD)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblSelect = new Label();
            lblSelect.Text = "Select USB Flash Drive or Partition (C:\\ is Red-Locked):";
            lblSelect.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSelect.Location = new Point(20, 52);
            lblSelect.Size = new Size(450, 22);

            cmbDrives = new ComboBox();
            cmbDrives.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDrives.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            cmbDrives.Location = new Point(20, 78);
            cmbDrives.Size = new Size(395, 26);

            btnRefreshDrives = new Button();
            btnRefreshDrives.Text = "Refresh";
            btnRefreshDrives.BackColor = Color.SteelBlue;
            btnRefreshDrives.ForeColor = Color.White;
            btnRefreshDrives.FlatStyle = FlatStyle.Flat;
            btnRefreshDrives.Location = new Point(425, 77);
            btnRefreshDrives.Size = new Size(105, 27);
            btnRefreshDrives.Click += delegate { LoadAvailableDrives(); };

            btnUnhideCleanUsb = new Button();
            btnUnhideCleanUsb.Text = "1. Clean Shortcut Virus & Unhide Folders (تنظيف الفلاشة وإظهار الملفات)";
            btnUnhideCleanUsb.BackColor = Color.SeaGreen;
            btnUnhideCleanUsb.ForeColor = Color.White;
            btnUnhideCleanUsb.FlatStyle = FlatStyle.Flat;
            btnUnhideCleanUsb.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnUnhideCleanUsb.Location = new Point(20, 118);
            btnUnhideCleanUsb.Size = new Size(510, 38);
            btnUnhideCleanUsb.Click += new EventHandler(BtnUnhideCleanUsb_Click);

            btnScanCustomFolder = new Button();
            btnScanCustomFolder.Text = "2. Scan & Clean Specific Folder (فحص مجلد محدد)";
            btnScanCustomFolder.BackColor = Color.DarkOrange;
            btnScanCustomFolder.ForeColor = Color.White;
            btnScanCustomFolder.FlatStyle = FlatStyle.Flat;
            btnScanCustomFolder.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnScanCustomFolder.Location = new Point(20, 166);
            btnScanCustomFolder.Size = new Size(250, 38);
            btnScanCustomFolder.Click += new EventHandler(BtnScanCustomFolder_Click);

            btnBlockAutorun = new Button();
            btnBlockAutorun.Text = "3. Immunize USB Autorun (تحصين النظام)";
            btnBlockAutorun.BackColor = Color.Crimson;
            btnBlockAutorun.ForeColor = Color.White;
            btnBlockAutorun.FlatStyle = FlatStyle.Flat;
            btnBlockAutorun.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnBlockAutorun.Location = new Point(280, 166);
            btnBlockAutorun.Size = new Size(250, 38);
            btnBlockAutorun.Click += new EventHandler(BtnBlockAutorun_Click);

            lstReport = new ListBox();
            lstReport.BackColor = Color.FromArgb(30, 30, 30);
            lstReport.ForeColor = Color.LightGreen;
            lstReport.Font = new Font("Consolas", 8.5F);
            lstReport.Location = new Point(20, 216);
            lstReport.Size = new Size(510, 165);

            lblStatus = new Label();
            lblStatus.Text = "Red Shield Active: System drive C:\\ is protected from accidental cleanup.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblSelect);
            this.Controls.Add(cmbDrives);
            this.Controls.Add(btnRefreshDrives);
            this.Controls.Add(btnUnhideCleanUsb);
            this.Controls.Add(btnScanCustomFolder);
            this.Controls.Add(btnBlockAutorun);
            this.Controls.Add(lstReport);
            this.Controls.Add(lblStatus);
        }
        private void LoadAvailableDrives()
        {
            cmbDrives.Items.Clear();
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                if (d.IsReady)
                {
                    string label = d.Name + " (" + d.DriveType.ToString() + ")";
                    if (d.Name.StartsWith("C:", StringComparison.OrdinalIgnoreCase))
                        label += " [RED LOCKED]";
                    cmbDrives.Items.Add(label);
                }
            }
            if (cmbDrives.Items.Count > 0)
                cmbDrives.SelectedIndex = cmbDrives.Items.Count - 1;
        }

        private void BtnUnhideCleanUsb_Click(object sender, EventArgs e)
        {
            if (cmbDrives.SelectedItem == null) return;
            string selText = cmbDrives.SelectedItem.ToString();

            if (selText.IndexOf("RED LOCKED") >= 0)
            {
                MessageBox.Show(
                    "SECURITY BLOCK: System drive C:\\ is locked by Red Shield!",
                    "Red Shield Protection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            string driveRoot = selText.Substring(0, 3);
            CleanAndUnhideTarget(driveRoot, true);
        }

        private void BtnScanCustomFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string path = fbd.SelectedPath;
                if (path.StartsWith(@"C:\Windows", StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith(@"C:\Program Files", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "SECURITY BLOCK: Protected Windows system folder!",
                        "Red Shield Protection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                CleanAndUnhideTarget(path, false);
            }
        }

        private void CleanAndUnhideTarget(string targetPath, bool isDriveRoot)
        {
            lstReport.Items.Clear();
            lstReport.Items.Add("[SCAN] Target: " + targetPath);

            int removedThreats = 0;

            try
            {
                foreach (string file in Directory.GetFiles(targetPath))
                {
                    string ext = Path.GetExtension(file).ToLower();
                    string name = Path.GetFileName(file).ToLower();

                    if (ext == ".lnk" || ext == ".vbs" || ext == ".vbe" ||
                        name == "autorun.inf")
                    {
                        try
                        {
                            File.SetAttributes(file, FileAttributes.Normal);
                            File.Delete(file);
                            lstReport.Items.Add("[DELETED THREAT] " + Path.GetFileName(file));
                            removedThreats++;
                        }
                        catch { }
                    }
                }

                if (isDriveRoot)
                {
                    ProcessStartInfo psi = new ProcessStartInfo(
                        "cmd.exe", "/c attrib -h -s -r /s /d \"" + targetPath + "*.*\"");
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                    psi.CreateNoWindow = true;
                    using (Process p = Process.Start(psi))
                    {
                        p.WaitForExit();
                    }
                    lstReport.Items.Add("[RESTORED] Hidden folders & files unhidden.");
                }

                lblStatus.Text = "Completed: Removed (" + removedThreats + ") suspicious shortcuts.";
                MessageBox.Show(
                    "Scan & Unhide Completed!\nSuspicious shortcuts removed: " + removedThreats,
                    "USB Guard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnBlockAutorun_Click(object sender, EventArgs e)
        {
            try
            {
                string keyPath = @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer";
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(keyPath))
                {
                    if (key != null)
                    {
                        key.SetValue("NoDriveTypeAutoRun", 255, RegistryValueKind.DWord);
                    }
                }
                lstReport.Items.Add("[IMMUNIZED] USB Autorun disabled in Windows Registry.");
                lblStatus.Text = "System immunized against USB Autorun viruses!";
                MessageBox.Show(
                    "USB Autorun has been permanently blocked for your safety!",
                    "System Immunized",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }

    static class UsbGuardProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineUsbGuardForm());
        }
    }
}
