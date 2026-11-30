using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;
using NitineEngine;

namespace NitineProApp
{
    public class AppRecord
    {
        public string Name { get; set; }
        public string Publisher { get; set; }
        public string UninstallString { get; set; }
        public string SubKey { get; set; }
        public RegistryKey Hive { get; set; }
        public string BasePath { get; set; }
        public bool IsProtected { get; set; }
    }

    public class MainWindow : Form
    {
        private string iniFile = Path.Combine(Application.StartupPath, "config.ini");
        private string backupIniFile = Path.Combine(Application.StartupPath, "backup.ini");
        private string xmlFile = Path.Combine(Application.StartupPath, "rules.xml");

        private FlowLayoutPanel topNavBar;
        private Panel contentArea;
        private Panel bottomStatusBar;
        private Label lblLiveRam;
        private Timer liveMonitorTimer;

        private Panel pnlUninstall, pnlClean, pnlStartup, pnlProcesses, pnlServices, pnlLargeFiles, pnlDefrag, pnlTweaks;
        private List<Button> navButtons = new List<Button>();

        private TextBox txtSearch, txtCleanLog, txtScanFolder, txtDefragLog, txtFileToDelete;
        private ListView lvPrograms, lvStartup, lvProcesses, lvServices, lvLargeFiles, lvDrivesDefrag;
        private ProgressBar pbClean;
        private CheckBox chkEmptyTrash;
        private List<AppRecord> appsList = new List<AppRecord>();

        public MainWindow()
        {
            SetupMainWindow();
            BuildTopNavigation();
            BuildBottomStatusBar();

            pnlUninstall  = BuildUninstallerTab();
            pnlClean      = BuildCleanerTab();
            pnlStartup    = BuildStartupTab();
            pnlProcesses  = BuildProcessesTab();
            pnlServices   = BuildServicesTab();
            pnlLargeFiles = BuildLargeFilesTab();
            pnlDefrag     = BuildDefragTrimTab();
            pnlTweaks     = BuildTweaksTab();

            contentArea.Controls.Add(pnlUninstall);
            contentArea.Controls.Add(pnlClean);
            contentArea.Controls.Add(pnlStartup);
            contentArea.Controls.Add(pnlProcesses);
            contentArea.Controls.Add(pnlServices);
            contentArea.Controls.Add(pnlLargeFiles);
            contentArea.Controls.Add(pnlDefrag);
            contentArea.Controls.Add(pnlTweaks);

            ShowTab(0, pnlUninstall);
            LoadApps();
            StartLiveMonitor();
        }

        private void SetupMainWindow()
        {
            string title = IniHelper.ReadValue(iniFile, "General", "AppName", "NITINE PRO SUITE");
            string ver = IniHelper.ReadValue(iniFile, "General", "Version", "8.0.0");

            this.Text = title + " v" + ver;
            this.Size = new Size(1100, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Tahoma", 9.5F);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            contentArea = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
            this.Controls.Add(contentArea);
        }

        private void BuildTopNavigation()
        {
            string theme = IniHelper.ReadValue(iniFile, "General", "ThemeColor", "DarkBlue");
            Color barColor = (theme == "DarkBlue") ? Color.FromArgb(20, 32, 46) : Color.FromArgb(35, 35, 40);

            topNavBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = barColor,
                Padding = new Padding(10, 8, 10, 5),
                WrapContents = false
            };
            this.Controls.Add(topNavBar);

            AddNavButton("1. حذف البرامج",     (s, e) => ShowTab(0, pnlUninstall));
            AddNavButton("2. تنظيف النظام",    (s, e) => ShowTab(1, pnlClean));
            AddNavButton("3. برامج الإقلاع",   (s, e) => { LoadStartupList(); ShowTab(2, pnlStartup); });
            AddNavButton("4. العمليات (RAM)",  (s, e) => { LoadProcessList(); ShowTab(3, pnlProcesses); });
            AddNavButton("5. خدمات الويندوز",  (s, e) => { LoadServicesList(); ShowTab(4, pnlServices); });
            AddNavButton("6. الملفات الكبيرة", (s, e) => ShowTab(5, pnlLargeFiles));
            AddNavButton("7. Defrag & TRIM",   (s, e) => { LoadDrivesDefrag(); ShowTab(6, pnlDefrag); });
            AddNavButton("8. التسريع والأدوات", (s, e) => ShowTab(7, pnlTweaks));
        }

