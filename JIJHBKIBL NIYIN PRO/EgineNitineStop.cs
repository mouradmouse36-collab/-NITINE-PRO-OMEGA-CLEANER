using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.ServiceProcess;
using System.Windows.Forms;

namespace NitineEngine
{
    public class ServiceRuleInfo
    {
        public string ServiceName;
        public string DisplayTitle;
        public string StatusText;
        public bool IsCriticalRed;
        public bool IsRecommendedGreen;
    }

    public class NitineStopGuard
    {
        private List<string> _criticalRedServices;
        private List<string> _speedupGreenServices;

        public NitineStopGuard()
        {
            InitServiceRules();
        }

        private void InitServiceRules()
        {
            // 1. خدمات نواة ويندوز 7 الحرجة فقط (ممنوع إيقافها - اللون الأحمر)
            _criticalRedServices = new List<string>();
            _criticalRedServices.Add("rpcss");
            _criticalRedServices.Add("rpceptmapper");
            _criticalRedServices.Add("dcomlaunch");
            _criticalRedServices.Add("plugplay");
            _criticalRedServices.Add("power");
            _criticalRedServices.Add("eventlog");
            _criticalRedServices.Add("mpssvc");
            _criticalRedServices.Add("bfe");
            _criticalRedServices.Add("dhcp");
            _criticalRedServices.Add("dnscache");
            _criticalRedServices.Add("nsi");
            _criticalRedServices.Add("netman");
            _criticalRedServices.Add("netprofm");
            _criticalRedServices.Add("lanmanworkstation");
            _criticalRedServices.Add("lanmanserver");
            _criticalRedServices.Add("audiosrv");
            _criticalRedServices.Add("audioendpointbuilder");
            _criticalRedServices.Add("themes");
            _criticalRedServices.Add("winmgmt");
            _criticalRedServices.Add("cryptsvc");
            _criticalRedServices.Add("samss");
            _criticalRedServices.Add("lsm");
            _criticalRedServices.Add("gpsvc");
            _criticalRedServices.Add("profsvc");
            _criticalRedServices.Add("brokerinfrastructure");
            _criticalRedServices.Add("coremessagingregistrar");

            // 2. خدمات ثقيلة وتتبع وتحديثات يسرّع إيقافها ويندوز 7 (اللون الأخضر)
            _speedupGreenServices = new List<string>();
            _speedupGreenServices.Add("windefend");
            _speedupGreenServices.Add("wuauserv");
            _speedupGreenServices.Add("diagtrack");
            _speedupGreenServices.Add("dmwappushservice");
            _speedupGreenServices.Add("wersvc");
            _speedupGreenServices.Add("remoteregistry");
            _speedupGreenServices.Add("wsearch");
            _speedupGreenServices.Add("sysmain");
            _speedupGreenServices.Add("spooler");
            _speedupGreenServices.Add("fax");
            _speedupGreenServices.Add("bits");
            _speedupGreenServices.Add("bthserv");
            _speedupGreenServices.Add("tabletinputservice");
            _speedupGreenServices.Add("mapsbroker");
            _speedupGreenServices.Add("retaildemo");
            _speedupGreenServices.Add("wmpnetworksvc");
            _speedupGreenServices.Add("iphlpsvc");
            _speedupGreenServices.Add("trkwks");
            _speedupGreenServices.Add("seclogon");
            _speedupGreenServices.Add("termservice");
            _speedupGreenServices.Add("umrdpservice");
            _speedupGreenServices.Add("sessionenv");
            _speedupGreenServices.Add("p2psvc");
            _speedupGreenServices.Add("p2pimsvc");
            _speedupGreenServices.Add("pnrpauto");
            _speedupGreenServices.Add("pnrpsvc");
        }
        public bool IsCriticalRed(string serviceName)
        {
            if (string.IsNullOrEmpty(serviceName)) return false;
            return _criticalRedServices.Contains(serviceName.Trim().ToLower());
        }

