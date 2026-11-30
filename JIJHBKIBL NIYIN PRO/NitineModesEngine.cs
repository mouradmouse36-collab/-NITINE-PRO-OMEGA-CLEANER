using System;
using System.Collections.Generic;
using System.ServiceProcess;
using System.Windows.Forms;

namespace NitineEngine
{
    public enum SystemOperationMode
    {
        NormalMode,
        GameMode,
        SleepMode,
        WatchMode
    }

    public class NitineModesEngine
    {
        // قائمة الخدمات المسموح بالتحكم بها (لا تقترب أبداً من الخدمات الحمراء الحساسة)
        private List<string> _gameModeStopList;
        private List<string> _sleepModeStopList;
        private List<string> _watchModeStopList;
        private List<string> _allManagedServices;

        public NitineModesEngine()
        {
            // خدمات يتم إيقافها في وضع الألعاب (Game Mode)
            _gameModeStopList = new List<string>();
            _gameModeStopList.Add("wuauserv");     // Windows Update
            _gameModeStopList.Add("WinDefend");    // Windows Defender
            _gameModeStopList.Add("SysMain");      // Superfetch
            _gameModeStopList.Add("WSearch");      // Windows Search
            _gameModeStopList.Add("Spooler");      // Print Spooler
            _gameModeStopList.Add("BITS");         // Background Intelligent Transfer

            // خدمات يتم إيقافها في وضع السكون (Sleep Mode)
            _sleepModeStopList = new List<string>();
            _sleepModeStopList.Add("wuauserv");
            _sleepModeStopList.Add("WSearch");
            _sleepModeStopList.Add("Spooler");
            _sleepModeStopList.Add("BITS");
            _sleepModeStopList.Add("TabletInputService");

            // خدمات يتم إيقافها في وضع المشاهدة (Watch Mode) - الصوت والشبكة يبقيان يعملان
            _watchModeStopList = new List<string>();
            _watchModeStopList.Add("wuauserv");
            _watchModeStopList.Add("WSearch");
            _watchModeStopList.Add("BITS");
            _watchModeStopList.Add("SysMain");

            // تجميع كل الخدمات المدارة لإعادتها في الوضع الطبيعي
            _allManagedServices = new List<string>();
            _allManagedServices.Add("wuauserv");
            _allManagedServices.Add("WinDefend");
            _allManagedServices.Add("SysMain");
            _allManagedServices.Add("WSearch");
            _allManagedServices.Add("Spooler");
            _allManagedServices.Add("BITS");
            _allManagedServices.Add("TabletInputService");
        }

        public string ApplyMode(SystemOperationMode mode)
        {
            int affectedCount = 0;
            string modeTitle = "";

            if (mode == SystemOperationMode.NormalMode)
            {
                modeTitle = "Normal Mode";
                foreach (string srv in _allManagedServices)
                {
                    if (ControlServiceSafe(srv, true)) affectedCount++;
                }
                return modeTitle + " Active: Restored (" + affectedCount + ") background services.";
            }

            List<string> targetList = new List<string>();
            if (mode == SystemOperationMode.GameMode)
            {
                modeTitle = "Game Mode";
                targetList = _gameModeStopList;
            }
            else if (mode == SystemOperationMode.SleepMode)
            {
                modeTitle = "Sleep Mode";
                targetList = _sleepModeStopList;
            }
            else if (mode == SystemOperationMode.WatchMode)
            {
                modeTitle = "Watch / Media Mode";
                targetList = _watchModeStopList;
            }

            foreach (string srv in targetList)
            {
                if (ControlServiceSafe(srv, false)) affectedCount++;
            }

            return modeTitle + " Active: Safely stopped (" + affectedCount + ") heavy services. Critical red services remain protected.";
        }

        private bool ControlServiceSafe(string serviceName, bool startService)
        {
            try
            {
                using (ServiceController sc = new ServiceController(serviceName))
                {
                    if (startService)
                    {
                        if (sc.Status == ServiceControllerStatus.Stopped)
                        {
                            sc.Start();
                            sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                            return true;
                        }
                    }
                    else
                    {
                        if (sc.Status == ServiceControllerStatus.Running && sc.CanStop)
                        {
                            sc.Stop();
                            sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                            return true;
                        }
                    }
                }
            }
            catch
            {
                // تجاهل الخدمات غير الموجودة في نسخة ويندوز 7 بصمت
            }
            return false;
        }
    }
}
