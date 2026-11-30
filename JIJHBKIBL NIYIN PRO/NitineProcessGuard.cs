using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineProcessGuardForm : Form
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint SHEmptyRecycleBin(
            IntPtr hwnd, string pszRootPath, uint dwFlags);

        private ListView lstProcesses;
        private TextBox txtSearch;
        private Button btnKillProc;
        private Button btnEmptyBin;
        private Button btnRefresh;
        private Label lblStatus;
        private List<ListViewItem> _allItems;
        private List<string> _redProtectedProcs;

        public NitineProcessGuardForm()
        {
            _allItems = new List<ListViewItem>();
            InitProtectedList();
            InitializeGuardUI();
            LoadRunningProcesses();
        }

        private void InitProtectedList()
        {
            _redProtectedProcs = new List<string>();
            _redProtectedProcs.Add("csrss");
            _redProtectedProcs.Add("lsass");
            _redProtectedProcs.Add("wininit");
            _redProtectedProcs.Add("winlogon");
            _redProtectedProcs.Add("smss");
            _redProtectedProcs.Add("services");
            _redProtectedProcs.Add("svchost");
            _redProtectedProcs.Add("system");
            _redProtectedProcs.Add("idle");
            _redProtectedProcs.Add("dwm");
        }
        private void InitializeGuardUI()
        {
            this.Text = "NITINE PRO - Safe Process Killer & Disk Space";
            this.Size = new Size(660, 490);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(242, 245, 249);

            Label lblHeader = new Label();
            lblHeader.Text = "SAFE PROCESS MANAGER (RED SHIELD) & RECYCLE BIN CLEANER";
            lblHeader.BackColor = Color.FromArgb(28, 33, 43);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 40;

            Label lblSearch = new Label();
            lblSearch.Text = "Search App:";
            lblSearch.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSearch.Location = new Point(15, 52);
            lblSearch.Size = new Size(90, 22);

            txtSearch = new TextBox();
            txtSearch.Font = new Font("Tahoma", 9.5F);
            txtSearch.Location = new Point(110, 49);
            txtSearch.Size = new Size(420, 25);
            txtSearch.TextChanged += delegate { FilterList(txtSearch.Text); };

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.BackColor = Color.SteelBlue;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(540, 48);
            btnRefresh.Size = new Size(95, 27);
            btnRefresh.Click += delegate { LoadRunningProcesses(); };

            lstProcesses = new ListView();
            lstProcesses.View = View.Details;
            lstProcesses.FullRowSelect = true;
            lstProcesses.GridLines = true;
            lstProcesses.Location = new Point(15, 84);
            lstProcesses.Size = new Size(620, 275);
            lstProcesses.Columns.Add("Process Name", 190);
            lstProcesses.Columns.Add("PID", 80);
            lstProcesses.Columns.Add("RAM Usage (MB)", 130);
            lstProcesses.Columns.Add("Safety Status", 195);

            btnKillProc = new Button();
            btnKillProc.Text = "Force Kill Selected App";
            btnKillProc.BackColor = Color.Crimson;
            btnKillProc.ForeColor = Color.White;
            btnKillProc.FlatStyle = FlatStyle.Flat;
            btnKillProc.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnKillProc.Location = new Point(15, 372);
            btnKillProc.Size = new Size(250, 38);
            btnKillProc.Click += new EventHandler(BtnKillProc_Click);

            btnEmptyBin = new Button();
            btnEmptyBin.Text = "Empty Windows Recycle Bin";
            btnEmptyBin.BackColor = Color.SeaGreen;
            btnEmptyBin.ForeColor = Color.White;
            btnEmptyBin.FlatStyle = FlatStyle.Flat;
            btnEmptyBin.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnEmptyBin.Location = new Point(285, 372);
            btnEmptyBin.Size = new Size(350, 38);
            btnEmptyBin.Click += new EventHandler(BtnEmptyBin_Click);

            lblStatus = new Label();
            lblStatus.Text = "Red processes are core Windows files and cannot be terminated.";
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
            this.Controls.Add(lstProcesses);
            this.Controls.Add(btnKillProc);
            this.Controls.Add(btnEmptyBin);
            this.Controls.Add(lblStatus);
        }

        private void LoadRunningProcesses()
        {
            _allItems.Clear();
            Process[] procs = Process.GetProcesses();

            foreach (Process p in procs)
            {
                try
                {
                    ListViewItem item = new ListViewItem(p.ProcessName);
                    item.SubItems.Add(p.Id.ToString());

                    long ramMb = p.WorkingSet64 / (1024 * 1024);
                    item.SubItems.Add(ramMb + " MB");

                    bool isRed = _redProtectedProcs.Contains(
                        p.ProcessName.ToLower());

                    if (isRed)
                    {
                        item.SubItems.Add("(!) PROTECTED RED");
                        item.BackColor = Color.Crimson;
                        item.ForeColor = Color.White;
                    }
                    else
                    {
                        item.SubItems.Add("Safe User App");
                    }

                    item.Tag = p.Id;
                    _allItems.Add(item);
                }
                catch { }
            }

            FilterList(txtSearch.Text);
        }

        private void FilterList(string query)
        {
            lstProcesses.BeginUpdate();
            lstProcesses.Items.Clear();
            string q = query.Trim().ToLower();

            foreach (ListViewItem it in _allItems)
            {
                if (string.IsNullOrEmpty(q) ||
                    it.Text.ToLower().Contains(q))
                {
                    lstProcesses.Items.Add(it);
                }
            }
            lstProcesses.EndUpdate();
        }

        private void BtnKillProc_Click(object sender, EventArgs e)
        {
            ListViewItem sel = null;
            foreach (ListViewItem row in lstProcesses.SelectedItems)
            {
                sel = row;
                break;
            }

            if (sel == null)
            {
                MessageBox.Show("Select an application first.", "Notice");
                return;
            }

            if (sel.BackColor == Color.Crimson)
            {
                MessageBox.Show(
                    "SECURITY BLOCK: '" + sel.Text +
                    "' is a critical Windows process and cannot be closed!",
                    "Red Shield Protection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                int pid = (int)sel.Tag;
                Process target = Process.GetProcessById(pid);
                target.Kill();
                lblStatus.Text = "Terminated frozen app: " + sel.Text;
                LoadRunningProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not close process: " + ex.Message);
            }
        }

        private void BtnEmptyBin_Click(object sender, EventArgs e)
        {
            try
            {
                SHEmptyRecycleBin(IntPtr.Zero, null, 7);
                lblStatus.Text = "Windows Recycle Bin emptied successfully!";
                MessageBox.Show(
                    "Recycle Bin has been emptied!",
                    "Disk Space Freed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch { }
        }
    }

    static class ProcessGuardProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineProcessGuardForm());
        }
    }
}
