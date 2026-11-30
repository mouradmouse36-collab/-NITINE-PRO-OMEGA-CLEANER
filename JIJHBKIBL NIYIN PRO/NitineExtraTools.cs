using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineExtraToolsForm : Form
    {
        [DllImport("psapi.dll")]
        private static extern bool EmptyWorkingSet(IntPtr hProcess);

        private Label lblHeader;
        private Label lblStatus;
        private TabControl tabTools;

        public NitineExtraToolsForm()
        {
            InitializeToolsUI();
        }

        private void InitializeToolsUI()
        {
            this.Text = "NITINE PRO - Ultimate System Toolbox (10-in-1 Win 7 Edition)";
            this.Size = new Size(560, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            // الشريط العلوي
            lblHeader = new Label();
            lblHeader.Text = "NITINE PRO - ULTIMATE OPTIMIZATION & REPAIR SUITE";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            // التبويبات
            tabTools = new TabControl();
            tabTools.Location = new Point(15, 50);
            tabTools.Size = new Size(515, 325);
            tabTools.Font = new Font("Tahoma", 9F, FontStyle.Bold);

            TabPage tabPerf = new TabPage("1. Performance & Network (5 Tools)");
            tabPerf.BackColor = Color.White;

            TabPage tabClean = new TabPage("2. Deep Clean & Repair (5 Tools)");
            tabClean.BackColor = Color.White;

            // --- أدوات التبويب الأول ---
            Button btn1 = CreateToolButton("1. Smart RAM Boost (تفريغ الرام الفوري)", Color.SeaGreen, 15);
            btn1.Click += new EventHandler(BtnRamBoost_Click);

            Button btn2 = CreateToolButton("2. High Performance Power Plan (تفعيل الطاقة القصوى)", Color.DarkGreen, 68);
            btn2.Click += new EventHandler(BtnHighPerfPower_Click);

            Button btn3 = CreateToolButton("3. Flush DNS & Reset Network (تسريع الإنترنت)", Color.SteelBlue, 121);
            btn3.Click += new EventHandler(BtnFlushDns_Click);

            Button btn4 = CreateToolButton("4. Toggle Win 7 Aero Effects (إيقاف/تشغيل الشفافية)", Color.Teal, 174);
            btn4.Click += new EventHandler(BtnToggleAero_Click);

            Button btn5 = CreateToolButton("5. Restart Windows Explorer (إنعاش سطح المكتب)", Color.SlateBlue, 227);
            btn5.Click += new EventHandler(BtnKillExplorer_Click);

            tabPerf.Controls.Add(btn1);
            tabPerf.Controls.Add(btn2);
            tabPerf.Controls.Add(btn3);
            tabPerf.Controls.Add(btn4);
            tabPerf.Controls.Add(btn5);

            // --- أدوات التبويب الثاني ---
            Button btn6 = CreateToolButton("6. Clean Windows Update Cache (حذف مخلفات التحديثات)", Color.DarkOrange, 15);
            btn6.Click += new EventHandler(BtnCleanWinUpdate_Click);

            Button btn7 = CreateToolButton("7. Deep Clean Temp & Prefetch (تنظيف الملفات المؤقتة)", Color.Chocolate, 68);
            btn7.Click += new EventHandler(BtnCleanTempPrefetch_Click);

            Button btn8 = CreateToolButton("8. Clear Windows Event Logs (مسح سجلات النظام القديمة)", Color.DimGray, 121);
            btn8.Click += new EventHandler(BtnClearLogs_Click);

            Button btn9 = CreateToolButton("9. Repair System Files - SFC (إصلاح ملفات الويندوز)", Color.Navy, 174);
            btn9.Click += new EventHandler(BtnSfcScan_Click);

            Button btn10 = CreateToolButton("10. Open Red Warnings Shield (فتح درع التحذيرات الحمراء)", Color.Crimson, 227);
            btn10.Click += new EventHandler(BtnOpenWarnings_Click);

            tabClean.Controls.Add(btn6);
            tabClean.Controls.Add(btn7);
            tabClean.Controls.Add(btn8);
            tabClean.Controls.Add(btn9);
            tabClean.Controls.Add(btn10);

            tabTools.TabPages.Add(tabPerf);
            tabTools.TabPages.Add(tabClean);

            // شريط الحالة السفلي
            lblStatus = new Label();
            lblStatus.Text = "Ready: Choose a category tab and click any tool.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(tabTools);
            this.Controls.Add(lblStatus);
        }

        private Button CreateToolButton(string text, Color bg, int yPos)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btn.Size = new Size(475, 42);
            btn.Location = new Point(15, yPos);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void BtnRamBoost_Click(object sender, EventArgs e)
        {
            int cleaned = 0;
            foreach (Process proc in Process.GetProcesses())
            {
                try { EmptyWorkingSet(proc.Handle); cleaned++; } catch { }
            }
            lblStatus.Text = "RAM Boost Completed: Optimized (" + cleaned + ") processes.";
            MessageBox.Show("Smart RAM Boost finished!\nOptimized processes: " + cleaned, "RAM Boost", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHighPerfPower_Click(object sender, EventArgs e)
        {
            RunHiddenCmd("powercfg -setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
            lblStatus.Text = "Power Plan switched to High Performance.";
            MessageBox.Show("Windows High Performance Power Plan activated!", "Power Optimizer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnFlushDns_Click(object sender, EventArgs e)
        {
            RunHiddenCmd("ipconfig /flushdns && netsh winsock reset catalog");
            lblStatus.Text = "DNS Cache Flushed & Winsock Catalog Reset.";
            MessageBox.Show("Network DNS & Winsock successfully reset!", "Network Optimizer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnToggleAero_Click(object sender, EventArgs e)
        {
            RunHiddenCmd("net stop uxsms || net start uxsms");
            lblStatus.Text = "Toggled Windows 7 Aero Visual Effects (uxsms).";
            MessageBox.Show("Windows 7 Aero transparency service toggled!", "Visual Performance", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnKillExplorer_Click(object sender, EventArgs e)
        {
            RunHiddenCmd("taskkill /f /im explorer.exe && start explorer.exe");
            lblStatus.Text = "Windows Explorer restarted cleanly.";
        }

        private void BtnCleanWinUpdate_Click(object sender, EventArgs e)
        {
            int deleted = DeleteFilesInFolder(@"C:\Windows\SoftwareDistribution\Download");
            lblStatus.Text = "Update Cache Cleaned: Removed (" + deleted + ") files.";
            MessageBox.Show("Windows Update temporary files removed: " + deleted, "Update Cleaner", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCleanTempPrefetch_Click(object sender, EventArgs e)
        {
            int c1 = DeleteFilesInFolder(Path.GetTempPath());
            int c2 = DeleteFilesInFolder(@"C:\Windows\Temp");
            int c3 = DeleteFilesInFolder(@"C:\Windows\Prefetch");
            int total = c1 + c2 + c3;
            lblStatus.Text = "Deep Clean Completed: Removed (" + total + ") temp/prefetch files.";
            MessageBox.Show("Deep Clean finished!\nTotal temporary files removed: " + total, "Deep Cleaner", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClearLogs_Click(object sender, EventArgs e)
        {
            RunHiddenCmd("wevtutil cl Application && wevtutil cl System");
            lblStatus.Text = "Application & System Event Logs cleared.";
            MessageBox.Show("Windows Event Logs cleared successfully!", "Log Cleaner", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSfcScan_Click(object sender, EventArgs e)
        {
            Process.Start("cmd.exe", "/k sfc /scannow");
            lblStatus.Text = "Started System File Checker (sfc /scannow).";
        }

        private void BtnOpenWarnings_Click(object sender, EventArgs e)
        {
            string warnExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NitineWarnings.exe");
            if (File.Exists(warnExe))
            {
                Process.Start(warnExe);
                lblStatus.Text = "Launched Red Warnings Protection Shield.";
            }
            else
            {
                MessageBox.Show("NitineWarnings.exe was not found in this folder.", "File Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int DeleteFilesInFolder(string folderPath)
        {
            int count = 0;
            if (!Directory.Exists(folderPath)) return 0;
            foreach (string file in Directory.GetFiles(folderPath))
            {
try { File.Delete(file); count++; } catch { }
}
return count;
}
private void RunHiddenCmd(string command)
{
try
{
ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + command);
psi.WindowStyle = ProcessWindowStyle.Hidden;
psi.CreateNoWindow = true;
Process.Start(psi);
}
catch { }
}
}
static class ExtraToolsProgram
{
[STAThread]
static void Main()
{
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new NitineExtraToolsForm());
}
}
}


