using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineFileLockerForm : Form
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool MoveFileEx(
            string lpExistingFileName,
            string lpNewFileName,
            int dwFlags);

        private const int MOVEFILE_DELAY_UNTIL_REBOOT = 4;

        private TextBox txtSourcePath;
        private TextBox txtDestFolder;
        private Button btnBrowseFile;
        private Button btnBrowseFolder;
        private Button btnCopy;
        private Button btnCut;
        private Button btnForceDelete;
        private Label lblStatus;

        public NitineFileLockerForm()
        {
            InitializeFileLockerUI();
        }

        private void InitializeFileLockerUI()
        {
            this.Text = "نايتين برو v16 - مدير وحاذف الملفات المستعصية";
            this.Size = new Size(560, 390);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "أداة النسخ والقص والحذف القسري للملفات المستعصية (الدرع الأحمر)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblSrc = new Label();
            lblSrc.Text = "1. مسار الملف أو المجلد المستعصي:";
            lblSrc.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSrc.Location = new Point(20, 52);
            lblSrc.Size = new Size(490, 20);

            txtSourcePath = new TextBox();
            txtSourcePath.Font = new Font("Tahoma", 9F);
            txtSourcePath.Location = new Point(145, 76);
            txtSourcePath.Size = new Size(375, 25);

            btnBrowseFile = new Button();
            btnBrowseFile.Text = "اختيار ملف";
            btnBrowseFile.BackColor = Color.SteelBlue;
            btnBrowseFile.ForeColor = Color.White;
            btnBrowseFile.FlatStyle = FlatStyle.Flat;
            btnBrowseFile.Location = new Point(80, 75);
            btnBrowseFile.Size = new Size(60, 27);
            btnBrowseFile.Click += new EventHandler(BtnBrowseFile_Click);

            btnBrowseFolder = new Button();
            btnBrowseFolder.Text = "مجلد";
            btnBrowseFolder.BackColor = Color.Teal;
            btnBrowseFolder.ForeColor = Color.White;
            btnBrowseFolder.FlatStyle = FlatStyle.Flat;
            btnBrowseFolder.Location = new Point(20, 75);
            btnBrowseFolder.Size = new Size(55, 27);
            btnBrowseFolder.Click += new EventHandler(BtnBrowseFolder_Click);

            Label lblDst = new Label();
            lblDst.Text = "2. مجلد اللصق (عند اختيار نسخ أو قص فقط):";
            lblDst.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblDst.Location = new Point(20, 118);
            lblDst.Size = new Size(490, 20);

            txtDestFolder = new TextBox();
            txtDestFolder.Font = new Font("Tahoma", 9F);
            txtDestFolder.Location = new Point(145, 142);
            txtDestFolder.Size = new Size(375, 25);

            Button btnSelectDest = new Button();
            btnSelectDest.Text = "تحديد الوجهة";
            btnSelectDest.BackColor = Color.DimGray;
            btnSelectDest.ForeColor = Color.White;
            btnSelectDest.FlatStyle = FlatStyle.Flat;
            btnSelectDest.Location = new Point(20, 141);
            btnSelectDest.Size = new Size(120, 27);
            btnSelectDest.Click += new EventHandler(BtnSelectDest_Click);

            btnCopy = new Button();
            btnCopy.Text = "نسخ ولصق (Copy)";
            btnCopy.BackColor = Color.SeaGreen;
            btnCopy.ForeColor = Color.White;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnCopy.Location = new Point(275, 190);
            btnCopy.Size = new Size(245, 42);
            btnCopy.Click += delegate { CopyOrMoveTarget(false); };

            btnCut = new Button();
            btnCut.Text = "قص ولصق (Cut / Move)";
            btnCut.BackColor = Color.DarkOrange;
            btnCut.ForeColor = Color.White;
            btnCut.FlatStyle = FlatStyle.Flat;
            btnCut.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnCut.Location = new Point(20, 190);
            btnCut.Size = new Size(245, 42);
            btnCut.Click += delegate { CopyOrMoveTarget(true); };

            btnForceDelete = new Button();
            btnForceDelete.Text = "حذف قسري نهائي للملف / المجلد المستعصي (Force Delete)";
            btnForceDelete.BackColor = Color.Crimson;
            btnForceDelete.ForeColor = Color.White;
            btnForceDelete.FlatStyle = FlatStyle.Flat;
            btnForceDelete.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnForceDelete.Location = new Point(20, 245);
            btnForceDelete.Size = new Size(500, 46);
            btnForceDelete.Click += new EventHandler(BtnForceDelete_Click);

            lblStatus = new Label();
            lblStatus.Text = "الدرع الأحمر نشط: مجلدات ويندوز والنظام محمية من القص والحذف.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblSrc);
            this.Controls.Add(txtSourcePath);
            this.Controls.Add(btnBrowseFile);
            this.Controls.Add(btnBrowseFolder);
            this.Controls.Add(lblDst);
            this.Controls.Add(txtDestFolder);
            this.Controls.Add(btnSelectDest);
            this.Controls.Add(btnCopy);
            this.Controls.Add(btnCut);
            this.Controls.Add(btnForceDelete);
            this.Controls.Add(lblStatus);
        }
        private void BtnBrowseFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "اختر الملف المستعصي";
            if (ofd.ShowDialog() == DialogResult.OK)
                txtSourcePath.Text = ofd.FileName;
        }

        private void BtnBrowseFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
                txtSourcePath.Text = fbd.SelectedPath;
        }

        private void BtnSelectDest_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
                txtDestFolder.Text = fbd.SelectedPath;
        }

        private bool IsProtectedSystemPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return true;
            string p = path.Trim().ToLower();
            if (p.Length <= 3) return true;
            if (p.StartsWith(@"c:\windows")) return true;
            if (p.StartsWith(@"c:\program files")) return true;
            if (p.StartsWith(@"c:\programdata")) return true;
            if (p.StartsWith(@"c:\users") && p.Length < 15) return true;
            return false;
        }

        private void CopyOrMoveTarget(bool isCut)
        {
            string src = txtSourcePath.Text.Trim();
            string dstDir = txtDestFolder.Text.Trim();

            if (!File.Exists(src) && !Directory.Exists(src))
            {
                MessageBox.Show("يرجى تحديد ملف أو مجلد موجود أولاً.", "تنبيه");
                return;
            }

            if (!Directory.Exists(dstDir))
            {
                MessageBox.Show("يرجى تحديد مجلد الوجهة للصق أولاً.", "تنبيه");
                return;
            }

            if (isCut && IsProtectedSystemPath(src))
            {
                MessageBox.Show(
                    "حظر أمني: ممنوع قص ونقل مجلدات أو ملفات النظام الحساسة!",
                    "الدرع الأحمر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                string itemName = Path.GetFileName(src);
                string finalDest = Path.Combine(dstDir, itemName);

                if (File.Exists(src))
                {
                    File.SetAttributes(src, FileAttributes.Normal);
                    if (isCut)
                    {
                        if (File.Exists(finalDest)) File.Delete(finalDest);
                        File.Move(src, finalDest);
                        lblStatus.Text = "تم قص ولصق الملف بنجاح!";
                    }
                    else
                    {
                        File.Copy(src, finalDest, true);
                        lblStatus.Text = "تم نسخ ولصق الملف بنجاح!";
                    }
                }
                else if (Directory.Exists(src))
                {
                    string cmd = isCut
                        ? "robocopy \"" + src + "\" \"" + finalDest + "\" /E /MOVE /R:1 /W:1"
                        : "robocopy \"" + src + "\" \"" + finalDest + "\" /E /R:1 /W:1";

                    RunHiddenCmd(cmd);
                    lblStatus.Text = isCut ? "تم قص ولصق المجلد بنجاح!" : "تم نسخ ولصق المجلد بنجاح!";
                }

                MessageBox.Show("تمت العملية بنجاح!", "مدير الملفات");
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر إتمام العملية: " + ex.Message, "خطأ");
            }
        }

        private void BtnForceDelete_Click(object sender, EventArgs e)
        {
            string target = txtSourcePath.Text.Trim();

            if (!File.Exists(target) && !Directory.Exists(target))
            {
                MessageBox.Show("يرجى تحديد ملف أو مجلد موجود أولاً.", "تنبيه");
                return;
            }

            if (IsProtectedSystemPath(target))
            {
                MessageBox.Show(
                    "حظر أمني: هذا المسار محمي بالدرع الأحمر وممنوع حذفه!",
                    "الدرع الأحمر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            DialogResult ans = MessageBox.Show(
                "هل أنت متأكد من الحذف القسري النهائي للعنصر:\n" + target,
                "تأكيد الحذف القسري",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (ans != DialogResult.Yes) return;

            try
            {
                if (File.Exists(target))
                {
                    File.SetAttributes(target, FileAttributes.Normal);
                    File.Delete(target);
                    lblStatus.Text = "تم حذف الملف المستعصي بنجاح!";
                    MessageBox.Show("تم الحذف النهائي بنجاح!", "تم الحذف");
                }
                else if (Directory.Exists(target))
                {
                    RunHiddenCmd("attrib -r -s -h /s /d \"" + target + "\\*.*\" && rd /s /q \"" + target + "\"");
                    lblStatus.Text = "تم حذف المجلد المستعصي بالكامل!";
                    MessageBox.Show("تم حذف المجلد بالكامل!", "تم الحذف");
                }
            }
            catch
            {
                // إذا كان الملف مقفلاً من ويندوز، يتم جدولته للحذف عند إعادة التشغيل
                MoveFileEx(target, null, MOVEFILE_DELAY_UNTIL_REBOOT);
                lblStatus.Text = "الملف قيد الاستخدام: تم حجزه للحذف عند إعادة التشغيل.";
                MessageBox.Show(
                    "الملف قيد الاستخدام حالياً من النظام؛ تم تسجيله ليُحذف تلقائياً فور إعادة تشغيل الجهاز!",
                    "حذف مجدول عند الإقلاع",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void RunHiddenCmd(string cmd)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd);
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit();
                }
            }
            catch { }
        }
    }

    static class FileLockerProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineFileLockerForm());
        }
    }
}