        private void AddNavButton(string text, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(128, 38),
                Margin = new Padding(3, 0, 3, 0),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            navButtons.Add(btn);
            topNavBar.Controls.Add(btn);
        }

        private void ShowTab(int tabIndex, Panel targetPanel)
        {
            for (int i = 0; i < navButtons.Count; i++)
            {
                navButtons[i].BackColor = (i == tabIndex)
                    ? Color.FromArgb(41, 128, 185)
                    : Color.FromArgb(44, 62, 80);
            }
            targetPanel.BringToFront();
        }

        private void BuildBottomStatusBar()
        {
            bottomStatusBar = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = Color.FromArgb(220, 228, 236) };
            this.Controls.Add(bottomStatusBar);

            lblLiveRam = new Label
            {
                Text = "جاري فحص حالة الذاكرة والنظام...",
                Location = new Point(15, 6),
                AutoSize = true,
                ForeColor = Color.FromArgb(30, 45, 60),
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold)
            };
            bottomStatusBar.Controls.Add(lblLiveRam);
        }

        private void StartLiveMonitor()
        {
            liveMonitorTimer = new Timer { Interval = 2000 };
            liveMonitorTimer.Tick += (s, e) =>
            {
                uint ram = SystemOptimizer.GetMemoryLoadPercent();
                int procs = Process.GetProcesses().Length;
                lblLiveRam.Text = "استهلاك الرام الحي (RAM): " + ram + "%   |   العمليات النشطة: " + procs + "   |   اسم الجهاز: " + Environment.MachineName;
            };
            liveMonitorTimer.Start();
        }

        private Panel BuildUninstallerTab()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };

            pnl.Controls.Add(new Label { Text = "بحث عن برنامج:", Location = new Point(20, 20), AutoSize = true });
            txtSearch = new TextBox { Location = new Point(125, 17), Size = new Size(340, 25) };
            txtSearch.TextChanged += (s, e) => PopulateList(txtSearch.Text);
            pnl.Controls.Add(txtSearch);

            lvPrograms = CreateStyledListView(20, 55, 1040, 405);
            lvPrograms.Columns.Add("اسم البرنامج", 500);
            lvPrograms.Columns.Add("الشركة الناشرة", 310);
            lvPrograms.Columns.Add("حالة الحماية (XML)", 190);
            pnl.Controls.Add(lvPrograms);

            Button btnForceDel = CreateActionButton("حذف قسري من الجذور (Revo Mode)", 20, 472, 260, Color.FromArgb(192, 57, 43));
            btnForceDel.Click += BtnForceDel_Click;
            pnl.Controls.Add(btnForceDel);

            Button btnRefresh = CreateActionButton("تحديث القائمة", 910, 472, 150, Color.FromArgb(39, 174, 96));
            btnRefresh.Click += (s, e) => LoadApps();
            pnl.Controls.Add(btnRefresh);

            return pnl;
        }

        private Panel BuildCleanerTab()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };

            chkEmptyTrash = new CheckBox
            {
                Text = "إفراغ سلة المحذوفات (Recycle Bin) أثناء التنظيف",
                Location = new Point(20, 20),
                AutoSize = true,
                Checked = true
            };
            pnl.Controls.Add(chkEmptyTrash);

            Button btnRun = CreateActionButton("بدء التنظيف العميق الآن", 20, 55, 240, Color.FromArgb(39, 174, 96));
            btnRun.Click += BtnCleanRun_Click;
            pnl.Controls.Add(btnRun);

            pbClean = new ProgressBar { Location = new Point(275, 60), Size = new Size(785, 32) };
            pnl.Controls.Add(pbClean);

            txtCleanLog = new TextBox
            {
                Location = new Point(20, 115),
                Size = new Size(1040, 395),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                BackColor = Color.White
            };
            pnl.Controls.Add(txtCleanLog);

            return pnl;
        }

        private Panel BuildStartupTab()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };

            lvStartup = CreateStyledListView(20, 20, 1040, 440);
            lvStartup.Columns.Add("اسم البرنامج / الخدمة", 280);
            lvStartup.Columns.Add("مسار التشغيل", 530);
            lvStartup.Columns.Add("موقع التسجيل", 200);
            pnl.Controls.Add(lvStartup);

            Button btnDisable = CreateActionButton("إيقاف من الإقلاع (مع نسخ احتياطي INI)", 20, 472, 280, Color.FromArgb(211, 84, 0));
            btnDisable.Click += BtnDisableStartup_Click;
            pnl.Controls.Add(btnDisable);

            return pnl;
        }

