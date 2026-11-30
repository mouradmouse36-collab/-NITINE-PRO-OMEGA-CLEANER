using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NitineEngine
{
    public class NitineWarningsForm : Form
    {
        private ListView lstServices;
        private TextBox txtSearch;
        private Button btnStopService;
        private Button btnStartService;
        private Button btnRefresh;
        private Label lblDangerBanner;
        private Label lblStatus;
        private NitineStopGuard _guard;
        private List<ServiceRuleInfo> _cachedServices;

        public NitineWarningsForm()
        {
            _guard = new NitineStopGuard();
            _cachedServices = new List<ServiceRuleInfo>();
            InitializeWarningsUI();
            LoadServicesList();
        }

        private void InitializeWarningsUI()
        {
            this.Text = "نايتين برو v16 - مسرّع الخدمات ودرع الحماية الأحمر (ويندوز 7)";
            this.Size = new Size(750, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(242, 245, 249);

            lblDangerBanner = new Label();
            lblDangerBanner.Text = "الأخضر: موصى بإيقافه لتسريع النظام | الأبيض: مسموح الإيقاف | الأحمر: نواة النظام (مقفل تماماً).";
            lblDangerBanner.BackColor = Color.DarkRed;
            lblDangerBanner.ForeColor = Color.White;
            lblDangerBanner.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblDangerBanner.TextAlign = ContentAlignment.MiddleCenter;
            lblDangerBanner.Dock = DockStyle.Top;
            lblDangerBanner.Height = 42;

            Label lblSearch = new Label();
            lblSearch.Text = "بحث عن خدمة:";
            lblSearch.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblSearch.Location = new Point(625, 55);
            lblSearch.Size = new Size(95, 22);

            txtSearch = new TextBox();
            txtSearch.Font = new Font("Tahoma", 9.5F);
            txtSearch.Location = new Point(145, 52);
            txtSearch.Size = new Size(470, 25);
            txtSearch.TextChanged += delegate { FilterServices(txtSearch.Text); };

            btnRefresh = new Button();
            btnRefresh.Text = "تحديث القائمة";
            btnRefresh.BackColor = Color.SteelBlue;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(20, 51);
            btnRefresh.Size = new Size(115, 27);
            btnRefresh.Click += delegate { LoadServicesList(); };

            lstServices = new ListView();
            lstServices.View = View.Details;
            lstServices.FullRowSelect = true;
            lstServices.GridLines = true;
            lstServices.Location = new Point(20, 88);
            lstServices.Size = new Size(700, 325);
            lstServices.Columns.Add("اسم الخدمة (Service)", 165);
            lstServices.Columns.Add("الوصف في النظام", 255);
            lstServices.Columns.Add("الحالة", 90);
            lstServices.Columns.Add("التصنيف والأمان", 170);
            lstServices.SelectedIndexChanged += new EventHandler(LstServices_SelectedIndexChanged);

            btnStopService = new Button();
            btnStopService.Text = "إيقاف الخدمة المحددة لتسريع النظام";
            btnStopService.BackColor = Color.SeaGreen;
            btnStopService.ForeColor = Color.White;
            btnStopService.FlatStyle = FlatStyle.Flat;
            btnStopService.Font = new Font("Tahoma", 9.5F, FontStyle.Bold);
            btnStopService.Location = new Point(250, 425);
            btnStopService.Size = new Size(470, 42);
            btnStopService.Click += new EventHandler(BtnStopService_Click);

            btnStartService = new Button();
            btnStartService.Text = "إعادة تشغيل الخدمة";
            btnStartService.BackColor = Color.SteelBlue;
            btnStartService.ForeColor = Color.White;
            btnStartService.FlatStyle = FlatStyle.Flat;
            btnStartService.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnStartService.Location = new Point(20, 425);
            btnStartService.Size = new Size(215, 42);
            btnStartService.Click += new EventHandler(BtnStartService_Click);

            lblStatus = new Label();
            lblStatus.Text = "جاهز: يمكنك إيقاف كافة الخدمات الخضراء والبيضاء لتسريع ويندوز 7.";
            lblStatus.BackColor = Color.FromArgb(35, 35, 35);
            lblStatus.ForeColor = Color.White;
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 32;

            this.Controls.Add(lblDangerBanner);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(lstServices);
            this.Controls.Add(btnStopService);
            this.Controls.Add(btnStartService);
            this.Controls.Add(lblStatus);
        }
        private void LoadServicesList()
        {
            _cachedServices = _guard.GetAllServicesCategorized();
            FilterServices(txtSearch.Text);
        }

        private void FilterServices(string query)
        {
            lstServices.BeginUpdate();
            lstServices.Items.Clear();
            string q = query.Trim().ToLower();

            // 1. الخدمات الخضراء الموصى بإيقافها للتسريع في الأعلى
            foreach (ServiceRuleInfo s in _cachedServices)
            {
                if (!s.IsRecommendedGreen) continue;
                if (!MatchesQuery(s, q)) continue;
                AddServiceRow(s);
            }

            // 2. الخدمات البيضاء الثانوية المسموح بإيقافها
            foreach (ServiceRuleInfo s in _cachedServices)
            {
                if (s.IsRecommendedGreen || s.IsCriticalRed) continue;
                if (!MatchesQuery(s, q)) continue;
                AddServiceRow(s);
            }

            // 3. الخدمات الحمراء الحساسة المقفلة في الأسفل
            foreach (ServiceRuleInfo s in _cachedServices)
            {
                if (!s.IsCriticalRed) continue;
                if (!MatchesQuery(s, q)) continue;
                AddServiceRow(s);
            }

            lstServices.EndUpdate();
        }

        private bool MatchesQuery(ServiceRuleInfo s, string q)
        {
            if (string.IsNullOrEmpty(q)) return true;
            return s.ServiceName.ToLower().Contains(q) ||
                   s.DisplayTitle.ToLower().Contains(q);
        }

        private void AddServiceRow(ServiceRuleInfo s)
        {
            ListViewItem item = new ListViewItem(s.ServiceName);
            item.SubItems.Add(s.DisplayTitle);
            item.SubItems.Add(s.StatusText);

            if (s.IsRecommendedGreen)
            {
                item.SubItems.Add("موصى بإيقافه للتسريع");
                item.BackColor = Color.FromArgb(215, 255, 215);
                item.ForeColor = Color.DarkGreen;
            }
            else if (s.IsCriticalRed)
            {
                item.SubItems.Add("(!) تحذير أحمر - نواة النظام");
                item.BackColor = Color.Crimson;
                item.ForeColor = Color.White;
            }
            else
            {
                item.SubItems.Add("مسموح الإيقاف (ثانوي)");
                item.BackColor = Color.White;
                item.ForeColor = Color.Black;
            }

            item.Tag = s;
            lstServices.Items.Add(item);
        }

        private void LstServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            ServiceRuleInfo sel = GetSelectedRule();
            if (sel == null) return;

            if (sel.IsCriticalRed)
            {
                btnStopService.Enabled = false;
                btnStopService.BackColor = Color.DarkRed;
                btnStopService.Text = "مقفل بالدرع الأحمر: ممنوع إيقاف (" + sel.ServiceName + ")";
            }
            else
            {
                btnStopService.Enabled = true;
                btnStopService.BackColor = Color.SeaGreen;
                btnStopService.Text = "إيقاف خدمة (" + sel.ServiceName + ") لتسريع النظام";
            }
        }

        private ServiceRuleInfo GetSelectedRule()
        {
            foreach (ListViewItem row in lstServices.SelectedItems)
            {
                return row.Tag as ServiceRuleInfo;
            }
            return null;
        }

        private void BtnStopService_Click(object sender, EventArgs e)
        {
            ServiceRuleInfo sel = GetSelectedRule();
            if (sel == null)
            {
                MessageBox.Show("يرجى اختيار خدمة أولاً.", "تنبيه");
                return;
            }

            if (_guard.StopServiceWithProtection(sel.ServiceName))
            {
                LoadServicesList();
            }
        }

        private void BtnStartService_Click(object sender, EventArgs e)
        {
            ServiceRuleInfo sel = GetSelectedRule();
            if (sel == null) return;

            if (_guard.StartServiceSafe(sel.ServiceName))
            {
                LoadServicesList();
            }
        }
    }

    static class WarningsUIProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NitineWarningsForm());
        }
    }
}