        public bool IsRecommendedSpeedup(string serviceName, string displayName)
        {
            string s = (serviceName ?? "").Trim().ToLower();
            string d = (displayName ?? "").Trim().ToLower();

            if (_criticalRedServices.Contains(s)) return false;
            if (_speedupGreenServices.Contains(s)) return true;

            if (d.Contains("defender") || d.Contains("update") ||
                d.Contains("telemetry") || d.Contains("tracking") ||
                d.Contains("google") || d.Contains("adobe") ||
                d.Contains("mozilla") || d.Contains("diagnostic"))
            {
                return true;
            }

            return false;
        }

        public List<ServiceRuleInfo> GetAllServicesCategorized()
        {
            List<ServiceRuleInfo> result = new List<ServiceRuleInfo>();
            ServiceController[] all = ServiceController.GetServices();

            foreach (ServiceController sc in all)
            {
                try
                {
                    ServiceRuleInfo info = new ServiceRuleInfo();
                    info.ServiceName = sc.ServiceName;
                    info.DisplayTitle = sc.DisplayName;
                    info.StatusText = sc.Status.ToString();

                    if (IsCriticalRed(sc.ServiceName))
                    {
                        info.IsCriticalRed = true;
                        info.IsRecommendedGreen = false;
                    }
                    else if (IsRecommendedSpeedup(sc.ServiceName, sc.DisplayName))
                    {
                        info.IsCriticalRed = false;
                        info.IsRecommendedGreen = true;
                    }
                    else
                    {
                        info.IsCriticalRed = false;
                        info.IsRecommendedGreen = false;
                    }

                    result.Add(info);
                }
                catch { }
            }
            return result;
        }

        public bool StopServiceWithProtection(string serviceName)
        {
            if (IsCriticalRed(serviceName))
            {
                WriteAuditLog("[BLOCKED CRITICAL RED] " + serviceName);
                MessageBox.Show(
                    "تحذير أمني (الدرع الأحمر):\n\n" +
                    "الخدمة '" + serviceName + "' من نواة ويندوز 7 الأساسية وممنوع إيقافها!",
                    "حماية النظام - ممنوع الإيقاف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            try
            {
                using (ServiceController sc = new ServiceController(serviceName))
                {
                    if (sc.Status == ServiceControllerStatus.Stopped)
                    {
                        MessageBox.Show("هذه الخدمة متوقفة بالفعل.", "تنبيه");
                        return true;
                    }

                    sc.Stop();
                    sc.WaitForStatus(
                        ServiceControllerStatus.Stopped,
                        TimeSpan.FromSeconds(12));

                    WriteAuditLog("[STOPPED FOR SPEEDUP] " + serviceName);
                    MessageBox.Show(
                        "تم إيقاف خدمة '" + serviceName + "' بنجاح لتسريع النظام!",
                        "تمت العملية بنجاح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر إيقاف الخدمة (تأكد من التشغيل كمسؤول):\n" + ex.Message,
                    "تنبيه النظام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
        }

        public bool StartServiceSafe(string serviceName)
        {
            try
            {
                using (ServiceController sc = new ServiceController(serviceName))
                {
                    if (sc.Status == ServiceControllerStatus.Running)
                    {
                        MessageBox.Show("الخدمة تعمل بالفعل.", "تنبيه");
                        return true;
                    }

                    sc.Start();
                    sc.WaitForStatus(
                        ServiceControllerStatus.Running,
                        TimeSpan.FromSeconds(12));

                    WriteAuditLog("[STARTED SERVICE] " + serviceName);
                    MessageBox.Show(
                        "تم تشغيل خدمة '" + serviceName + "' بنجاح!",
                        "تم التشغيل",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تشغيل الخدمة:\n" + ex.Message);
                return false;
            }
        }

        private void WriteAuditLog(string msg)
        {
            try
            {
                string logFile = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "nitine_audit.log");
                using (StreamWriter w = new StreamWriter(logFile, true))
                {
                    w.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + msg);
                }
            }
            catch { }
        }
    }
}