private Panel BuildProcessesTab()
{
Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
lvProcesses = CreateStyledListView(20, 20, 1040, 440);
lvProcesses.Columns.Add("اسم العملية (Process Name)", 500);
lvProcesses.Columns.Add("رقم المعرف (PID)", 220);
lvProcesses.Columns.Add("استهلاك الذاكرة (RAM MB)", 260);
pnl.Controls.Add(lvProcesses);
Button btnKill = CreateActionButton("إنهاء العملية بالقوة (Kill Process)", 20, 472, 260, Color.FromArgb(192, 57, 43));
btnKill.Click += BtnKillProc_Click;
pnl.Controls.Add(btnKill);
Button btnRef = CreateActionButton("تحديث العمليات", 910, 472, 150, Color.FromArgb(41, 128, 185));
btnRef.Click += (s, e) => LoadProcessList();
pnl.Controls.Add(btnRef);
return pnl;
}
private Panel BuildServicesTab()
{
Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
lvServices = CreateStyledListView(20, 20, 1040, 440);
lvServices.Columns.Add("الوصف (Display Name)", 520);
lvServices.Columns.Add("اسم الخدمة (Service Name)", 270);
lvServices.Columns.Add("الحالة الحالية", 210);
pnl.Controls.Add(lvServices);
Button btnStart = CreateActionButton("تشغيل الخدمة (Start)", 20, 472, 200, Color.FromArgb(39, 174, 96));
btnStart.Click += (s, e) => ToggleSelectedService(true);
pnl.Controls.Add(btnStart);
Button btnStop = CreateActionButton("إيقاف الخدمة (Stop)", 235, 472, 200, Color.FromArgb(192, 57, 43));
btnStop.Click += (s, e) => ToggleSelectedService(false);
pnl.Controls.Add(btnStop);
return pnl;
}
private Panel BuildLargeFilesTab()
{
Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
txtScanFolder = new TextBox
{
Location = new Point(20, 20),
Size = new Size(700, 28),
Text = Environment.GetEnvironmentVariable("USERPROFILE")

};
pnl.Controls.Add(txtScanFolder);
Button btnBrowse = new Button { Text = "تغيير المجلد...", Location = new Point(735, 18), Size = new Size(130, 30) };
btnBrowse.Click += (s, e) =>
{
FolderBrowserDialog fbd = new FolderBrowserDialog();
if (fbd.ShowDialog() == DialogResult.OK) txtScanFolder.Text = fbd.SelectedPath;
};
pnl.Controls.Add(btnBrowse);
Button btnScan = CreateActionButton("فحص الملفات الكبيرة", 880, 16, 180, Color.FromArgb(41, 128, 185));
btnScan.Height = 34;
btnScan.Click += BtnScanLarge_Click;
pnl.Controls.Add(btnScan);
lvLargeFiles = CreateStyledListView(20, 60, 1040, 400);
lvLargeFiles.Columns.Add("اسم الملف", 300);
lvLargeFiles.Columns.Add("المسار الكامل", 560);
lvLargeFiles.Columns.Add("الحجم (MB)", 150);
pnl.Controls.Add(lvLargeFiles);
Button btnDel = CreateActionButton("حذف الملف المحدد نهائياً", 20, 472, 230, Color.FromArgb(192, 57, 43));
btnDel.Click += (s, e) =>
{
if (lvLargeFiles.SelectedItems.Count == 0 || lvLargeFiles.FocusedItem == null) return;
LargeFileItem lf = (LargeFileItem)lvLargeFiles.FocusedItem.Tag;
if (MessageBox.Show("حذف الملف نهائياً؟\n" + lf.FullPath, "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
{
try { File.Delete(lf.FullPath); lvLargeFiles.FocusedItem.Remove(); }
catch (Exception ex) { MessageBox.Show("تعذر الحذف: " + ex.Message); }
}
};
pnl.Controls.Add(btnDel);
return pnl;
}
private Panel BuildDefragTrimTab()
{
Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
pnl.Controls.Add(new Label
{
Text = "حدد القرص الصلب لتنفيذ التحليل، إلغاء التجزئة (HDD Defrag)، أو تحسين الأداء (SSD TRIM):",
Location = new Point(20, 18),
AutoSize = true,
Font = new Font("Tahoma", 9.5F, FontStyle.Bold)
});
lvDrivesDefrag = CreateStyledListView(20, 48, 1040, 160);
lvDrivesDefrag.Columns.Add("حرف القرص", 140);
lvDrivesDefrag.Columns.Add("اسم القرص (Label)", 260);
lvDrivesDefrag.Columns.Add("نظام الملفات", 180);
lvDrivesDefrag.Columns.Add("المساحة الكلية (GB)", 220);
lvDrivesDefrag.Columns.Add("المساحة الفارغة (GB)", 210);
pnl.Controls.Add(lvDrivesDefrag);
Button btnAnalyze = CreateActionButton("تحليل التجزئة (Analyze)", 20, 222, 270, Color.FromArgb(52, 73, 94));
btnAnalyze.Click += (s, e) => ExecuteDefragTask("ANALYZE");
pnl.Controls.Add(btnAnalyze);
Button btnDefrag = CreateActionButton("إلغاء التجزئة (HDD Defrag)", 310, 222, 270, Color.FromArgb(41, 128, 185));
btnDefrag.Click += (s, e) => ExecuteDefragTask("DEFRAG");
pnl.Controls.Add(btnDefrag);
Button btnTrim = CreateActionButton("تحسين TRIM (SSD Optimize)", 600, 222, 270, Color.FromArgb(39, 174, 96));
btnTrim.Click += (s, e) => ExecuteDefragTask("TRIM");
pnl.Controls.Add(btnTrim);
txtDefragLog = new TextBox
{
Location = new Point(20, 280),
Size = new Size(1040, 230),
Multiline = true,
ScrollBars = ScrollBars.Vertical,
ReadOnly = true,
BackColor = Color.FromArgb(25, 30, 36),
ForeColor = Color.LightGreen,
Font = new Font("Consolas", 9.5F)
};
pnl.Controls.Add(txtDefragLog);
return pnl;
}
private Panel BuildTweaksTab()
{
Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
GroupBox grpSpeed = new GroupBox { Text = "تحسين الأداء والذاكرة والشبكة", Location = new Point(20, 20), Size = new Size(1040, 120) };
pnl.Controls.Add(grpSpeed);
Button btnRam = CreateActionButton("تحرير الذاكرة (Optimize RAM)", 25, 42, 300, Color.FromArgb(41, 128, 185));
btnRam.Click += (s, e) => MessageBox.Show("تم ضغط وتحرير الذاكرة لعدد (" + SystemOptimizer.OptimizeRAM() + ") عملية!", "RAM");
grpSpeed.Controls.Add(btnRam);
Button btnShutdown = CreateActionButton("تسريع إغلاق الويندوز", 370, 42, 300, Color.FromArgb(142, 68, 173));
btnShutdown.Click += (s, e) =>
{
string ms = IniHelper.ReadValue(iniFile, "Tweaks", "FastShutdownTimeout", "1500");
if (SystemOptimizer.ApplyFastShutdown(ms)) MessageBox.Show("تم تفعيل الإغلاق السريع (" + ms + "ms)!");
};
grpSpeed.Controls.Add(btnShutdown);
Button btnNet = CreateActionButton("تنظيف كاش الإنترنت (DNS)", 715, 42, 300, Color.FromArgb(22, 160, 133));
btnNet.Click += (s, e) => { SystemOptimizer.FlushNetworkCache(); MessageBox.Show("تم تنظيف كاش الشبكة!"); };
grpSpeed.Controls.Add(btnNet);
GroupBox grpTools = new GroupBox { Text = "أدوات ويندوز 7 المدمجة", Location = new Point(20, 155), Size = new Size(1040, 120) };
pnl.Controls.Add(grpTools);
grpTools.Controls.Add(CreateToolButton("محرر الريجستري (Regedit)", 25, 42, "regedit.exe"));
grpTools.Controls.Add(CreateToolButton("تكوين النظام (MSConfig)", 280, 42, "msconfig.exe"));
grpTools.Controls.Add(CreateToolButton("تنظيف القرص (CleanMgr)", 535, 42, "cleanmgr.exe"));
grpTools.Controls.Add(CreateToolButton("فحص النظام (SFC Scan)", 790, 42, "cmd.exe"));
GroupBox grpDel = new GroupBox { Text = "حذف الملفات المستعصية بالقوة", Location = new Point(20, 290), Size = new Size(1040, 145) };
pnl.Controls.Add(grpDel);
txtFileToDelete = new TextBox { Location = new Point(25, 40), Size = new Size(810, 28), ReadOnly = true };
grpDel.Controls.Add(txtFileToDelete);
Button btnBrowse = new Button { Text = "اختيار ملف...", Location = new Point(850, 38), Size = new Size(165, 30) };
btnBrowse.Click += (s, e) => { OpenFileDialog ofd = new OpenFileDialog(); if (ofd.ShowDialog() == DialogResult.OK) txtFileToDelete.Text = ofd.FileName; };
grpDel.Controls.Add(btnBrowse);
Button btnKillFile = CreateActionButton("حذف الملف نهائياً بالقوة", 25, 85, 260, Color.FromArgb(192, 57, 43));
btnKillFile.Click += (s, e) =>
{
if (string.IsNullOrEmpty(txtFileToDelete.Text) || !File.Exists(txtFileToDelete.Text)) return;
try { File.SetAttributes(txtFileToDelete.Text, FileAttributes.Normal); File.Delete(txtFileToDelete.Text); MessageBox.Show("تم الحذف!"); txtFileToDelete.Clear(); }
catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
};
grpDel.Controls.Add(btnKillFile);
return pnl;
}
private ListView CreateStyledListView(int x, int y, int w, int h)
{
return new ListView
{
Location = new Point(x, y),
Size = new Size(w, h),
View = View.Details,
FullRowSelect = true,
GridLines = true,
BackColor = Color.White
};
}
private Button CreateActionButton(string text, int x, int y, int w, Color bg)
{
return new Button
{
Text = text,
Location = new Point(x, y),
Size = new Size(w, 40),
BackColor = bg,
ForeColor = Color.White,
Font = new Font("Tahoma", 9F, FontStyle.Bold),
FlatStyle = FlatStyle.Flat,
Cursor = Cursors.Hand
};
}
private Button CreateToolButton(string title, int x, int y, string cmd)
{
Button b = CreateActionButton(title, x, y, 225, Color.FromArgb(52, 73, 94));
b.Click += (s, e) =>
{
try { if (cmd == "cmd.exe") Process.Start("cmd.exe", "/k sfc /scannow"); else Process.Start(cmd); }
catch { }
};
return b;
}
private void LoadApps()
{
appsList.Clear();

 
            List<string> protectedNames = XmlRuleLoader.GetProtectedApps(xmlFile);
			ScanHive(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", protectedNames);


            ScanHive(Registry.LocalMachine, @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall", protectedNames);
            ScanHive(Registry.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", protectedNames);
            appsList.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            PopulateList(txtSearch.Text);
        }

        private void ScanHive(RegistryKey hive, string path, List<string> protectedNames)
        {
            try
            {
                using (RegistryKey key = hive.OpenSubKey(path))
                {
                    if (key == null) return;
                    foreach (string sub in key.GetSubKeyNames())
                    {
                        using (RegistryKey sk = key.OpenSubKey(sub))
                        {
                            if (sk == null) continue;
                            object dn = sk.GetValue("DisplayName");
                            object us = sk.GetValue("UninstallString");
                            if (dn != null && us != null)
                            {
                                string name = dn.ToString().Trim();
                                bool isProt = false;
                                foreach (string p in protectedNames)
                                    if (name.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0) isProt = true;

                                appsList.Add(new AppRecord
                                {
                                    Name = name,
                                    Publisher = sk.GetValue("Publisher") != null ? sk.GetValue("Publisher").ToString() : "-",
                                    UninstallString = us.ToString(),
                                    SubKey = sub,
                                    Hive = hive,
                                    BasePath = path,
                                    IsProtected = isProt
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void PopulateList(string filter)
        {
            lvPrograms.Items.Clear();
            foreach (var app in appsList)
            {
                if (string.IsNullOrEmpty(filter) || app.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    ListViewItem item = new ListViewItem(app.Name);
                    item.SubItems.Add(app.Publisher);
                    item.SubItems.Add(app.IsProtected ? "محمي (XML)" : "قابل للإزالة");
                    if (app.IsProtected) item.ForeColor = Color.DarkRed;
                    item.Tag = app;
                    lvPrograms.Items.Add(item);
                }
            }
        }

        private void BtnForceDel_Click(object sender, EventArgs e)
        {
            if (lvPrograms.SelectedItems.Count == 0 || lvPrograms.FocusedItem == null) return;
            AppRecord app = (AppRecord)lvPrograms.FocusedItem.Tag;
            if (app.IsProtected) { MessageBox.Show("هذا البرنامج محمي في rules.xml!", "حماية", MessageBoxButtons.OK, MessageBoxIcon.Stop); return; }
            if (MessageBox.Show("حذف قسري للبرنامج: " + app.Name + "؟", "تأكيد", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try { Process p = Process.Start(new ProcessStartInfo("cmd.exe", "/c \"" + app.UninstallString + "\"")); if (p != null) p.WaitForExit(); } catch { }
            int folders = CoreCleaner.ForceRemoveLeftovers(app.Name, app.Hive, app.BasePath, app.SubKey);
            MessageBox.Show("تمت الإزالة وحذف (" + folders + ") مجلدات متبقية.");
            LoadApps();
        }

        private void BtnCleanRun_Click(object sender, EventArgs e)
        {
            txtCleanLog.Clear();
            pbClean.Value = 0;
            List<string> targets = XmlRuleLoader.GetCleanPaths(xmlFile);
            long totalFreed = 0;
            int step = targets.Count > 0 ? 80 / targets.Count : 80;

            foreach (string folder in targets)
            {
                txtCleanLog.AppendText("تنظيف: " + folder + Environment.NewLine);
                long freed = CoreCleaner.CleanFolder(folder);
                totalFreed += freed;
                txtCleanLog.AppendText(" -> المحرر: " + Math.Round(freed / 1024.0, 2) + " KB" + Environment.NewLine);
                if (pbClean.Value + step <= 80) pbClean.Value += step;
            }

            if (chkEmptyTrash.Checked) SystemOptimizer.EmptyTrash();
            pbClean.Value = 100;
            txtCleanLog.AppendText("==========================================" + Environment.NewLine);
            txtCleanLog.AppendText("اكتمل التنظيف! الإجمالي: " + Math.Round(totalFreed / (1024.0 * 1024.0), 2) + " MB" + Environment.NewLine);
        }

        private void LoadStartupList()
        {
            lvStartup.Items.Clear();
            foreach (var item in StartupManager.GetStartupPrograms())
            {
                ListViewItem lvi = new ListViewItem(item.Name);
                lvi.SubItems.Add(item.Command);
                lvi.SubItems.Add(item.Location);
                lvi.Tag = item;
                lvStartup.Items.Add(lvi);
            }
        }

        private void BtnDisableStartup_Click(object sender, EventArgs e)
        {
            if (lvStartup.SelectedItems.Count == 0 || lvStartup.FocusedItem == null) return;
            StartupItem item = (StartupItem)lvStartup.FocusedItem.Tag;
            if (MessageBox.Show("إيقاف '" + item.Name + "' من الإقلاع؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (StartupManager.DisableStartupItem(item, backupIniFile)) { MessageBox.Show("تم الإيقاف وحفظ نسخة احتياطية!"); LoadStartupList(); }
            }
        }

        private void LoadProcessList()
        {
            lvProcesses.Items.Clear();
            foreach (var p in ProcessManager.GetRunningProcesses())
            {
                ListViewItem lvi = new ListViewItem(p.Name);
                lvi.SubItems.Add(p.Id.ToString());
                lvi.SubItems.Add(p.MemoryMB + " MB");
                lvi.Tag = p;
                lvProcesses.Items.Add(lvi);
            }
        }

        private void BtnKillProc_Click(object sender, EventArgs e)
        {
            if (lvProcesses.SelectedItems.Count == 0 || lvProcesses.FocusedItem == null) return;
            ProcItem proc = (ProcItem)lvProcesses.FocusedItem.Tag;

            if (MessageBox.Show("إنهاء العملية '" + proc.Name + "' بالقوة؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (ProcessManager.KillProcessById(proc.Id)) LoadProcessList();
                else MessageBox.Show("تعذر إنهاء العملية.");
            }
        }

        private void LoadServicesList()
        {
            lvServices.Items.Clear();
            foreach (var s in ServicesManager.GetWindowsServices())
            {
                ListViewItem lvi = new ListViewItem(s.DisplayName);
                lvi.SubItems.Add(s.ServiceName);
                lvi.SubItems.Add(s.Status);
                if (s.Status.Contains("Running")) lvi.ForeColor = Color.DarkGreen;
                lvi.Tag = s;
                lvServices.Items.Add(lvi);
            }
        }

        private void ToggleSelectedService(bool start)
        {
            if (lvServices.SelectedItems.Count == 0 || lvServices.FocusedItem == null) return;
            ServiceInfoItem svc = (ServiceInfoItem)lvServices.FocusedItem.Tag;
            if (ServicesManager.ToggleService(svc.ServiceName, start)) { MessageBox.Show("تم التحديث!"); LoadServicesList(); }
            else MessageBox.Show("تأكد من تشغيل البرنامج كمسؤول.");
        }

        private void BtnScanLarge_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtScanFolder.Text)) return;
            lvLargeFiles.Items.Clear();
            int minMB = 50;
            int.TryParse(IniHelper.ReadValue(iniFile, "Tweaks", "LargeFileMinMB", "50"), out minMB);

            foreach (var f in DiskAnalyzer.FindLargeFiles(txtScanFolder.Text, minMB))
            {
                ListViewItem lvi = new ListViewItem(f.FileName);
                lvi.SubItems.Add(f.FullPath);
                lvi.SubItems.Add(f.SizeMB + " MB");
                lvi.Tag = f;
                lvLargeFiles.Items.Add(lvi);
            }
        }

        private void LoadDrivesDefrag()
        {
            lvDrivesDefrag.Items.Clear();
            foreach (var d in DefragTrimManager.GetSystemDrives())
            {
                ListViewItem lvi = new ListViewItem(d.DriveLetter);
                lvi.SubItems.Add(d.VolumeLabel);
                lvi.SubItems.Add(d.FileSystem);
                lvi.SubItems.Add(d.TotalGB + " GB");
                lvi.SubItems.Add(d.FreeGB + " GB");
                lvDrivesDefrag.Items.Add(lvi);
            }
        }

        private void ExecuteDefragTask(string mode)
        {
            if (lvDrivesDefrag.SelectedItems.Count == 0 || lvDrivesDefrag.FocusedItem == null)
            {
                MessageBox.Show("يرجى تحديد القرص من القائمة أولاً.");
                return;
            }
            string drive = lvDrivesDefrag.FocusedItem.Text;
            txtDefragLog.Text = "جاري تنفيذ [" + mode + "] على القرص " + drive + " ... يرجى الانتظار...\r\n";

            BackgroundWorker bw = new BackgroundWorker();
            bw.DoWork += (s, e) => { e.Result = DefragTrimManager.RunDiskOperation(drive, mode); };
bw.RunWorkerCompleted += (s, e) => { txtDefragLog.AppendText("\r\n" + e.Result.ToString() + "\r\n=== اكتملت العملية ==="); };
bw.RunWorkerAsync();
}
[STAThread]
static void Main()
{
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new MainWindow());
}
}
}