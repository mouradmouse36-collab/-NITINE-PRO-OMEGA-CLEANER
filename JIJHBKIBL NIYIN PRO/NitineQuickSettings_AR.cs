using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NitineEngine
{
    public class NitineQuickSettingsArabicForm : Form
    {
        private CheckBox chkConfirmStop;
        private CheckBox chkShowRedBanner;
        private CheckBox chkStrictRedLock;
        private CheckBox chkWarningSound;
        private CheckBox chkAutoRamBoost;
        private CheckBox chkCleanTempOnExit;
        private CheckBox chkHighPerfPower;
        private CheckBox chkCreateRestorePoint;
        private CheckBox chkStartWithWindows;
        private CheckBox chkAlwaysOnTop;

        private Button btnSave;
        private Button btnReset;
        private Label lblStatus;
        private string _iniPath;

        public NitineQuickSettingsArabicForm()
        {
            _iniPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "settings.ini");
            InitializeQuickArabicUI();
            LoadSettingsFromFile(_iniPath);
        }

        private void InitializeQuickArabicUI()
        {
            this.Text = "نايتين برو v16 - الإعدادات السريعة للبرنامج";
            this.Size = new Size(530, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label lblHeader = new Label();
            lblHeader.Text = "حزمة نايتين برو - الإعدادات السريعة (10 خيارات أساسية)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblSec1 = CreateSectionLabel(
                "1. الحماية والتحذيرات الحمراء", 50);
            chkConfirmStop = CreateCheckBox(
                "طلب تأكيد قبل إيقاف Windows Defender أو التحديثات", 76, true);
            chkShowRedBanner = CreateCheckBox(
                "إظهار شريط التحذير الأحمر للخدمات الحساسة عند البدء", 104, true);
            chkStrictRedLock = CreateCheckBox(
                "تفعيل القفل الصارم على جميع خدمات النظام الحمراء", 132, true);
            chkWarningSound = CreateCheckBox(
                "إصدار صوت تنبيه عند النقر على خدمة مقفلة", 160, true);

            Label lblSec2 = CreateSectionLabel(
                "2. الأداء والتنظيف التلقائي", 196);
            chkAutoRamBoost = CreateCheckBox(
                "تنظيف الرام تلقائياً بمجرد فتح البرنامج", 222, false);
            chkCleanTempOnExit = CreateCheckBox(
                "تنظيف ملفات Temp المؤقتة تلقائياً عند الخروج", 250, false);
            chkHighPerfPower = CreateCheckBox(
                "تفعيل خطة الطاقة القصوى (High Performance) تلقائياً", 278, false);
            chkCreateRestorePoint = CreateCheckBox(
                "إنشاء نقطة استعادة للنظام قبل التنظيف العميق", 306, true);

            Label lblSec3 = CreateSectionLabel(
                "3. سلوك النظام والواجهة", 342);
            chkStartWithWindows = CreateCheckBox(
                "تشغيل نايتين برو تلقائياً مع إقلاع ويندوز 7", 368, false);
            chkStartWithWindows.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            chkStartWithWindows.ForeColor = Color.DarkBlue;

            chkAlwaysOnTop = CreateCheckBox(
                "إبقاء نافذة البرنامج في المقدمة دائماً", 396, false);

            btnSave = new Button();
            btnSave.Text = "حفظ الإعدادات";
            btnSave.BackColor = Color.SeaGreen;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnSave.Location = new Point(250, 434);
            btnSave.Size = new Size(240, 38);
            btnSave.Click += new EventHandler(BtnSave_Click);

            btnReset = new Button();
            btnReset.Text = "استعادة الافتراضي";
            btnReset.BackColor = Color.DimGray;
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnReset.Location = new Point(25, 434);
            btnReset.Size = new Size(210, 38);
            btnReset.Click += new EventHandler(BtnReset_Click);

            lblStatus = new Label();
            lblStatus.Text = "ملف الإعدادات: settings.ini (جاهز)";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 30;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblSec1);
            this.Controls.Add(chkConfirmStop);
            this.Controls.Add(chkShowRedBanner);
            this.Controls.Add(chkStrictRedLock);
            this.Controls.Add(chkWarningSound);
            this.Controls.Add(lblSec2);
            this.Controls.Add(chkAutoRamBoost);
            this.Controls.Add(chkCleanTempOnExit);
            this.Controls.Add(chkHighPerfPower);
            this.Controls.Add(chkCreateRestorePoint);
            this.Controls.Add(lblSec3);
            this.Controls.Add(chkStartWithWindows);
            this.Controls.Add(chkAlwaysOnTop);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnReset);
            this.Controls.Add(lblStatus);
        }
        private Label CreateSectionLabel(string text, int yPos)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lbl.ForeColor = Color.DarkRed;
            lbl.Location = new Point(20, yPos);
            lbl.Size = new Size(470, 22);
            return lbl;
        }

        private CheckBox CreateCheckBox(string text, int yPos, bool defaultChecked)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            chk.Location = new Point(30, yPos);
            chk.Size = new Size(465, 24);
            chk.Checked = defaultChecked;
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
                        else if (line.StartsWith("AutoRamBoost="))
                            chkAutoRamBoost.Checked = ParseBool(line);
                        else if (line.StartsWith("CleanTempOnExit="))
                            chkCleanTempOnExit.Checked = ParseBool(line);
                        else if (line.StartsWith("HighPerfPower="))
                            chkHighPerfPower.Checked = ParseBool(line);
                        else if (line.StartsWith("CreateRestorePoint="))
                            chkCreateRestorePoint.Checked = ParseBool(line);
                        else if (line.StartsWith("StartWithWindows="))
                            chkStartWithWindows.Checked = ParseBool(line);
                        else if (line.StartsWith("AlwaysOnTop="))
                            chkAlwaysOnTop.Checked = ParseBool(line);
                    }
                }
                lblStatus.Text = "تم تحميل الإعدادات من settings.ini";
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (StreamWriter w = new StreamWriter(_iniPath, false))
                {
                    w.WriteLine("ConfirmStop=" + chkConfirmStop.Checked);
                    w.WriteLine("ShowRedBanner=" + chkShowRedBanner.Checked);
                    w.WriteLine("StrictRedLock=" + chkStrictRedLock.Checked);
                    w.WriteLine("WarningSound=" + chkWarningSound.Checked);
                    w.WriteLine("AutoRamBoost=" + chkAutoRamBoost.Checked);
                    w.WriteLine("CleanTempOnExit=" + chkCleanTempOnExit.Checked);
                    w.WriteLine("HighPerfPower=" + chkHighPerfPower.Checked);
                    w.WriteLine("CreateRestorePoint=" + chkCreateRestorePoint.Checked);
                    w.WriteLine("StartWithWindows=" + chkStartWithWindows.Checked);
                    w.WriteLine("AlwaysOnTop=" + chkAlwaysOnTop.Checked);
                }

                ApplyWindowsStartup(chkStartWithWindows.Checked);
                lblStatus.Text = "تم حفظ الإعدادات بنجاح في settings.ini!";
                MessageBox.Show("تم حفظ الإعدادات بنجاح!", "إعدادات نايتين برو");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message);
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
            chkAutoRamBoost.Checked = false;
            chkCleanTempOnExit.Checked = false;
            chkHighPerfPower.Checked = false;
            chkCreateRestorePoint.Checked = true;
            chkStartWithWindows.Checked = false;
            chkAlwaysOnTop.Checked = false;
            lblStatus.Text = "تمت استعادة الإعدادات الافتراضية.";
        }
    }

    static class QuickSettingsArabicProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineQuickSettingsArabicForm());
        }
    }
}
