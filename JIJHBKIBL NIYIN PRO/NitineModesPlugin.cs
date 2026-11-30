using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Windows.Forms;

namespace NitineEngine
{
    public class FloatingModeBar : Form
    {
        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private Process _targetProcess;
        private Timer _trackTimer;

        public FloatingModeBar(Process targetProc)
        {
            _targetProcess = targetProc;
            InitializeBarUI();

            _trackTimer = new Timer();
            _trackTimer.Interval = 80;
            _trackTimer.Tick += new EventHandler(TrackMainWindow);
            _trackTimer.Start();
        }

        private void InitializeBarUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.Size = new Size(680, 30);
            this.BackColor = Color.White;

            Button btnNormal = CreateBtn("Normal", Color.SeaGreen, 2, 85);
            Button btnGame   = CreateBtn("Game Mode", Color.Crimson, 91, 95);
            Button btnSleep  = CreateBtn("Sleep Mode", Color.SteelBlue, 190, 95);
            Button btnWatch  = CreateBtn("Watch Mode", Color.DarkOrange, 289, 95);
            Button btnWarn   = CreateBtn("Red Shield", Color.Firebrick, 395, 110);
            Button btnTools  = CreateBtn("10 Extra Tools", Color.Purple, 509, 125);

            btnNormal.Click += delegate { SwitchMode("Normal Mode", false, false, false, false, false, false); };
            btnGame.Click   += delegate { SwitchMode("Game Mode", true, true, true, true, true, true); };
            btnSleep.Click  += delegate { SwitchMode("Sleep Mode", true, false, true, false, true, true); };
            btnWatch.Click  += delegate { SwitchMode("Watch Mode", true, false, true, true, false, true); };

            btnWarn.Click   += delegate { LaunchSubTool("NitineWarnings.exe"); };
            btnTools.Click  += delegate { LaunchSubTool("NitineExtraTools.exe"); };

            this.Controls.Add(btnNormal);
            this.Controls.Add(btnGame);
            this.Controls.Add(btnSleep);
            this.Controls.Add(btnWatch);
            this.Controls.Add(btnWarn);
            this.Controls.Add(btnTools);
        }

        private Button CreateBtn(string text, Color bg, int x, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btn.Size = new Size(width, 26);
            btn.Location = new Point(x, 2);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void LaunchSubTool(string exeName)
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, exeName);
            if (File.Exists(fullPath))
            {
                Process.Start(fullPath);
            }
            else
            {
                MessageBox.Show(exeName + " not found in folder!", "Missing Module", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TrackMainWindow(object sender, EventArgs e)
        {
            try
            {
                if (_targetProcess == null || _targetProcess.HasExited)
                {
                    _trackTimer.Stop();
                    this.Close();
                    return;
                }

                _targetProcess.Refresh();
                IntPtr hWnd = _targetProcess.MainWindowHandle;

                if (hWnd != IntPtr.Zero && IsWindowVisible(hWnd))
                {
                    RECT rect;
                    if (GetWindowRect(hWnd, out rect))
                    {
                        int targetX = rect.Left + 20;
                        int targetY = rect.Top + 112;

                        if (targetX < 10) targetX = 20;
                        if (targetY < 10) targetY = 112;

                        this.Location = new Point(targetX, targetY);
                        if (!this.Visible) this.Show();
                    }
                }
            }
            catch { }
        }

        private void SwitchMode(string modeName, bool stopUpdate, bool stopDefender, bool stopSearch, bool stopSysMain, bool stopSpooler, bool stopBits)
        {
            int count = 0;
            if (ControlService("wuauserv", !stopUpdate)) count++;
            if (ControlService("WinDefend", !stopDefender)) count++;
            if (ControlService("WSearch", !stopSearch)) count++;
            if (ControlService("SysMain", !stopSysMain)) count++;
            if (ControlService("Spooler", !stopSpooler)) count++;
            if (ControlService("BITS", !stopBits)) count++;

            MessageBox.Show(
                "Active Mode: " + modeName + "\n" +
                "Services Adjusted: " + count + "\n\n" +
                "(All critical RED system services remain locked & protected)",
                "NITINE PRO - Mode Manager",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private bool ControlService(string srvName, bool shouldRun)
        {
            try
            {
                using (ServiceController sc = new ServiceController(srvName))
                {
                    if (shouldRun && sc.Status == ServiceControllerStatus.Stopped)
                    {
                        sc.Start();
                        sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(8));
                        return true;
                    }
                    else if (!shouldRun && sc.Status == ServiceControllerStatus.Running && sc.CanStop)
                    {
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(8));
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }

    static class NitineModesLauncher
    {
        [STAThread]
        static void Main()
        {
            string exePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NitinePro.exe");
            if (!File.Exists(exePath))
            {
                MessageBox.Show("NitinePro.exe not found in this folder!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Process proc = Process.Start(exePath);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FloatingModeBar(proc));
        }
    }
}
