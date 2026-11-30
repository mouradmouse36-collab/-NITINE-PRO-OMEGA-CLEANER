using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitineEngine
{
    public class NitineSettingsArabicForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmEnableComposition(uint uCompositionAction);

        [DllImport("psapi.dll")]
        private static extern bool EmptyWorkingSet(IntPtr hProcess);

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

        public NitineSettingsArabicForm()
        {
            _iniPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "settings.ini");
            InitializeArabicSettingsUI();
            LoadSettingsFromFile(_iniPath);
        }
        private void InitializeArabicSettingsUI()
        {
            this.Text = "نايتين برو v16 - إعدادات البرنامج والنسخ الاحتياطي";
            this.Size = new Size(560, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "مركز الإعدادات المتقدمة وسياسات الحماية (18 خياراً)";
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

            TabPage tabSec = new TabPage("1. الحماية والدرع الأحمر");
            tabSec.BackColor = Color.White;

            TabPage tabPerf = new TabPage("2. الأداء والتنظيف");
            tabPerf.BackColor = Color.White;

            TabPage tabSys = new TabPage("3. النظام والنسخ الاحتياطي");
            tabSys.BackColor = Color.White;

            chkConfirmStop = CreateCheckBox(
                "طلب تأكيد قبل إيقاف Windows Defender أو التحديثات", 18, true);
            chkShowRedBanner = CreateCheckBox(
                "إظهار شريط التحذير الأحمر للخدمات الحساسة عند التشغيل", 52, true);
            chkStrictRedLock = CreateCheckBox(
                "تفعيل القفل الصارم على جميع خدمات النظام الحمراء", 86, true);
            chkWarningSound = CreateCheckBox(
                "إصدار صوت تنبيه عند محاولة إيقاف خدمة مقفلة", 120, true);
            chkProtectCriticalProcs = CreateCheckBox(
                "منع إغلاق عمليات ويندوز الأساسية (csrss, lsass)", 154, true);
            chkEnableAuditLog = CreateCheckBox(
                "تسجيل كافة العمليات الأمنية في ملف nitine_audit.log", 188, true);

            tabSec.Controls.Add(chkConfirmStop);
            tabSec.Controls.Add(chkShowRedBanner);
            tabSec.Controls.Add(chkStrictRedLock);
            tabSec.Controls.Add(chkWarningSound);
            tabSec.Controls.Add(chkProtectCriticalProcs);
            tabSec.Controls.Add(chkEnableAuditLog);

            chkAutoRamBoost = CreateCheckBox(
                "تنظيف الرام تلقائياً بمجرد فتح البرنامج أو الحفظ", 18, false);
            chkCleanTempOnExit = CreateCheckBox(
                "حذف الملفات المؤقتة (Temp) تلقائياً عند إغلاق البرنامج", 52, false);
            chkCleanPrefetch = CreateCheckBox(
                "تنظيف ملفات التمهيد القديمة (Prefetch) عند التنظيف", 86, false);
            chkHighPerfPower = CreateCheckBox(
                "تفعيل خطة الطاقة القصوى (High Performance) فوراً", 120, false);
            chkDisableAero = CreateCheckBox(
                "إيقاف شفافية ويندوز 7 (Aero) بشكل دائم لزيادة السرعة", 154, false);
            chkCreateRestorePoint = CreateCheckBox(
                "إنشاء نقطة استعادة للنظام قبل التنظيف العميق", 188, true);

            tabPerf.Controls.Add(chkAutoRamBoost);
            tabPerf.Controls.Add(chkCleanTempOnExit);
            tabPerf.Controls.Add(chkCleanPrefetch);
            tabPerf.Controls.Add(chkHighPerfPower);
            tabPerf.Controls.Add(chkDisableAero);
            tabPerf.Controls.Add(chkCreateRestorePoint);

            chkStartWithWindows = CreateCheckBox(
                "تشغيل حزمة نايتين برو تلقائياً مع إقلاع ويندوز 7", 18, false);
            chkStartWithWindows.ForeColor = Color.DarkBlue;

            chkAlwaysOnTop = CreateCheckBox(
                "إبقاء نافذة البرنامج في المقدمة دائماً فوق النوافذ", 52, false);
            chkMinimizeToTray = CreateCheckBox(
                "تصغير البرنامج بجانب الساعة عند الإغلاق", 86, false);
            chkVerifyDllOnBoot = CreateCheckBox(
                "فحص سلامة ملفات rules.xml و DLL عند التشغيل", 120, true);

            btnExport = new Button();
            btnExport.Text = "تصدير نسخة احتياطية (.ini)";
            btnExport.BackColor = Color.SteelBlue;
            btnExport.ForeColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Location = new Point(255, 165);
            btnExport.Size = new Size(215, 36);
            btnExport.Click += new EventHandler(BtnExport_Click);

            btnImport = new Button();
            btnImport.Text = "استيراد نسخة احتياطية (.ini)";
            btnImport.BackColor = Color.Teal;
            btnImport.ForeColor = Color.White;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Location = new Point(20, 165);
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
            btnSave.Text = "حفظ وتطبيق كافة الإعدادات";
            btnSave.BackColor = Color.SeaGreen;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(265, 332);
            btnSave.Size = new Size(265, 42);
            btnSave.Click += new EventHandler(BtnSave_Click);

            btnReset = new Button();
            btnReset.Text = "استعادة الإعدادات الافتراضية";
            btnReset.BackColor = Color.DimGray;
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(15, 332);
            btnReset.Size = new Size(235, 42);
            btnReset.Click += new EventHandler(BtnReset_Click);

            lblStatus = new Label();
            lblStatus.Text = "ملف الإعدادات: settings.ini (التطبيق الفوري نشط)";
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
            chk.Font = new Font("Tahoma", 9F, FontStyle.Regular);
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
                lblStatus.Text = "تم تحميل الإعدادات بنجاح.";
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

        private void ApplyLiveSystemTweaks()
        {
            try
            {
                if (chkDisableAero.Checked)
                {
                    DwmEnableComposition(0);
                    RunHiddenCmd("sc config uxsms start= demand && net stop uxsms /y");
                }
                else
                {
                    RunHiddenCmd("sc config uxsms start= auto && net start uxsms");
                    DwmEnableComposition(1);
                }
            }
            catch { }

            if (chkHighPerfPower.Checked)
            {
                RunHiddenCmd("powercfg -setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
            }

            if (chkAutoRamBoost.Checked)
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try { EmptyWorkingSet(p.Handle); } catch { }
                }
            }
        }

        private void RunHiddenCmd(string cmd)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd);
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                Process.Start(psi);
            }
            catch { }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveSettingsToFile(_iniPath);
            ApplyWindowsStartup(chkStartWithWindows.Checked);
            ApplyLiveSystemTweaks();
            lblStatus.Text = "تم حفظ وتطبيق جميع الإعدادات فوراً!";
            MessageBox.Show("تم حفظ وتطبيق الإعدادات على النظام بنجاح!", "إعدادات نايتين برو");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "INI (*.ini)|*.ini";
            sfd.FileName = "NitinePro_Backup.ini";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                SaveSettingsToFile(sfd.FileName);
                lblStatus.Text = "تم تصدير النسخة الاحتياطية بنجاح.";
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "INI (*.ini)|*.ini";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                LoadSettingsFromFile(ofd.FileName);
                lblStatus.Text = "تم استيراد النسخة الاحتياطية. اضغط حفظ للتطبيق.";
            }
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
                                "NitineHub_AR.exe");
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
            ApplyLiveSystemTweaks();
            lblStatus.Text = "تمت استعادة الإعدادات الافتراضية.";
        }
    }

    static class SettingsArabicProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineSettingsArabicForm());
        }
    }
}
