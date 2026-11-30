using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace NitineEngine
{
    public class LiveArabicTranslator
    {
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumChildWindows(IntPtr hWndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool SetWindowText(IntPtr hWnd, string lpString);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        private const uint WM_SETTEXT = 0x000C;
        private static Dictionary<string, string> _dict;

        static LiveArabicTranslator()
        {
            _dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            _dict.Add("NITINE PRO - Safe Registry & Leftovers Cleaner", "نايتين برو - منظف الريجستري وبقايا البرامج");
            _dict.Add("REGISTRY LEFTOVERS SCANNER & CLEANER (RED SHIELD PROTECTED)", "فاحص ومنظف بقايا الريجستري (محمي بالدرع الأحمر)");
            _dict.Add("1. Scan Broken Registry & Leftovers", "1. فحص بقايا البرامج في الريجستري");
            _dict.Add("1. Scan Broken Registry Leftovers", "1. فحص بقايا البرامج في الريجستري");
            _dict.Add("2. Backup Registry First (.reg)", "2. أخذ نسخة احتياطية أولاً (.reg)");
            _dict.Add("3. Clean Checked Leftovers Safely", "3. تنظيف البقايا المحددة بأمان تام");
            _dict.Add("Search Service:", "بحث عن خدمة:");
            _dict.Add("Search App:", "بحث عن برنامج:");
            _dict.Add("Search Task:", "بحث عن مهمة:");
            _dict.Add("Clear", "مسح");
            _dict.Add("Refresh", "تحديث");
            _dict.Add("Refresh List", "تحديث القائمة");
            _dict.Add("Refresh Services", "تحديث الخدمات");
            _dict.Add("Stop Selected Service", "إيقاف الخدمة المحددة");
            _dict.Add("LOCKED (CANNOT STOP)", "مقفل (ممنوع الإيقاف)");
            _dict.Add("Stop Allowed Service", "إيقاف الخدمة المسموحة");
            _dict.Add("Force Kill Selected App", "إنهاء البرنامج المعلق فوراً");
            _dict.Add("Empty Windows Recycle Bin", "تفريغ سلة المهملات بالكامل");
            _dict.Add("Disable Selected Task", "تعطيل المهمة المحددة");
            _dict.Add("Enable Selected Task", "تفعيل المهمة المحددة");
            _dict.Add("Disable Selected Startup App", "تعطيل البرنامج عند الإقلاع");
            _dict.Add("1-Click Browser Cache Clean", "تنظيف كاش المتصفحات بنقرة");
            _dict.Add("Reload Audit Log", "تحديث سجل الأمان");
            _dict.Add("Auto-Fix Red Services", "إصلاح تلقائي للخدمات الحمراء");
        }

        public static void TranslateAllOpenWindows()
        {
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (IsWindowVisible(hWnd))
                {
                    TranslateSingleHandle(hWnd);
                    EnumChildWindows(hWnd, delegate(IntPtr childWnd, IntPtr childParam)
                    {
                        TranslateSingleHandle(childWnd);
                        return true;
                    }, IntPtr.Zero);
                }
                return true;
            }, IntPtr.Zero);
        }

        private static void TranslateSingleHandle(IntPtr hWnd)
        {
            StringBuilder sb = new StringBuilder(512);
            int len = GetWindowText(hWnd, sb, sb.Capacity);
            if (len <= 0) return;

            string currentText = sb.ToString().Trim();
            string arabicText;
            if (_dict.TryGetValue(currentText, out arabicText))
            {
                SetWindowText(hWnd, arabicText);
                SendMessage(hWnd, WM_SETTEXT, IntPtr.Zero, arabicText);
            }
        }
    }
    public class NitineHubArabicForm : Form
    {
        private Label lblStatus;
        private Timer _translateTimer;

        public NitineHubArabicForm()
        {
            InitializeArabicHubUI();

            _translateTimer = new Timer();
            _translateTimer.Interval = 400;
            _translateTimer.Tick += delegate { LiveArabicTranslator.TranslateAllOpenWindows(); };
            _translateTimer.Start();
        }

        private void InitializeArabicHubUI()
        {
            this.Text = "حزمة نايتين برو أوميجا v16 - مركز التحكم الشامل (12 أداة)";
            this.Size = new Size(560, 785);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "حزمة نايتين برو أوميجا v16 - لوحة التحكم الشاملة (12 أداة)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblSub = new Label();
            lblSub.Text = "اختر الأداة المناسبة لتسريع وتنظيف وحماية نظام ويندوز 7:";
            lblSub.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblSub.Location = new Point(25, 48);
            lblSub.Size = new Size(500, 20);

            Button btn1 = CreateBigBtn(
                "1. إلغاء تثبيت البرامج وأوضاع التشغيل السريعة",
                Color.FromArgb(41, 128, 185), 72, "NitinePro_Modes.exe");

            Button btn2 = CreateBigBtn(
                "2. درع التحذيرات الحمراء وإدارة خدمات النظام",
                Color.Crimson, 118, "NitineWarnings.exe");

            Button btn3 = CreateBigBtn(
                "3. منظف سجل النظام (الريجستري) وبقايا البرامج",
                Color.FromArgb(142, 68, 173), 164, "NitineRegistryCleaner.exe");

            Button btn4 = CreateBigBtn(
                "4. مدير وحاذف الملفات المستعصية (نسخ / قص / حذف قسري)",
                Color.FromArgb(183, 28, 28), 210, "NitineFileLocker_AR.exe");

            Button btn5 = CreateBigBtn(
                "5. مدير العمليات الآمن وإنهاء البرامج المعلقة",
                Color.FromArgb(192, 57, 43), 256, "NitineProcessGuard.exe");

            Button btn6 = CreateBigBtn(
                "6. حارس المهام الخفية المجدولة في الخلفية",
                Color.FromArgb(211, 84, 0), 302, "NitineTaskGuard.exe");

            Button btn7 = CreateBigBtn(
                "7. حماية الفلاشات وإزالة فيروس الاختصارات",
                Color.FromArgb(22, 160, 133), 348, "NitineUsbGuard.exe");

            Button btn8 = CreateBigBtn(
                "8. تسريع إقلاع الويندوز وتنظيف المتصفحات",
                Color.SeaGreen, 394, "NitineStartupCleaner.exe");

            Button btn9 = CreateBigBtn(
                "9. صندوق الأدوات الإضافية (10 أدوات تسريع وإصلاح)",
                Color.Purple, 440, "NitineExtraTools.exe");

            Button btn10 = CreateBigBtn(
                "10. المراقبة الحية للرام والدرع الأمني والإصلاح",
                Color.DarkOrange, 486, "NitineMonitor.exe");

            Button btn11 = CreateBigBtn(
                "11. الإعدادات المتقدمة والنسخ الاحتياطي (18 خياراً)",
                Color.FromArgb(52, 73, 94), 532, "NitineSettings_AR.exe");

            Button btn12 = CreateBigBtn(
                "12. الإعدادات السريعة للبرنامج (10 خيارات أساسية)",
                Color.FromArgb(44, 62, 80), 578, "NitineQuickSettings_AR.exe");

            Panel pnlAbout = new Panel();
            pnlAbout.BackColor = Color.White;
            pnlAbout.BorderStyle = BorderStyle.FixedSingle;
            pnlAbout.Location = new Point(25, 628);
            pnlAbout.Size = new Size(500, 42);

            Label lblDev = new Label();
            lblDev.Text = "حزمة نايتين برو أوميجا الإصدار 16 | مخصصة لويندوز 7";
            lblDev.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblDev.ForeColor = Color.FromArgb(44, 62, 80);
            lblDev.Location = new Point(115, 12);
            lblDev.Size = new Size(370, 20);

            Button btnAbout = new Button();
            btnAbout.Text = "حول البرنامج";
            btnAbout.BackColor = Color.Gold;
            btnAbout.ForeColor = Color.Black;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            btnAbout.Location = new Point(10, 7);
            btnAbout.Size = new Size(90, 26);
            btnAbout.Click += new EventHandler(BtnAbout_Click);

            pnlAbout.Controls.Add(lblDev);
            pnlAbout.Controls.Add(btnAbout);

            lblStatus = new Label();
            lblStatus.Text = "جاهز: تم دمج جميع الأدوات الـ 12 بنجاح (الإصدار 16).";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 10, 0);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblSub);
            this.Controls.Add(btn1);
            this.Controls.Add(btn2);
            this.Controls.Add(btn3);
            this.Controls.Add(btn4);
            this.Controls.Add(btn5);
            this.Controls.Add(btn6);
            this.Controls.Add(btn7);
            this.Controls.Add(btn8);
            this.Controls.Add(btn9);
            this.Controls.Add(btn10);
            this.Controls.Add(btn11);
            this.Controls.Add(btn12);
            this.Controls.Add(pnlAbout);
            this.Controls.Add(lblStatus);
        }
        private void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "حزمة نايتين برو أوميجا - الإصدار 16 (12 أداة في 1)\n\n" +
                "منظومة متكاملة لتسريع وتنظيف وحماية نظام ويندوز 7.\n" +
                "- درع الحماية الأحمر لمنع إيقاف خدمات وعمليات النظام الحساسة.\n" +
                "- مدير وحاذف الملفات المستعصية (نسخ / قص / حذف قسري).\n" +
                "- إعدادات متقدمة وسريعة باللغة العربية مع حفظ تلقائي.",
                "حول حزمة نايتين برو v16",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private Button CreateBigBtn(string title, Color bg, int y, string targetExe)
        {
            Button btn = new Button();
            btn.Text = title;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btn.Size = new Size(500, 38);
            btn.Location = new Point(25, y);
            btn.Cursor = Cursors.Hand;
            btn.Click += delegate { LaunchModule(targetExe); };
            return btn;
        }

        private void LaunchModule(string exeName)
        {
            string fullPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, exeName);

            if (!File.Exists(fullPath) && exeName == "NitinePro_Modes.exe")
            {
                fullPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "NitinePro.exe");
            }

            if (File.Exists(fullPath))
            {
                Process.Start(fullPath);
                lblStatus.Text = "تم تشغيل الأداة: " + Path.GetFileName(fullPath);
            }
            else
            {
                MessageBox.Show(
                    "الملف المطلوب غير موجود في المجلد: " + exeName,
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }

    static class HubArabicProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineHubArabicForm());
        }
    }
}
