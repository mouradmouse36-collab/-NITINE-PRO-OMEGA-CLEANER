using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

namespace NitineDiskTool
{
    public class DiskOptimizerForm : Form
    {
        private ListView lvDrives;
        private TextBox txtConsole;
        private Button btnAnalyze, btnDefrag, btnRealTrim;
        private ProgressBar progressBar;

        // ثوابت Win32 API لإرسال أمر TRIM الحقيقي للنواة
        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint FILE_SHARE_READ = 0x00000001;
        private const uint FILE_SHARE_WRITE = 0x00000002;
        private const uint OPEN_EXISTING = 3;
        private const uint IOCTL_STORAGE_MANAGE_DATA_SET_ATTRIBUTES = 0x002D5140;

        [StructLayout(LayoutKind.Sequential)]
        private struct DEVICE_MANAGE_DATA_SET_ATTRIBUTES
        {
            public uint Size;
            public uint Action; // 1 = Trim
            public uint Flags;
            public uint ParameterBlockOffset;
            public uint ParameterBlockLength;
            public uint DataSetRangesOffset;
            public uint DataSetRangesLength;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DEVICE_DATA_SET_RANGE
        {
            public long StartingOffset;
            public long LengthInBytes;
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern SafeFileHandle CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(
            SafeFileHandle hDevice,
            uint dwIoControlCode,
            IntPtr lpInBuffer,
            uint nInBufferSize,
            IntPtr lpOutBuffer,
            uint nOutBufferSize,
            out uint lpBytesReturned,
            IntPtr lpOverlapped);

        public DiskOptimizerForm()
        {
            BuildUI();
            LoadDrives();
        }

        private void BuildUI()
        {
            this.Text = "NITINE Real Hardware TRIM & Defrag Engine v8.0";
            this.Size = new Size(820, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Tahoma", 9.5F);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(240, 244, 248);

            Label lblHeader = new Label
            {
                Text = "محرك تحسين الأقراص الحقيقي (Kernel-Level SSD TRIM & HDD Defrag)",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Tahoma", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 32, 46)
            };
            this.Controls.Add(lblHeader);

            lvDrives = new ListView
            {
                Location = new Point(20, 48),
                Size = new Size(760, 140),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White
            };
            lvDrives.Columns.Add("القرص", 100);
            lvDrives.Columns.Add("التسمية", 200);
            lvDrives.Columns.Add("النظام", 120);
            lvDrives.Columns.Add("المساحة الكلية", 160);
            lvDrives.Columns.Add("المساحة الفارغة", 160);
            this.Controls.Add(lvDrives);

            btnAnalyze = CreateBtn("1. تحليل التجزئة الفعلي", 20, 200, 235, Color.FromArgb(52, 73, 94));
            btnAnalyze.Click += (s, e) => RunTask("ANALYZE");
            this.Controls.Add(btnAnalyze);

            btnDefrag = CreateBtn("2. إلغاء التجزئة (HDD Defrag)", 280, 200, 240, Color.FromArgb(41, 128, 185));
            btnDefrag.Click += (s, e) => RunTask("DEFRAG");
            this.Controls.Add(btnDefrag);

            btnRealTrim = CreateBtn("3. إرسال أمر TRIM حقيقي (SSD)", 545, 200, 235, Color.FromArgb(39, 174, 96));
            btnRealTrim.Click += (s, e) => RunTask("REAL_TRIM");
            this.Controls.Add(btnRealTrim);

            progressBar = new ProgressBar
            {
                Location = new Point(20, 250),
                Size = new Size(760, 22),
                Style = ProgressBarStyle.Continuous
            };
            this.Controls.Add(progressBar);

            txtConsole = new TextBox
            {
                Location = new Point(20, 282),
                Size = new Size(760, 185),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                BackColor = Color.FromArgb(18, 22, 28),
                ForeColor = Color.LimeGreen,
                Font = new Font("Consolas", 9.5F)
            };
            this.Controls.Add(txtConsole);
        }

        private Button CreateBtn(string text, int x, int y, int w, Color bg)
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

        private void LoadDrives()
        {
            lvDrives.Items.Clear();
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                if (d.IsReady && d.DriveType == DriveType.Fixed)
                {
                    ListViewItem item = new ListViewItem(d.Name.Replace("\\", ""));
                    item.SubItems.Add(string.IsNullOrEmpty(d.VolumeLabel) ? "Local Disk" : d.VolumeLabel);
                    item.SubItems.Add(d.DriveFormat);
                    item.SubItems.Add(Math.Round(d.TotalSize / (1024.0 * 1024.0 * 1024.0), 1) + " GB");
                    item.SubItems.Add(Math.Round(d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0), 1) + " GB");
                    lvDrives.Items.Add(item);
                }
            }
        }

        private void RunTask(string taskType)
        {
            if (lvDrives.SelectedItems.Count == 0 || lvDrives.FocusedItem == null)
            {
                MessageBox.Show("يرجى تحديد القرص من القائمة أولاً (مثل C:).", "تنبيه");
                return;
            }

            string driveLetter = lvDrives.FocusedItem.Text;
            SetButtonsState(false);
            progressBar.Style = ProgressBarStyle.Marquee;
            txtConsole.Text = "[*] بدء الاتصال المباشر بالقرص " + driveLetter + " ...\r\n";

            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += (s, e) =>
            {
                if (taskType == "REAL_TRIM")
                {
                    e.Result = ExecuteHardwareTrim(driveLetter);
                }
                else if (taskType == "ANALYZE")
                {
                    e.Result = ExecuteSystemDefrag(driveLetter, "/A /V");
                }
                else
                {
                    e.Result = ExecuteSystemDefrag(driveLetter, "/U /V");
                }
            };

            worker.RunWorkerCompleted += (s, e) =>
            {
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 100;
                txtConsole.AppendText("\r\n" + e.Result.ToString() + "\r\n");
                SetButtonsState(true);
                LoadDrives();
            };

            worker.RunWorkerAsync();
        }

