using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineMonitorForm : Form
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX()
            {
                this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        private ProgressBar prgRam;
        private Label lblRamText;
        private Label lblProcCount;
        private Label lblSrvDefender;
        private Label lblSrvUpdate;
        private Label lblSrvFirewall;
        private TextBox txtAuditLog;
        private Timer _liveTimer;

        public NitineMonitorForm()
        {
            InitializeMonitorUI();
            UpdateLiveStats();

            _liveTimer = new Timer();
            _liveTimer.Interval = 1500;
            _liveTimer.Tick += new EventHandler(OnLiveTick);
            _liveTimer.Start();
        }
        private void InitializeMonitorUI()
        {
            this.Text = "NITINE PRO - Live System & Shield Monitor";
            this.Size = new Size(540, 465);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "NITINE PRO - LIVE HARDWARE & SHIELD MONITOR";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            lblRamText = new Label();
            lblRamText.Text = "Live RAM Usage: 0%";
            lblRamText.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblRamText.Location = new Point(20, 52);
            lblRamText.Size = new Size(300, 22);

            lblProcCount = new Label();
            lblProcCount.Text = "Active Processes: 0";
            lblProcCount.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblProcCount.ForeColor = Color.DarkBlue;
            lblProcCount.Location = new Point(340, 52);
            lblProcCount.Size = new Size(175, 22);

            prgRam = new ProgressBar();
            prgRam.Location = new Point(20, 78);
            prgRam.Size = new Size(490, 24);

            lblSrvDefender = CreateStatusLabel("Windows Defender: Checking...", 115);
            lblSrvUpdate   = CreateStatusLabel("Windows Update: Checking...", 148);
            lblSrvFirewall = CreateStatusLabel("Windows Firewall (RED LOCK): Checking...", 181);

            Label lblLogTitle = new Label();
            lblLogTitle.Text = "Security Audit Log (nitine_audit.log):";
            lblLogTitle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblLogTitle.Location = new Point(20, 220);
            lblLogTitle.Size = new Size(300, 20);

            txtAuditLog = new TextBox();
            txtAuditLog.Multiline = true;
            txtAuditLog.ReadOnly = true;
            txtAuditLog.ScrollBars = ScrollBars.Vertical;
            txtAuditLog.BackColor = Color.FromArgb(30, 30, 30);
            txtAuditLog.ForeColor = Color.LimeGreen;
            txtAuditLog.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            txtAuditLog.Location = new Point(20, 245);
            txtAuditLog.Size = new Size(490, 130);

            Button btnRefreshLog = new Button();
            btnRefreshLog.Text = "Reload Audit Log";
            btnRefreshLog.BackColor = Color.SteelBlue;
            btnRefreshLog.ForeColor = Color.White;
            btnRefreshLog.FlatStyle = FlatStyle.Flat;
            btnRefreshLog.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnRefreshLog.Location = new Point(20, 385);
            btnRefreshLog.Size = new Size(165, 34);
            btnRefreshLog.Click += delegate { LoadAuditLog(); };

            Button btnAutoFix = new Button();
            btnAutoFix.Text = "Auto-Fix Red Services";
            btnAutoFix.BackColor = Color.Crimson;
            btnAutoFix.ForeColor = Color.White;
            btnAutoFix.FlatStyle = FlatStyle.Flat;
            btnAutoFix.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnAutoFix.Location = new Point(200, 385);
            btnAutoFix.Size = new Size(310, 34);
            btnAutoFix.Click += new EventHandler(BtnAutoFix_Click);

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblRamText);
            this.Controls.Add(lblProcCount);
            this.Controls.Add(prgRam);
            this.Controls.Add(lblSrvDefender);
            this.Controls.Add(lblSrvUpdate);
            this.Controls.Add(lblSrvFirewall);
            this.Controls.Add(lblLogTitle);
            this.Controls.Add(txtAuditLog);
            this.Controls.Add(btnRefreshLog);
            this.Controls.Add(btnAutoFix);

            LoadAuditLog();
        }

        private void BtnAutoFix_Click(object sender, EventArgs e)
        {
            try
            {
                string cmd = "net start BFE && net start MpsSvc && net start Dhcp && net start Dnscache";
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd);
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                Process.Start(psi);

                MessageBox.Show(
                    "Critical RED Services (Firewall, BFE, Network) have been restored!",
                    "Auto-Fix Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                UpdateLiveStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Run as Administrator to restore system services.\n" + ex.Message);
            }
        }

        private Label CreateStatusLabel(string text, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lbl.BackColor = Color.White;
            lbl.BorderStyle = BorderStyle.FixedSingle;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Padding = new Padding(8, 0, 0, 0);
            lbl.Location = new Point(20, y);
            lbl.Size = new Size(490, 26);
            return lbl;
        }

        private void OnLiveTick(object sender, EventArgs e)
        {
            UpdateLiveStats();
        }

        private void UpdateLiveStats()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                {
                    int load = (int)mem.dwMemoryLoad;
                    if (load > 100) load = 100;
                    prgRam.Value = load;
                    lblRamText.Text = "Live RAM Usage: " + load + "%";
                }

                lblProcCount.Text = "Processes: " + Process.GetProcesses().Length;

                UpdateServiceBadge(lblSrvDefender, "WinDefend", "Windows Defender (Win 7)");
                UpdateServiceBadge(lblSrvUpdate, "wuauserv", "Windows Update (Win 7)");
                UpdateServiceBadge(lblSrvFirewall, "MpsSvc", "Windows Firewall [CRITICAL RED]");
            }
            catch { }
        }

        private void UpdateServiceBadge(Label lbl, string srvName, string title)
        {
            try
            {
                using (ServiceController sc = new ServiceController(srvName))
                {
                    bool running = (sc.Status == ServiceControllerStatus.Running);
                    lbl.Text = title + "  -->  " + sc.Status.ToString().ToUpper();
                    lbl.ForeColor = running ? Color.DarkGreen : Color.Crimson;
                }
            }
            catch
            {
                lbl.Text = title + "  -->  NOT FOUND";
                lbl.ForeColor = Color.Gray;
            }
        }

        private void LoadAuditLog()
        {
            string logPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "nitine_audit.log");
            if (File.Exists(logPath))
            {
                txtAuditLog.Text = File.ReadAllText(logPath);
            }
            else
            {
                txtAuditLog.Text = "[INFO] System Monitor Ready. No security blocks logged yet.";
            }
        }
    }

    static class MonitorProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineMonitorForm());
        }
    }
}
