using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitineEngine
{
    public class NitineSettingsForm : Form
    {
        private TabControl tabMain;
        private CheckBox chkConfirmStop;
        private CheckBox chkShowRedBanner;
        private CheckBox chkStrictRedLock;
        private CheckBox chkWarningSound;
        private CheckBox chkProtectCriticalProcs;
        private CheckBox chkEnableAuditLog;
        private CheckBox chkAutoRamBoost;
        private CheckBox chkCleanTempOnExit;
        private CheckBox chkCleanPrefetch;
        private CheckBox chkHighPerfPower;
        private CheckBox chkDisableAero;
        private CheckBox chkCreateRestorePoint;
        private CheckBox chkStartWithWindows;
        private CheckBox chkAlwaysOnTop;
        private CheckBox chkMinimizeToTray;
        private CheckBox chkVerifyDllOnBoot;
        private Button btnSave;
        private Button btnReset;
        private Button btnExport;
        private Button btnImport;
        private Label lblStatus;
        private string _iniPath;

        public NitineSettingsForm()
        {
            _iniPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "settings.ini");
            InitializeSettingsUI();
            LoadSettingsFromFile(_iniPath);
        }
        private void InitializeSettingsUI()
        {
            this.Text = "NITINE PRO - Settings";
            this.Size = new Size(560, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "NITINE PRO - CONFIGURATION";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            tabMain = new TabControl();
            tabMain.Location = new Point(15, 50);
            tabMain.Size = new Size(515, 265);
            tabMain.Font = new Font("Tahoma", 9F, FontStyle.Bold);

            TabPage tabSec = new TabPage("1. Security");
            tabSec.BackColor = Color.White;

            TabPage tabPerf = new TabPage("2. Performance");
            tabPerf.BackColor = Color.White;

            TabPage tabSys = new TabPage("3. System");
            tabSys.BackColor = Color.White;

            chkConfirmStop = CreateCheckBox(
                "Confirm before stopping Defender/Update", 18, true);
            chkShowRedBanner = CreateCheckBox(
                "Show Red Warning Banner on startup", 52, true);
            chkStrictRedLock = CreateCheckBox(
                "Strict lock on RED system services", 86, true);
            chkWarningSound = CreateCheckBox(
                "Play beep when clicking locked service", 120, true);
            chkProtectCriticalProcs = CreateCheckBox(
                "Block closing core Windows processes", 154, true);
            chkEnableAuditLog = CreateCheckBox(
                "Save actions to nitine_audit.log", 188, true);

            tabSec.Controls.Add(chkConfirmStop);
            tabSec.Controls.Add(chkShowRedBanner);
            tabSec.Controls.Add(chkStrictRedLock);
            tabSec.Controls.Add(chkWarningSound);
            tabSec.Controls.Add(chkProtectCriticalProcs);
            tabSec.Controls.Add(chkEnableAuditLog);

            chkAutoRamBoost = CreateCheckBox(
                "Auto Smart RAM Boost on startup", 18, false);
            chkCleanTempOnExit = CreateCheckBox(
                "Auto clean Temp files on exit", 52, false);
            chkCleanPrefetch = CreateCheckBox(
                "Clean old Prefetch files", 86, false);
            chkHighPerfPower = CreateCheckBox(
                "Activate High Performance power plan", 120, false);
            chkDisableAero = CreateCheckBox(
                "Disable Win 7 Aero transparency", 154, false);
            chkCreateRestorePoint = CreateCheckBox(
                "Create Restore Point before clean", 188, true);

            tabPerf.Controls.Add(chkAutoRamBoost);
            tabPerf.Controls.Add(chkCleanTempOnExit);
            tabPerf.Controls.Add(chkCleanPrefetch);
            tabPerf.Controls.Add(chkHighPerfPower);
            tabPerf.Controls.Add(chkDisableAero);
            tabPerf.Controls.Add(chkCreateRestorePoint);

            chkStartWithWindows = CreateCheckBox(
                "Run automatically with Windows 7", 18, false);
            chkAlwaysOnTop = CreateCheckBox(
                "Keep window always on top", 52, false);
            chkMinimizeToTray = CreateCheckBox(
                "Minimize to System Tray on close", 86, false);
            chkVerifyDllOnBoot = CreateCheckBox(
                "Verify rules.xml & DLLs on boot", 120, true);

            btnExport = new Button();
            btnExport.Text = "Export Backup";
            btnExport.BackColor = Color.SteelBlue;
            btnExport.ForeColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Location = new Point(20, 165);
            btnExport.Size = new Size(215, 36);
            btnExport.Click += new EventHandler(BtnExport_Click);

            btnImport = new Button();
            btnImport.Text = "Import Backup";
            btnImport.BackColor = Color.Teal;
            btnImport.ForeColor = Color.White;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Location = new Point(255, 165);
            btnImport.Size = new Size(215, 36);
            btnImport.Click += new EventHandler(BtnImport_Click);

            tabSys.Controls.Add(chkStartWithWindows);
            tabSys.Controls.Add(chkAlwaysOnTop);
            tabSys.Controls.Add(chkMinimizeToTray);
            tabSys.Controls.Add(chkVerifyDllOnBoot);
            tabSys.Controls.Add(btnExport);
            tabSys.Controls.Add(btnImport);

            tabMain.TabPages.Add(tabSec);
            tabMain.TabPages.Add(tabPerf);
            tabMain.TabPages.Add(tabSys);

            btnSave = new Button();
            btnSave.Text = "Save All Settings";
            btnSave.BackColor = Color.SeaGreen;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(15, 332);
            btnSave.Size = new Size(265, 42);
            btnSave.Click += new EventHandler(BtnSave_Click);

            btnReset = new Button();
            btnReset.Text = "Reset Defaults";
            btnReset.BackColor = Color.DimGray;
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(295, 332);
            btnReset.Size = new Size(235, 42);
            btnReset.Click += new EventHandler(BtnReset_Click);

            lblStatus = new Label();
            lblStatus.Text = "Config: settings.ini";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(tabMain);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnReset);
            this.Controls.Add(lblStatus);
        }
        private CheckBox CreateCheckBox(string text, int y, bool def)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Location = new Point(20, y);
            chk.Size = new Size(465, 25);
            chk.Checked = def;
            return chk;
        }

        private void LoadSettingsFromFile(string path)
        {
            if (!File.Exists(path)) return;
            try
            {
                using (StreamReader r = new StreamReader(path))
                {
                    string line;
                    while ((line = r.ReadLine()) != null)
                    {
                        if (line.StartsWith("ConfirmStop="))
                            chkConfirmStop.Checked = ParseBool(line);
                        else if (line.StartsWith("ShowRedBanner="))
                            chkShowRedBanner.Checked = ParseBool(line);
                        else if (line.StartsWith("StrictRedLock="))
                            chkStrictRedLock.Checked = ParseBool(line);
                        else if (line.StartsWith("WarningSound="))
                            chkWarningSound.Checked = ParseBool(line);
                        else if (line.StartsWith("ProtectCriticalProcs="))
                            chkProtectCriticalProcs.Checked = ParseBool(line);
                        else if (line.StartsWith("EnableAuditLog="))
                            chkEnableAuditLog.Checked = ParseBool(line);
                        else if (line.StartsWith("AutoRamBoost="))
                            chkAutoRamBoost.Checked = ParseBool(line);
                        else if (line.StartsWith("CleanTempOnExit="))
                            chkCleanTempOnExit.Checked = ParseBool(line);
                        else if (line.StartsWith("CleanPrefetch="))
                            chkCleanPrefetch.Checked = ParseBool(line);
                        else if (line.StartsWith("HighPerfPower="))
                            chkHighPerfPower.Checked = ParseBool(line);
                        else if (line.StartsWith("DisableAero="))
                            chkDisableAero.Checked = ParseBool(line);
                        else if (line.StartsWith("CreateRestorePoint="))
                            chkCreateRestorePoint.Checked = ParseBool(line);
                        else if (line.StartsWith("StartWithWindows="))
                            chkStartWithWindows.Checked = ParseBool(line);
                        else if (line.StartsWith("AlwaysOnTop="))
                            chkAlwaysOnTop.Checked = ParseBool(line);
                        else if (line.StartsWith("MinimizeToTray="))
                            chkMinimizeToTray.Checked = ParseBool(line);
                        else if (line.StartsWith("VerifyDllOnBoot="))
                            chkVerifyDllOnBoot.Checked = ParseBool(line);
                    }
                }
            }
            catch { }
        }

        private bool ParseBool(string line)
        {
            int idx = line.IndexOf('=');
            if (idx < 0) return false;
            string val = line.Substring(idx + 1).Trim();
            return val.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private void SaveSettingsToFile(string path)
        {
            using (StreamWriter w = new StreamWriter(path, false))
            {
                w.WriteLine("ConfirmStop=" + chkConfirmStop.Checked);
                w.WriteLine("ShowRedBanner=" + chkShowRedBanner.Checked);
                w.WriteLine("StrictRedLock=" + chkStrictRedLock.Checked);
                w.WriteLine("WarningSound=" + chkWarningSound.Checked);
                w.WriteLine("ProtectCriticalProcs=" + chkProtectCriticalProcs.Checked);
                w.WriteLine("EnableAuditLog=" + chkEnableAuditLog.Checked);
                w.WriteLine("AutoRamBoost=" + chkAutoRamBoost.Checked);
                w.WriteLine("CleanTempOnExit=" + chkCleanTempOnExit.Checked);
                w.WriteLine("CleanPrefetch=" + chkCleanPrefetch.Checked);
                w.WriteLine("HighPerfPower=" + chkHighPerfPower.Checked);
                w.WriteLine("DisableAero=" + chkDisableAero.Checked);
                w.WriteLine("CreateRestorePoint=" + chkCreateRestorePoint.Checked);
                w.WriteLine("StartWithWindows=" + chkStartWithWindows.Checked);
                w.WriteLine("AlwaysOnTop=" + chkAlwaysOnTop.Checked);
                w.WriteLine("MinimizeToTray=" + chkMinimizeToTray.Checked);
                w.WriteLine("VerifyDllOnBoot=" + chkVerifyDllOnBoot.Checked);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveSettingsToFile(_iniPath);
            ApplyWindowsStartup(chkStartWithWindows.Checked);
            lblStatus.Text = "Saved to settings.ini!";
            MessageBox.Show("Settings saved!", "NITINE PRO");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "INI (*.ini)|*.ini";
            sfd.FileName = "NitinePro_Backup.ini";
            if (sfd.ShowDialog() == DialogResult.OK)
                SaveSettingsToFile(sfd.FileName);
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "INI (*.ini)|*.ini";
            if (ofd.ShowDialog() == DialogResult.OK)
                LoadSettingsFromFile(ofd.FileName);
        }

        private void ApplyWindowsStartup(bool enable)
        {
            try
            {
                string sub = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(sub, true))
                {
                    if (k != null)
                    {
                        if (enable)
                        {
                            string exe = Path.Combine(
                                AppDomain.CurrentDomain.BaseDirectory,
                                "NitinePro.exe");
                            k.SetValue("NitineProSuite", "\"" + exe + "\"");
                        }
                        else
                        {
                            k.DeleteValue("NitineProSuite", false);
                        }
                    }
                }
            }
            catch { }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            chkConfirmStop.Checked = true;
            chkShowRedBanner.Checked = true;
            chkStrictRedLock.Checked = true;
            chkWarningSound.Checked = true;
            chkProtectCriticalProcs.Checked = true;
            chkEnableAuditLog.Checked = true;
            chkAutoRamBoost.Checked = false;
            chkCleanTempOnExit.Checked = false;
            chkCleanPrefetch.Checked = false;
            chkHighPerfPower.Checked = false;
            chkDisableAero.Checked = false;
            chkCreateRestorePoint.Checked = true;
            chkStartWithWindows.Checked = false;
            chkAlwaysOnTop.Checked = false;
            chkMinimizeToTray.Checked = false;
            chkVerifyDllOnBoot.Checked = true;
            lblStatus.Text = "Reset done.";
        }
    }

    static class SettingsProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineSettingsForm());
        }
    }
}