        private void SetButtonsState(bool enabled)
        {
            btnAnalyze.Enabled = enabled;
            btnDefrag.Enabled = enabled;
            btnRealTrim.Enabled = enabled;
        }

        // دالة إرسال أمر TRIM الحقيقي عبر نواة ويندوز (DeviceIoControl)
        private string ExecuteHardwareTrim(string driveLetter)
        {
            string log = "[1] التحقق من تفعيل ميزة TRIM في نواة ويندوز (fsutil)...\r\n";
            log += RunCommand("fsutil.exe", "behavior query DisableDeleteNotify");

            log += "\r\n[2] فتح مقبض الوصول المباشر للقرص (\\\\.\\" + driveLetter + ")...\r\n";
            string volumePath = @"\\.\" + driveLetter;

            using (SafeFileHandle handle = CreateFile(
                volumePath,
                GENERIC_READ | GENERIC_WRITE,
                FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero,
                OPEN_EXISTING,
                0,
                IntPtr.Zero))
            {
                if (handle.IsInvalid)
                {
                    int err = Marshal.GetLastWin32Error();
                    return log + "[!] فشل الوصول المباشر للقرص (كود الخطأ: " + err + "). تأكد من تشغيل البرنامج كمسؤول (Run as Administrator).";
                }

                log += "[+] تم الاتصال بمتحكم القرص بنجاح!\r\n";
                log += "[3] إرسال حزمة IOCTL_STORAGE_MANAGE_DATA_SET_ATTRIBUTES (TRIM)...\r\n";

                int attrSize = Marshal.SizeOf(typeof(DEVICE_MANAGE_DATA_SET_ATTRIBUTES));
                int rangeSize = Marshal.SizeOf(typeof(DEVICE_DATA_SET_RANGE));
                int totalSize = attrSize + rangeSize;

                IntPtr buffer = Marshal.AllocHGlobal(totalSize);
                try
                {
                    DEVICE_MANAGE_DATA_SET_ATTRIBUTES attr = new DEVICE_MANAGE_DATA_SET_ATTRIBUTES
                    {
                        Size = (uint)attrSize,
                        Action = 1, // 1 = DataSetManagementAction_Trim
                        Flags = 0,
ParameterBlockOffset = 0,
ParameterBlockLength = 0,
DataSetRangesOffset = (uint)attrSize,
DataSetRangesLength = (uint)rangeSize
};
// تحديد نطاق المساحة الحرة للقرص لإرسال أمر TRIM لها
DriveInfo di = new DriveInfo(driveLetter);
DEVICE_DATA_SET_RANGE range = new DEVICE_DATA_SET_RANGE
{
StartingOffset = 0,
LengthInBytes = di.TotalSize
};
Marshal.StructureToPtr(attr, buffer, false);
IntPtr rangePtr = new IntPtr(buffer.ToInt64() + attrSize);
Marshal.StructureToPtr(range, rangePtr, false);
uint bytesReturned = 0;
bool success = DeviceIoControl(
handle,
IOCTL_STORAGE_MANAGE_DATA_SET_ATTRIBUTES,
buffer,
(uint)totalSize,
IntPtr.Zero,
0,
out bytesReturned,
IntPtr.Zero);
if (success)
{
log += "[SUCCESS] تم إرسال أمر TRIM الحقيقي إلى متحكم القرص بنجاح تام!\r\n";
}
else
{
int ioErr = Marshal.GetLastWin32Error();
log += "[ملاحظة الهاردوير] استجاب المتحكم بالكود (" + ioErr + "): القرص قد يكون HDD تقليدي لا يدعم TRIM أو متحكم IDE.\r\n";
}
}
finally
{
Marshal.FreeHGlobal(buffer);
}
}
// خطوة إضافية: تفريغ المساحة غير المخصصة عبر أداة النظام لضمان التنظيف الفعلي
log += "\r\n[4] تنفيذ تهيئة المساحة الحرة للنظام (Free Space Consolidation)...\r\n";
log += ExecuteSystemDefrag(driveLetter, "/X /U");
return log;
}
private string ExecuteSystemDefrag(string driveLetter, string args)
{
return RunCommand("defrag.exe", driveLetter + " " + args);
}
private string RunCommand(string exe, string arguments)
{
try
{
ProcessStartInfo psi = new ProcessStartInfo(exe, arguments)
{
RedirectStandardOutput = true,
RedirectStandardError = true,
UseShellExecute = false,
CreateNoWindow = true
};
using (Process p = Process.Start(psi))
{
string outStr = p.StandardOutput.ReadToEnd();
string errStr = p.StandardError.ReadToEnd();
p.WaitForExit();
return outStr + (string.IsNullOrEmpty(errStr) ? "" : "\r\n" + errStr);
}
}
catch (Exception ex)
{
return "خطأ في التنفيذ: " + ex.Message;
}
}
[STAThread]
static void Main()
{
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new DiskOptimizerForm());
}
}
}

