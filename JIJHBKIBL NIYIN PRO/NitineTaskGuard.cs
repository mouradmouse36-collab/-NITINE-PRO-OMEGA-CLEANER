using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineTaskGuardForm : Form
    {
        private ListView lstTasks;
        private TextBox txtSearch;
        private Button btnDisableTask;
        private Button btnEnableTask;
        private Button btnRefresh;
        private Label lblStatus;
        private List<ListViewItem> _allTaskItems;

        public NitineTaskGuardForm()
        {
            _allTaskItems = new List<ListViewItem>();
            InitializeTaskUI();
            LoadScheduledTasks();
        }

        private void InitializeTaskUI()
        {
            this.Text = "NITINE PRO - Background Task Guard (Win 7)";
            this.Size = new Size(680, 490);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "BACKGROUND TASK SCHEDULER GUARD (RED SHIELD PROTECTED)";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblSearch = new Label();
            lblSearch.Text = "Search Task:";
            lblSearch.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSearch.Location = new Point(15, 52);
            lblSearch.Size = new Size(90, 22);

            txtSearch = new TextBox();
            txtSearch.Font = new Font("Tahoma", 9.5F);
            txtSearch.Location = new Point(110, 49);
            txtSearch.Size = new Size(440, 25);
            txtSearch.TextChanged += delegate { FilterTasks(txtSearch.Text); };

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.BackColor = Color.SteelBlue;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(560, 48);
            btnRefresh.Size = new Size(95, 27);
            btnRefresh.Click += delegate { LoadScheduledTasks(); };

            lstTasks = new ListView();
            lstTasks.View = View.Details;
            lstTasks.FullRowSelect = true;
            lstTasks.GridLines = true;
            lstTasks.Location = new Point(15, 84);
            lstTasks.Size = new Size(640, 275);
            lstTasks.Columns.Add("Task Name / Path", 340);
            lstTasks.Columns.Add("Status", 110);
            lstTasks.Columns.Add("Protection Level", 165);

            btnDisableTask = new Button();
            btnDisableTask.Text = "Disable Selected Task";
            btnDisableTask.BackColor = Color.Crimson;
            btnDisableTask.ForeColor = Color.White;
            btnDisableTask.FlatStyle = FlatStyle.Flat;
            btnDisableTask.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnDisableTask.Location = new Point(15, 372);
            btnDisableTask.Size = new Size(240, 38);
            btnDisableTask.Click += delegate { ChangeTaskState(false); };

            btnEnableTask = new Button();
            btnEnableTask.Text = "Enable Selected Task";
            btnEnableTask.BackColor = Color.SeaGreen;
            btnEnableTask.ForeColor = Color.White;
            btnEnableTask.FlatStyle = FlatStyle.Flat;
            btnEnableTask.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnEnableTask.Location = new Point(270, 372);
            btnEnableTask.Size = new Size(240, 38);
            btnEnableTask.Click += delegate { ChangeTaskState(true); };

            lblStatus = new Label();
            lblStatus.Text = "Red tasks belong to core Windows 7 and cannot be disabled.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(10, 0, 0, 0);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(lstTasks);
            this.Controls.Add(btnDisableTask);
            this.Controls.Add(btnEnableTask);
            this.Controls.Add(lblStatus);
        }
        private void LoadScheduledTasks()
        {
            _allTaskItems.Clear();
            lblStatus.Text = "Scanning Windows Scheduled Tasks...";

            string tasksDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "Tasks");

            if (Directory.Exists(tasksDir))
            {
                ScanTasksFolder(tasksDir, tasksDir);
            }

            FilterTasks(txtSearch.Text);
            lblStatus.Text = "Loaded (" + _allTaskItems.Count + ") background tasks.";
        }

        private void ScanTasksFolder(string rootDir, string currentDir)
        {
            try
            {
                foreach (string file in Directory.GetFiles(currentDir))
                {
                    string taskRelPath = file.Substring(rootDir.Length);
                    if (!taskRelPath.StartsWith("\\"))
                        taskRelPath = "\\" + taskRelPath;

                    string statusText = "Active / Ready";
                    try
                    {
                        string xmlContent = File.ReadAllText(file);
                        if (xmlContent.IndexOf("<Enabled>false</Enabled>",
                            StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            statusText = "Disabled";
                        }
                    }
                    catch { }

                    ListViewItem item = new ListViewItem(taskRelPath);
                    item.SubItems.Add(statusText);

                    bool isCoreWindows = taskRelPath.StartsWith(
                        @"\Microsoft\Windows\", StringComparison.OrdinalIgnoreCase);

                    if (isCoreWindows)
                    {
                        item.SubItems.Add("(!) CORE RED LOCK");
                        item.BackColor = Color.Crimson;
                        item.ForeColor = Color.White;
                    }
                    else
                    {
                        item.SubItems.Add("User / 3rd-Party Task");
                    }

                    _allTaskItems.Add(item);
                }

                foreach (string subDir in Directory.GetDirectories(currentDir))
                {
                    ScanTasksFolder(rootDir, subDir);
                }
            }
            catch { }
        }

        private void FilterTasks(string query)
        {
            lstTasks.BeginUpdate();
            lstTasks.Items.Clear();
            string q = query.Trim().ToLower();

            foreach (ListViewItem it in _allTaskItems)
            {
                if (string.IsNullOrEmpty(q) ||
                    it.Text.ToLower().Contains(q))
                {
                    lstTasks.Items.Add(it);
                }
            }
            lstTasks.EndUpdate();
        }

        private void ChangeTaskState(bool enableTask)
        {
            ListViewItem sel = null;
            foreach (ListViewItem row in lstTasks.SelectedItems)
            {
                sel = row;
                break;
            }

            if (sel == null)
            {
                MessageBox.Show("Select a background task first.", "Notice");
                return;
            }

            if (!enableTask && sel.BackColor == Color.Crimson)
            {
                MessageBox.Show(
                    "SECURITY BLOCK: Core Windows 7 tasks cannot be disabled!",
                    "Red Shield Protection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            string actionFlag = enableTask ? "/ENABLE" : "/DISABLE";
            string args = "/CHANGE /TN \"" + sel.Text + "\" " + actionFlag;

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("schtasks.exe", args);
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit();
                }

                lblStatus.Text = (enableTask ? "Enabled: " : "Disabled: ") + sel.Text;
                LoadScheduledTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Run as Administrator to modify tasks.\n" + ex.Message);
            }
        }
    }

    static class TaskGuardProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineTaskGuardForm());
        }
    }
}
