using System;
using System.Collections.Generic;
using System.Drawing;
using System.ServiceProcess;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineModesAddon
    {
        private Form _mainForm;
        private Button btnNormal;
        private Button btnGame;
        private Button btnSleep;
        private Button btnWatch;

        public static void AttachTo(Form targetForm)
        {
            new NitineModesAddon(targetForm);
        }

        private NitineModesAddon(Form targetForm)
        {
            _mainForm = targetForm;
            BuildModeBar();
        }

        private void BuildModeBar()
        {
            // شريط علوي مدمج للأوضاع الأربعة في المساحة الفارغة يسار مربع البحث
            Panel modePanel = new Panel();
            modePanel.Size = new Size(440, 32);
            modePanel.Location = new Point(20, 92);
            modePanel.BackColor = Color.Transparent;

            btnNormal = CreateModeButton("Normal Mode", Color.SeaGreen, 0);
            btnGame   = CreateModeButton("Game Mode", Color.Crimson, 110);
            btnSleep  = CreateModeButton("Sleep Mode", Color.SteelBlue, 220);
            btnWatch  = CreateModeButton("Watch Mode", Color.DarkOrange, 330);

            btnNormal.Click += delegate { SwitchMode("Normal Mode", false, false, false, false); };
            btnGame.Click   += delegate { SwitchMode("Game Mode", true, true, true, true); };
            btnSleep.Click  += delegate { SwitchMode("Sleep Mode", true, false, true, true); };
            btnWatch.Click  += delegate { SwitchMode("Watch Mode", true, false, true, false); };

            modePanel.Controls.Add(btnNormal);
            modePanel.Controls.Add(btnGame);
            modePanel.Controls.Add(btnSleep);
            modePanel.Controls.Add(btnWatch);

            _mainForm.Controls.Add(modePanel);
            modePanel.BringToFront();
        }

        private Button CreateModeButton(string text, Color bgColor, int xPos)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            btn.Size = new Size(105, 28);
            btn.Location = new Point(xPos, 2);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void SwitchMode(string modeName, bool stopUpdate, bool stopDefender, bool stopSearch, bool stopSysMain)
        {
            int changed = 0;

            // التحكم الآمن في الخدمات دون المساس بالخدمات الحمراء الحساسة
            if (ApplyServiceState("wuauserv", !stopUpdate)) changed++;      // Windows Update
            if (ApplyServiceState("WinDefend", !stopDefender)) changed++;   // Windows Defender
            if (ApplyServiceState("WSearch", !stopSearch)) changed++;       // Windows Search
            if (ApplyServiceState("SysMain", !stopSysMain)) changed++;      // Superfetch

            MessageBox.Show(
                "Mode Switched To: " + modeName + "\n" +
                "Services Adjusted: " + changed + "\n\n" +
                "(All critical RED system services remain locked & protected)",
                "NITINE PRO - Mode Controller",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private bool ApplyServiceState(string serviceName, bool shouldRun)
        {
            try
            {
                using (ServiceController sc = new ServiceController(serviceName))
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
            catch
            {
            }
            return false;
        }
    }
}
