using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineHubForm : Form
    {
        private Label lblStatus;

        public NitineHubForm()
        {
            InitializeHubUI();
        }

        private void InitializeHubUI()
        {
            this.Text = "NITINE PRO OMEGA SUITE v16 - Control Center (10-in-1)";
            this.Size = new Size(555, 710);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "NITINE PRO OMEGA SUITE v16 - ALL-IN-ONE HUB (10 TOOLS)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 42;

            Label lblSub = new Label();
            lblSub.Text = "Select any tool below to optimize, clean, and protect Windows 7:";
            lblSub.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSub.Location = new Point(25, 50);
            lblSub.Size = new Size(495, 20);

            Button btn1 = CreateBigBtn(
                "1. Main Uninstaller & Modes (البرنامج الرئيسي + الأوضاع)",
                Color.FromArgb(41, 128, 185), 76, "NitinePro_Modes.exe");

            Button btn2 = CreateBigBtn(
                "2. Red Warnings Shield (درع التحذيرات الحمراء والخدمات)",
                Color.Crimson, 125, "NitineWarnings.exe");

            Button btn3 = CreateBigBtn(
                "3. Safe Registry & Leftovers Cleaner (منظف الريجستري المحمي)",
                Color.FromArgb(142, 68, 173), 174, "NitineRegistryCleaner.exe");

            Button btn4 = CreateBigBtn(
                "4. Safe Process Killer & Recycle Bin (إنهاء البرامج المعلقة)",
                Color.FromArgb(192, 57, 43), 223, "NitineProcessGuard.exe");

            Button btn5 = CreateBigBtn(
                "5. Background Task Guard (حارس المهام الخفية المجدولة)",
                Color.FromArgb(211, 84, 0), 272, "NitineTaskGuard.exe");

            Button btn6 = CreateBigBtn(
                "6. USB & Shortcut Virus Shield (حماية الفلاشات وإظهار الملفات)",
                Color.FromArgb(22, 160, 133), 321, "NitineUsbGuard.exe");

            Button btn7 = CreateBigBtn(
                "7. Easy Startup & Browser Cleaner (تسريع الإقلاع والمتصفحات)",
                Color.SeaGreen, 370, "NitineStartupCleaner.exe");

            Button btn8 = CreateBigBtn(
                "8. 10 Extra Speed & Repair Tools (10 أدوات تسريع وإصلاح)",
                Color.Purple, 419, "NitineExtraTools.exe");

            Button btn9 = CreateBigBtn(
                "9. Live Hardware & Shield Monitor (المراقبة الحية والإصلاح)",
                Color.DarkOrange, 468, "NitineMonitor.exe");

            Button btn10 = CreateBigBtn(
                "10. Master Settings & Backup (إعدادات البرنامج والنسخ الاحتياطي)",
                Color.FromArgb(52, 73, 94), 517, "NitineSettings.exe");

            Panel pnlAbout = new Panel();
            pnlAbout.BackColor = Color.White;
            pnlAbout.BorderStyle = BorderStyle.FixedSingle;
            pnlAbout.Location = new Point(25, 570);
            pnlAbout.Size = new Size(495, 42);

            Label lblDev = new Label();
            lblDev.Text = "NITINE PRO OMEGA SUITE v16 | Windows 7 Edition";
            lblDev.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblDev.ForeColor = Color.FromArgb(44, 62, 80);
            lblDev.Location = new Point(12, 12);
            lblDev.Size = new Size(375, 20);

            Button btnRate = new Button();
            btnRate.Text = "About & Info";
            btnRate.BackColor = Color.Gold;
            btnRate.ForeColor = Color.Black;
            btnRate.FlatStyle = FlatStyle.Flat;
            btnRate.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnRate.Location = new Point(397, 7);
            btnRate.Size = new Size(88, 26);
            btnRate.Click += new EventHandler(BtnRate_Click);

            pnlAbout.Controls.Add(lblDev);
            pnlAbout.Controls.Add(btnRate);

            lblStatus = new Label();
            lblStatus.Text = "Ready: All 10 modules integrated (v16). Administrator Active.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 0, 0);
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
            this.Controls.Add(pnlAbout);
            this.Controls.Add(lblStatus);
        }
        private void BtnRate_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "NITINE PRO OMEGA SUITE v16 (10-in-1 Edition)\n\n" +
                "Complete Windows 7 Optimization, Uninstaller & Red-Shield Security Suite.\n" +
                "- Core System Protection Rules (rules.xml)\n" +
                "- Safe Registry, Service & Process Management\n" +
                "- USB Shortcut Virus Guard & Task Scheduler Control\n\n" +
                "Built on .NET Framework 3.5 for Maximum Speed & Compatibility.",
                "About NITINE PRO SUITE v16",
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
            btn.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btn.Size = new Size(495, 40);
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
                lblStatus.Text = "Launched: " + Path.GetFileName(fullPath);
            }
            else
            {
                MessageBox.Show(
                    exeName + " was not found in this folder.",
                    "Module Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }

    static class HubProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineHubForm());
        }
    }
}
