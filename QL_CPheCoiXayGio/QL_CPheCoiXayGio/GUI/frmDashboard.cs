using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QL_CaPhe.GUI
{
    public partial class frmDashboard : Form
    {
        private readonly DashboardDAO model = new DashboardDAO();
        private Button currentButton;
        private Label loadStatus;
        private readonly Dictionary<Chart, SeriesChartType> chartTypes = new Dictionary<Chart, SeriesChartType>();
        private readonly Dictionary<Chart, TableLayoutPanel> chartBodies = new Dictionary<Chart, TableLayoutPanel>();
        private readonly Dictionary<Chart, FlowLayoutPanel> chartLegends = new Dictionary<Chart, FlowLayoutPanel>();
        private readonly Dictionary<Chart, Label> emptyStates = new Dictionary<Chart, Label>();
        private readonly Dictionary<Chart, Dictionary<SeriesChartType, RoundedButton>> chartButtons = new Dictionary<Chart, Dictionary<SeriesChartType, RoundedButton>>();

        public frmDashboard()
        {
            InitializeComponent();
            BuildDashboard();
            dtp_StartDate.Value = DateTime.Today.AddDays(-6);
            dtp_EndDate.Value = DateTime.Today;
            SetDateMenuButtonUI(btn_7NgayGanNhat);
            loadData();
            AppTheme.Changed += ThemeChanged;
            Disposed += (s, e) => AppTheme.Changed -= ThemeChanged;
        }

        private void ThemeChanged(object sender, EventArgs e) { RefreshChartStyles(); }

        private void BuildDashboard()
        {
            panel1.Controls.Clear(); panel1.Padding = new Padding(6); panel1.Tag = "canvas"; panel1.AutoScroll = false;
            var layout = Ui.Table(1, 5); layout.RowStyles.Clear();
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Padding = new Padding(4) };
            foreach (DateTimePicker picker in new[] { dtp_StartDate, dtp_EndDate })
            {
                picker.Format = DateTimePickerFormat.Custom;
                picker.CustomFormat = "dd/MM/yyyy";
                picker.Font = AppTheme.Font(11);
                picker.Width = 138;
                picker.Margin = new Padding(0, 8, 10, 6);
                filter.Controls.Add(picker);
            }

            // Nút Áp dụng (btn_OK) đặt ngay kế bên nút Tùy chọn (btn_Chon) và có màu nổi bật
            Button[] filterBtns = { btn_Chon, btn_OK, btn_HomNay, btn_7NgayGanNhat, btn_30NgayGanNhat, btn_ThangNay };
            btn_Chon.Text = "Tùy chọn";
            btn_OK.Text = "✓ Áp dụng";
            btn_OK.Tag = "highlight";
            btn_HomNay.Text = "Hôm nay";
            btn_7NgayGanNhat.Text = "7 ngày";
            btn_30NgayGanNhat.Text = "30 ngày";
            btn_ThangNay.Text = "Tháng này";

            foreach (Button button in filterBtns)
            {
                button.Width = button == btn_OK ? 124 : 114;
                button.Height = 40;
                button.Font = AppTheme.Font(9.5F, FontStyle.Bold);
                button.Margin = new Padding(0, 2, 8, 6);
                filter.Controls.Add(button);
            }
            layout.Resize += (s, e) => layout.RowStyles[0].Height = UiSettings.Pixels(layout.Width >= UiSettings.Pixels(1080) ? 56 : 100);
            layout.Controls.Add(filter, 0, 0);

            var metrics = Ui.Table(5, 1);
            Label[] values = { lb_SoDonHang, lb_TongSoPhieuNhap, lb_TongDoanhThu, lb_TongChi, lb_LoiNhuan };
            string[] names = { "ĐƠN BÁN", "PHIẾU NHẬP", "DOANH THU", "VỐN NHẬP HÀNG", "LỢI NHUẬN" };
            for (int i = 0; i < values.Length; i++)
            {
                var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(14, 10, 12, 10), Tag = i == 2 ? "hero" : "surface" };
                values[i].AutoSize = false;
                values[i].Dock = DockStyle.Fill;
                values[i].Font = AppTheme.Font(15.5F, FontStyle.Bold);
                values[i].Text = "0";
                values[i].TextAlign = ContentAlignment.MiddleLeft;
                var titleLbl = Ui.Label(names[i], 8.5F, true, "muted");
                titleLbl.Height = 24;
                card.Controls.Add(values[i]);
                card.Controls.Add(titleLbl);
                metrics.Controls.Add(card, i, 0);
            }
            layout.Controls.Add(metrics, 0, 1);

            loadStatus = new Label { Text = "", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = AppTheme.Font(9.5F), Tag = "muted" };
            var reportTools = new Panel { Dock = DockStyle.Fill };
            loadStatus.Dock = DockStyle.Fill; reportTools.Controls.Add(loadStatus);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 560, WrapContents = false };
            var request = Ui.Button("Yêu cầu nhập hàng"); request.Name = "supplyRequest"; request.Size = new Size(176, 38);
            request.Click += (s, e) => { try { SupplyRequests.Manage(this); } catch (Exception ex) { WorkflowDialogs.Error(this, ex); } };
            var report = Ui.Button("Xem / In báo cáo"); report.Name = "printReport"; report.Size = new Size(168, 38);
            report.Click += (s, e) => { try { model.LoadData(dtp_StartDate.Value.Date, dtp_EndDate.Value.Date); WorkflowDialogs.Receipt(this, BuildReport()); } catch (Exception ex) { WorkflowDialogs.Error(this, ex); } };
            var backupBtn = Ui.Button("Sao lưu / Phục hồi"); backupBtn.Name = "backupRestore"; backupBtn.Size = new Size(176, 38);
            backupBtn.Click += (s, e) => ShowBackupRestoreDialog();
            actions.Controls.Add(request); actions.Controls.Add(report); actions.Controls.Add(backupBtn);
            reportTools.Controls.Add(actions);
            layout.Controls.Add(reportTools, 0, 2);

            var upper = Ui.Table(2, 1); upper.ColumnStyles[0].Width = 39; upper.ColumnStyles[1].Width = 61;
            upper.Controls.Add(ChartCard("Top 5 sản phẩm bán chạy", Chart_Top5SanPham, "Số lượng bán", "TOP5"), 0, 0);
            upper.Controls.Add(ChartCard("Doanh thu theo thời gian", Chart_TinhHinhDoanhThu, "Doanh thu", "DOANHTHU"), 1, 0);
            layout.Controls.Add(upper, 0, 3);

            var lower = Ui.Table(3, 1); lower.ColumnStyles[0].Width = 48; lower.ColumnStyles[1].Width = 34; lower.ColumnStyles[2].Width = 18;
            lower.Controls.Add(ChartCard("Vốn nhập hàng theo thời gian", Chart_TinhHinhChi, "Vốn nhập hàng", "VONNHAP"), 0, 0);

            dgv_NLSapHetHang.ReadOnly = true; dgv_NLSapHetHang.AllowUserToAddRows = false; dgv_NLSapHetHang.AllowUserToDeleteRows = false;
            dgv_NLSapHetHang.SizeChanged += (s, e) =>
            {
                if (dgv_NLSapHetHang.Columns.Count >= 2) dgv_NLSapHetHang.Columns[1].MinimumWidth = UiSettings.Pixels(64);
            };
            var stockCard = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(14), Tag = "surface" };
            Ui.Place(dgv_NLSapHetHang, stockCard);
            var stockHeader = new Panel { Dock = DockStyle.Top, Height = 36 };
            var expandStockBtn = Ui.Button("🔍 Mở rộng"); expandStockBtn.Size = new Size(106, 32); expandStockBtn.Dock = DockStyle.Right; expandStockBtn.Font = AppTheme.Font(9, FontStyle.Bold);
            expandStockBtn.Click += (s, e) => ShowExpandedChartDialog("TONKHO");
            var stockTitle = Ui.Label("Nguyên liệu sắp hết", 11, true); stockTitle.Dock = DockStyle.Fill;
            stockHeader.Controls.Add(stockTitle); stockHeader.Controls.Add(expandStockBtn);
            stockCard.Controls.Add(stockHeader);
            lower.Controls.Add(stockCard, 1, 0);

            var counts = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(14), Tag = "surface", AutoScroll = true };
            foreach (Label label in new[] { lb_SoNCC, lb_SoMatHang })
            {
                label.AutoSize = false;
                label.Dock = DockStyle.Top;
                label.Height = 46;
                label.Font = AppTheme.Font(22, FontStyle.Bold);
            }
            var lblMH = Ui.Label("Mặt hàng", 9.5F, true, "muted"); lblMH.Height = 26;
            var lblNCC = Ui.Label("Nhà cung cấp", 9.5F, true, "muted"); lblNCC.Height = 26;
            counts.Controls.Add(lb_SoMatHang); counts.Controls.Add(lblMH);
            counts.Controls.Add(lb_SoNCC); counts.Controls.Add(lblNCC);
            lower.Controls.Add(counts, 2, 0);
            layout.Controls.Add(lower, 0, 4);

            panel1.Controls.Add(layout);
            Ui.Frame(this, panel1, "Tổng quan cửa hàng", "Theo dõi doanh thu, vốn nhập hàng và tồn kho", minimumBodyHeight: 840, minimumBodyWidth: 920);
            SetChartType(Chart_Top5SanPham, SeriesChartType.Doughnut);
            SetChartType(Chart_TinhHinhDoanhThu, SeriesChartType.SplineArea);
            SetChartType(Chart_TinhHinhChi, SeriesChartType.Column);
        }

        private string CurrentReporterName()
        {
            string user = Properties.Settings.Default.Username;
            string role = Properties.Settings.Default.LoaiTK;
            string roleTitle = role == "QL" ? "Quản lý cửa hàng" : role == "BH" ? "Nhân viên bán hàng" : role == "K" ? "Nhân viên kho" : "Nhân viên";
            return string.IsNullOrWhiteSpace(user) ? roleTitle : (user + " (" + roleTitle + ")");
        }

        private WorkflowReceipt BuildReport()
        {
            if (dtp_StartDate.Value.Date > dtp_EndDate.Value.Date) throw new InvalidOperationException("Ngày bắt đầu phải trước ngày kết thúc.");
            var lines = new List<WorkflowLine>();
            Action<string, string> add = (name, value) => lines.Add(new WorkflowLine { Name = name, Note = value });
            add("Kỳ báo cáo", dtp_StartDate.Value.ToString("dd/MM/yyyy") + " – " + dtp_EndDate.Value.ToString("dd/MM/yyyy"));
            add("Số đơn bán (đã thanh toán)", model.SoDH.ToString());
            add("Số phiếu nhập", model.SoPN.ToString());
            add("Doanh thu", Money(model.TongDoanhThu));
            add("Vốn nhập hàng", Money(model.TongChiTien));
            add("Lợi nhuận (Doanh thu - Vốn nhập hàng)", Money(model.TongDoanhThu - model.TongChiTien));
            add("Nhà cung cấp đang hợp tác", model.SoNCC.ToString());
            add("Số mặt hàng", model.SoSanPham.ToString());
            foreach (var item in model.ListDoanhThu) add("Doanh thu · " + item.Date, Money(item.TotalAmount));
            foreach (var item in model.ListChiTien) add("Vốn nhập hàng · " + item.Date, Money(item.TotalAmount));
            foreach (var item in model.ListTopSP) add("Top bán chạy · " + item.Key, item.Value.ToString() + " món");
            if (model.TonKhoDayDu != null)
            {
                foreach (DataRow row in model.TonKhoDayDu.Rows)
                {
                    int ton = Convert.ToInt32(row["SoLuongTon"]);
                    int nhap = Convert.ToInt32(row["NhapTrongKy"]);
                    string status = ton <= 0 ? "Hết hàng" : ton <= 10 ? "Sắp hết" : "Đủ dùng";
                    add("Tồn kho · " + Convert.ToString(row["TenNguyenLieu"]), "Tồn hiện tại: " + ton + " (Nhập trong kỳ: " + nhap + " · " + status + ")");
                }
            }
            bool noActivity = model.SoDH == 0 && model.SoPN == 0;
            return new WorkflowReceipt
            {
                Title = "BÁO CÁO THỐNG KÊ CỬA HÀNG",
                Code = dtp_StartDate.Value.ToString("yyyyMMdd") + "-" + dtp_EndDate.Value.ToString("yyyyMMdd"),
                Date = DateTime.Now,
                Employee = CurrentReporterName(),
                Lines = lines,
                IsReport = true,
                ShowPrices = false,
                Note = (noActivity ? "Lưu ý: Không có dữ liệu giao dịch phát sinh trong kỳ đã chọn.\n" : "")
                    + "Khoảng thống kê: " + dtp_StartDate.Value.ToString("dd/MM/yyyy") + " – " + dtp_EndDate.Value.ToString("dd/MM/yyyy")
                    + "\nLợi nhuận tính theo doanh thu hóa đơn đã thanh toán trừ vốn nhập nguyên liệu."
            };
        }

        private RoundedPanel ChartCard(string title, Chart chart, string seriesName, string sectionKey)
        {
            chart.MinimumSize = new Size(20, 20); chart.Dock = DockStyle.Fill; chart.Titles.Clear(); chart.Legends.Clear();
            chart.Series.Clear(); chart.Series.Add(new Series(seriesName));
            if (chart.ChartAreas.Count == 0) chart.ChartAreas.Add(new ChartArea("Main"));
            chart.Series[0].ChartArea = chart.ChartAreas[0].Name;
            var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(14), Tag = "surface" };
            var body = Ui.Table(2, 1);
            body.ColumnStyles[0].Width = 68; body.ColumnStyles[1].Width = 32;
            var legend = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(3, 10, 3, 0) };
            legend.Resize += (s, e) => { foreach (Control label in legend.Controls) { label.MaximumSize = new Size(Math.Max(70, legend.ClientSize.Width - 24), 0); label.Width = label.MaximumSize.Width; } };
            body.Controls.Add(chart, 0, 0); body.Controls.Add(legend, 1, 0);
            chartBodies.Add(chart, body); chartLegends.Add(chart, legend);
            card.Controls.Add(body);

            var menu = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, Padding = new Padding(0, 2, 0, 2) };
            chartButtons.Add(chart, new Dictionary<SeriesChartType, RoundedButton>());
            AddChartButton(menu, chart, "Cột", SeriesChartType.Column);
            AddChartButton(menu, chart, "Miền", SeriesChartType.SplineArea);
            AddChartButton(menu, chart, "Tròn", SeriesChartType.Doughnut);

            var expandBtn = Ui.Button("🔍 Mở rộng");
            expandBtn.Width = 104; expandBtn.Height = 32; expandBtn.Margin = new Padding(6, 0, 0, 0); expandBtn.Font = AppTheme.Font(9, FontStyle.Bold);
            expandBtn.Click += (s, e) => ShowExpandedChartDialog(sectionKey);
            menu.Controls.Add(expandBtn);

            card.Controls.Add(menu);
            var heading = Ui.Label(title, 11, true); heading.Height = 32; heading.Dock = DockStyle.Top; card.Controls.Add(heading);
            var empty = Ui.Label("Không có dữ liệu phát sinh trong kỳ đã chọn.", 10, false, "muted"); empty.Dock = DockStyle.Fill; empty.TextAlign = ContentAlignment.MiddleCenter; empty.Visible = false;
            chart.Controls.Add(empty); empty.BringToFront(); emptyStates.Add(chart, empty);
            return card;
        }

        private void AddChartButton(Control parent, Chart chart, string text, SeriesChartType type)
        {
            var button = Ui.Button(text); button.Width = 62; button.Height = 32; button.Margin = new Padding(0, 0, 6, 0); button.Font = AppTheme.Font(9, FontStyle.Bold);
            button.Click += (s, e) => SetChartType(chart, type); chartButtons[chart].Add(type, button); parent.Controls.Add(button);
        }

        private void RefreshChartStyles()
        {
            foreach (var chart in chartTypes.Keys.ToArray()) SetChartType(chart, chartTypes[chart]);
        }

        private void SetChartType(Chart chart, SeriesChartType type)
        {
            chartTypes[chart] = type;
            foreach (var item in chartButtons[chart]) item.Value.Selected = item.Key == type;
            Series series = chart.Series[0]; series.ChartType = type;
            bool pie = type == SeriesChartType.Pie || type == SeriesChartType.Doughnut;
            series.IsValueShownAsLabel = false; series.Label = "";
            series.LegendText = pie ? "#VALX" : series.Name; series.ToolTip = "#VALX: #VALY{#,##0}";
            series.Color = pie ? Color.Empty : chart == Chart_TinhHinhChi ? Color.FromArgb(55, 163, 146) : AppTheme.Accent;
            series.BackSecondaryColor = type == SeriesChartType.SplineArea ? AppTheme.Surface : Color.Empty;
            series.BackGradientStyle = type == SeriesChartType.SplineArea ? GradientStyle.TopBottom : GradientStyle.None;
            series["PieLabelStyle"] = "Inside";
            series["DoughnutRadius"] = "55";
            series["PieStartAngle"] = "270";
            chart.ChartAreas[0].AxisX.Enabled = pie ? AxisEnabled.False : AxisEnabled.Auto;
            chart.ChartAreas[0].AxisY.Enabled = pie ? AxisEnabled.False : AxisEnabled.Auto;
            double maximum = series.Points.Count == 0 ? 1 : Math.Max(1, series.Points.Max(p => p.YValues[0]));
            double unit = Math.Pow(10, Math.Floor(Math.Log10(Math.Max(1, maximum / 3))));
            chart.ChartAreas[0].AxisY.Interval = Math.Max(1, Math.Ceiling(maximum / 3 / unit) * unit);
            AppTheme.StyleChart(chart);
            var area = chart.ChartAreas[0];
            float zoom = UiSettings.AppliedFactor(chart);
            area.AxisX.LabelStyle.Font = AppTheme.Font(9 * zoom);
            area.AxisY.LabelStyle.Font = AppTheme.Font(9 * zoom);
            area.AxisX.LabelAutoFitStyle = LabelAutoFitStyles.WordWrap;
            area.AxisX.LabelStyle.Angle = chart == Chart_Top5SanPham ? -25 : 0;
            area.AxisY.LabelStyle.Format = "#,##0";
            area.AxisY.Minimum = 0;
            area.AxisX.Interval = chart == Chart_Top5SanPham ? 1 : 0;
            var legend = chartLegends[chart];
            foreach (Control old in legend.Controls.Cast<Control>().ToArray()) old.Dispose();
            legend.Visible = pie;
            chartBodies[chart].ColumnStyles[0].Width = pie ? 68 : 100;
            chartBodies[chart].ColumnStyles[1].Width = pie ? 32 : 0;
            Color[] colors = { Color.FromArgb(92, 180, 207), Color.FromArgb(50, 171, 132), Color.FromArgb(153, 105, 197), Color.FromArgb(231, 139, 123), Color.FromArgb(74, 132, 172), Color.FromArgb(223, 177, 83), Color.FromArgb(121, 143, 161) };
            double total = series.Points.Sum(p => Math.Max(0, p.YValues[0]));
            for (int i = 0; i < series.Points.Count; i++)
            {
                var point = series.Points[i];
                point.Color = pie ? colors[i % colors.Length] : Color.Empty;
                double share = total > 0 ? point.YValues[0] / total : 0;
                point.IsValueShownAsLabel = pie && share >= 0.08;
                point.Label = point.IsValueShownAsLabel ? "#PERCENT{P0}" : " ";
                point["PieLabelStyle"] = point.IsValueShownAsLabel ? "Inside" : "Disabled";
                point.LabelForeColor = Color.White; point.Font = AppTheme.Font(10 * zoom, FontStyle.Bold);
                if (pie && point.YValues[0] > 0)
                {
                    var label = new Label
                    {
                        AutoSize = true,
                        MaximumSize = new Size(Math.Max(70, legend.ClientSize.Width - 24), 0),
                        Width = Math.Max(70, legend.ClientSize.Width - 24),
                        Text = "● " + (string.IsNullOrEmpty(point.AxisLabel) ? DateTime.FromOADate(point.XValue).ToString("dd/MM") : point.AxisLabel) + "\n    " + point.YValues[0].ToString("#,##0", AppTheme.ViCulture) + " · " + share.ToString("P1", AppTheme.ViCulture),
                        Font = AppTheme.Font(9 * zoom),
                        ForeColor = point.Color,
                        Tag = point.Color,
                        Margin = new Padding(0, 0, 0, UiSettings.Pixels(12))
                    };
                    legend.Controls.Add(label);
                }
            }
        }

        // Cửa sổ phóng to biểu đồ chi tiết kèm bảng cột ngày thể hiện mốc thời gian cụ thể ở trên
        private void ShowExpandedChartDialog(string sectionKey)
        {
            string sectionTitle = sectionKey == "TOP5" ? "Top 5 sản phẩm bán chạy"
                : sectionKey == "DOANHTHU" ? "Doanh thu theo thời gian"
                : sectionKey == "VONNHAP" ? "Vốn nhập hàng theo thời gian"
                : "Thống kê tồn kho & biến động nguyên liệu";

            using (var dlg = WorkflowDialogs.Dialog("🔍 Mở rộng biểu đồ · " + sectionTitle, new Size(1240, 780)))
            {
                dlg.MaximizeBox = true;
                dlg.FormBorderStyle = FormBorderStyle.Sizable;
                var root = Ui.Table(1, 3); root.RowStyles.Clear();
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 56));

                var topBar = new Panel { Dock = DockStyle.Fill };
                var titleLbl = Ui.Label(sectionTitle + "   (" + dtp_StartDate.Value.ToString("dd/MM/yyyy") + " – " + dtp_EndDate.Value.ToString("dd/MM/yyyy") + ")", 13.5F, true);
                titleLbl.Dock = DockStyle.Fill;

                var typeBar = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 310, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
                var bigChart = new Chart { Dock = DockStyle.Fill };
                bigChart.ChartAreas.Add(new ChartArea("Main"));
                bigChart.Series.Add(new Series(sectionTitle));
                bigChart.Legends.Add(new Legend("MainLegend"));

                var detailGrid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = true, Tag = "compact" };
                var datePivotGrid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = true, Tag = "compact" };

                var pivotTable = new DataTable();
                var detailTable = new DataTable();

                if (sectionKey == "DOANHTHU")
                {
                    pivotTable.Columns.Add("Chỉ tiêu / Mốc ngày", typeof(string));
                    var raw = model.RawDoanhThuNgay;
                    var dates = new List<DateTime>();
                    if (raw != null && raw.Count > 0) dates = raw.Select(x => x.Key.Date).Distinct().OrderBy(d => d).ToList();
                    else
                    {
                        for (DateTime d = dtp_StartDate.Value.Date; d <= dtp_EndDate.Value.Date && dates.Count < 14; d = d.AddDays(1))
                            dates.Add(d);
                    }
                    foreach (DateTime d in dates) pivotTable.Columns.Add(d.ToString("dd/MM/yyyy"), typeof(string));
                    pivotTable.Columns.Add("Tổng cộng", typeof(string));

                    var rowOrders = new object[pivotTable.Columns.Count];
                    var rowItems = new object[pivotTable.Columns.Count];
                    var rowMoney = new object[pivotTable.Columns.Count];
                    rowOrders[0] = "Số đơn thanh toán";
                    rowItems[0] = "Tổng số món bán";
                    rowMoney[0] = "Doanh thu (₫)";
                    int totalOrders = 0, totalItems = 0;
                    decimal sumMoney = 0;
                    for (int i = 0; i < dates.Count; i++)
                    {
                        int ordCount = 0, itemCount = 0;
                        if (model.DoanhThuChiTiet != null)
                        {
                            var dayRows = model.DoanhThuChiTiet.Rows.Cast<DataRow>().Where(r => Convert.ToDateTime(r["NgayLap"]).Date == dates[i]).ToList();
                            ordCount = dayRows.Count;
                            itemCount = dayRows.Sum(r => Convert.ToInt32(r["SoLuongMon"]));
                        }
                        decimal v = raw == null ? 0 : raw.Where(x => x.Key.Date == dates[i]).Sum(x => x.Value);
                        totalOrders += ordCount;
                        totalItems += itemCount;
                        sumMoney += v;
                        rowOrders[i + 1] = ordCount.ToString("#,##0", AppTheme.ViCulture);
                        rowItems[i + 1] = itemCount.ToString("#,##0", AppTheme.ViCulture);
                        rowMoney[i + 1] = WorkflowReceipt.FormatNumber(v);
                        bigChart.Series[0].Points.AddXY(dates[i].ToString("dd/MM/yyyy"), v);
                    }
                    rowOrders[pivotTable.Columns.Count - 1] = totalOrders.ToString("#,##0", AppTheme.ViCulture);
                    rowItems[pivotTable.Columns.Count - 1] = totalItems.ToString("#,##0", AppTheme.ViCulture);
                    rowMoney[pivotTable.Columns.Count - 1] = WorkflowReceipt.FormatNumber(sumMoney);
                    pivotTable.Rows.Add(rowOrders);
                    pivotTable.Rows.Add(rowItems);
                    pivotTable.Rows.Add(rowMoney);

                    detailTable.Columns.Add("Ngày", typeof(string));
                    detailTable.Columns.Add("Mã HĐ", typeof(string));
                    detailTable.Columns.Add("Nhân viên", typeof(string));
                    detailTable.Columns.Add("SL", typeof(int));
                    detailTable.Columns.Add("Thành tiền (₫)", typeof(decimal));
                    if (model.DoanhThuChiTiet != null && model.DoanhThuChiTiet.Rows.Count > 0)
                    {
                        foreach (DataRow r in model.DoanhThuChiTiet.Rows)
                            detailTable.Rows.Add(Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy"), Convert.ToString(r["MaHoaDon"]), Convert.ToString(r["TenNhanVien"]), Convert.ToInt32(r["SoLuongMon"]), Convert.ToDecimal(r["TongTien"]));
                    }
                    else
                    {
                        foreach (DateTime d in dates)
                            detailTable.Rows.Add(d.ToString("dd/MM/yyyy"), "-", "Doanh thu ngày", 0, raw == null ? 0 : raw.Where(x => x.Key.Date == d).Sum(x => x.Value));
                    }
                }
                else if (sectionKey == "VONNHAP")
                {
                    pivotTable.Columns.Add("Chỉ tiêu / Mốc ngày", typeof(string));
                    var raw = model.RawChiTienNgay;
                    var dates = new List<DateTime>();
                    if (raw != null && raw.Count > 0) dates = raw.Select(x => x.Key.Date).Distinct().OrderBy(d => d).ToList();
                    else
                    {
                        for (DateTime d = dtp_StartDate.Value.Date; d <= dtp_EndDate.Value.Date && dates.Count < 14; d = d.AddDays(1))
                            dates.Add(d);
                    }
                    foreach (DateTime d in dates) pivotTable.Columns.Add(d.ToString("dd/MM/yyyy"), typeof(string));
                    pivotTable.Columns.Add("Tổng cộng", typeof(string));

                    var rowReceipts = new object[pivotTable.Columns.Count];
                    var rowQty = new object[pivotTable.Columns.Count];
                    var rowCost = new object[pivotTable.Columns.Count];
                    rowReceipts[0] = "Số phiếu nhập";
                    rowQty[0] = "Tổng SL nhập";
                    rowCost[0] = "Vốn nhập hàng (₫)";
                    int totalReceipts = 0, totalQty = 0;
                    decimal sumCost = 0;
                    for (int i = 0; i < dates.Count; i++)
                    {
                        int pnCount = 0, qtyCount = 0;
                        if (model.ChiTienChiTiet != null)
                        {
                            var dayRows = model.ChiTienChiTiet.Rows.Cast<DataRow>().Where(r => Convert.ToDateTime(r["NgayNhap"]).Date == dates[i]).ToList();
                            pnCount = dayRows.Count;
                            qtyCount = dayRows.Sum(r => Convert.ToInt32(r["SoLuongNhap"]));
                        }
                        decimal v = raw == null ? 0 : raw.Where(x => x.Key.Date == dates[i]).Sum(x => x.Value);
                        totalReceipts += pnCount;
                        totalQty += qtyCount;
                        sumCost += v;
                        rowReceipts[i + 1] = pnCount.ToString("#,##0", AppTheme.ViCulture);
                        rowQty[i + 1] = qtyCount.ToString("#,##0", AppTheme.ViCulture);
                        rowCost[i + 1] = WorkflowReceipt.FormatNumber(v);
                        bigChart.Series[0].Points.AddXY(dates[i].ToString("dd/MM/yyyy"), v);
                    }
                    rowReceipts[pivotTable.Columns.Count - 1] = totalReceipts.ToString("#,##0", AppTheme.ViCulture);
                    rowQty[pivotTable.Columns.Count - 1] = totalQty.ToString("#,##0", AppTheme.ViCulture);
                    rowCost[pivotTable.Columns.Count - 1] = WorkflowReceipt.FormatNumber(sumCost);
                    pivotTable.Rows.Add(rowReceipts);
                    pivotTable.Rows.Add(rowQty);
                    pivotTable.Rows.Add(rowCost);

                    detailTable.Columns.Add("Ngày", typeof(string));
                    detailTable.Columns.Add("Mã PN", typeof(string));
                    detailTable.Columns.Add("Nhà cung cấp", typeof(string));
                    detailTable.Columns.Add("SL", typeof(int));
                    detailTable.Columns.Add("Thành tiền (₫)", typeof(decimal));
                    if (model.ChiTienChiTiet != null && model.ChiTienChiTiet.Rows.Count > 0)
                    {
                        foreach (DataRow r in model.ChiTienChiTiet.Rows)
                            detailTable.Rows.Add(Convert.ToDateTime(r["NgayNhap"]).ToString("dd/MM/yyyy"), Convert.ToString(r["MaPhieuNhap"]), Convert.ToString(r["TenNhaCungCap"]), Convert.ToInt32(r["SoLuongNhap"]), Convert.ToDecimal(r["TongTien"]));
                    }
                    else
                    {
                        foreach (DateTime d in dates)
                            detailTable.Rows.Add(d.ToString("dd/MM/yyyy"), "-", "Vốn nhập ngày", 0, raw == null ? 0 : raw.Where(x => x.Key.Date == d).Sum(x => x.Value));
                    }
                }
                else if (sectionKey == "TOP5")
                {
                    pivotTable.Columns.Add("Mặt hàng / Mốc ngày", typeof(string));
                    var dates = new List<DateTime>();
                    if (model.TopSPTheoNgay != null && model.TopSPTheoNgay.Rows.Count > 0)
                        dates = model.TopSPTheoNgay.Rows.Cast<DataRow>().Select(r => Convert.ToDateTime(r["NgayBan"]).Date).Distinct().OrderBy(d => d).ToList();
                    if (dates.Count == 0) dates.Add(dtp_EndDate.Value.Date);
                    foreach (DateTime d in dates) pivotTable.Columns.Add(d.ToString("dd/MM/yyyy"), typeof(string));
                    pivotTable.Columns.Add("Tổng SL", typeof(string));
                    pivotTable.Columns.Add("Doanh thu (₫)", typeof(string));

                    foreach (var sp in model.ListTopSP)
                    {
                        var rVals = new object[pivotTable.Columns.Count];
                        rVals[0] = sp.Key;
                        decimal sumSpMoney = 0;
                        for (int i = 0; i < dates.Count; i++)
                        {
                            int sl = 0;
                            if (model.TopSPTheoNgay != null)
                            {
                                var matching = model.TopSPTheoNgay.Rows.Cast<DataRow>()
                                    .Where(r => Convert.ToString(r["TenSanPham"]) == sp.Key && Convert.ToDateTime(r["NgayBan"]).Date == dates[i]).ToList();
                                sl = matching.Sum(r => Convert.ToInt32(r["SoLuong"]));
                                sumSpMoney += matching.Sum(r => Convert.ToDecimal(r["ThanhTien"]));
                            }
                            rVals[i + 1] = sl.ToString("#,##0", AppTheme.ViCulture);
                        }
                        rVals[pivotTable.Columns.Count - 2] = sp.Value.ToString("#,##0", AppTheme.ViCulture);
                        rVals[pivotTable.Columns.Count - 1] = WorkflowReceipt.FormatNumber(sumSpMoney);
                        pivotTable.Rows.Add(rVals);
                        bigChart.Series[0].Points.AddXY(sp.Key, sp.Value);
                    }

                    detailTable.Columns.Add("Ngày", typeof(string));
                    detailTable.Columns.Add("Mặt hàng", typeof(string));
                    detailTable.Columns.Add("SL", typeof(int));
                    detailTable.Columns.Add("Thành tiền (₫)", typeof(decimal));
                    if (model.TopSPTheoNgay != null)
                    {
                        foreach (DataRow r in model.TopSPTheoNgay.Rows)
                            detailTable.Rows.Add(Convert.ToDateTime(r["NgayBan"]).ToString("dd/MM/yyyy"), Convert.ToString(r["TenSanPham"]), Convert.ToInt32(r["SoLuong"]), Convert.ToDecimal(r["ThanhTien"]));
                    }
                }
                else
                {
                    pivotTable.Columns.Add("Mã NL", typeof(string));
                    pivotTable.Columns.Add("Nguyên liệu", typeof(string));
                    pivotTable.Columns.Add("Xuất xứ", typeof(string));
                    pivotTable.Columns.Add("Nhập trong kỳ", typeof(string));
                    pivotTable.Columns.Add("Tồn hiện tại", typeof(string));
                    pivotTable.Columns.Add("Trạng thái", typeof(string));

                    detailTable.Columns.Add("Ngày nhập", typeof(string));
                    detailTable.Columns.Add("Nguyên liệu", typeof(string));
                    detailTable.Columns.Add("Nhập kỳ", typeof(int));
                    detailTable.Columns.Add("Tồn kho", typeof(int));
                    detailTable.Columns.Add("Trạng thái", typeof(string));

                    if (model.TonKhoDayDu != null)
                    {
                        foreach (DataRow r in model.TonKhoDayDu.Rows)
                        {
                            string ma = Convert.ToString(r["MaNguyenLieu"]);
                            string ten = Convert.ToString(r["TenNguyenLieu"]);
                            string xx = Convert.ToString(r["XuatXu"]);
                            int nhap = Convert.ToInt32(r["NhapTrongKy"]);
                            int ton = Convert.ToInt32(r["SoLuongTon"]);
                            string ngayGanNhat = r.IsNull("NgayNhapGanNhat") ? dtp_EndDate.Value.ToString("dd/MM/yyyy") : Convert.ToDateTime(r["NgayNhapGanNhat"]).ToString("dd/MM/yyyy");
                            string st = ton <= 0 ? "Hết hàng" : ton <= 10 ? "Sắp hết" : "Đủ dùng";
                            pivotTable.Rows.Add(ma, ten, xx, nhap.ToString("#,##0", AppTheme.ViCulture), ton.ToString("#,##0", AppTheme.ViCulture), st);
                            detailTable.Rows.Add(ngayGanNhat, ten, nhap, ton, st);
                            bigChart.Series[0].Points.AddXY(ten, ton);
                        }
                    }
                }

                Action<SeriesChartType> applyBigType = t =>
                {
                    var s = bigChart.Series[0];
                    s.ChartType = t;
                    bool pie = t == SeriesChartType.Doughnut || t == SeriesChartType.Pie;
                    s.IsValueShownAsLabel = true;
                    s.Label = pie ? "#VALY{#,##0} (#PERCENT{P0})" : "#VALY{#,##0}";
                    s.LegendText = pie ? "#VALX: #VALY{#,##0} (#PERCENT{P0})" : s.Name;
                    s["PieLabelStyle"] = "Inside";
                    s["DoughnutRadius"] = "58";
                    s.Color = pie ? Color.Empty : sectionKey == "VONNHAP" ? Color.FromArgb(55, 163, 146) : AppTheme.Accent;
                    bigChart.ChartAreas[0].AxisX.Enabled = pie ? AxisEnabled.False : AxisEnabled.True;
                    bigChart.ChartAreas[0].AxisY.Enabled = pie ? AxisEnabled.False : AxisEnabled.True;
                    bigChart.ChartAreas[0].AxisX.Interval = 1;
                    bigChart.Legends[0].Enabled = pie;
                    AppTheme.StyleChart(bigChart);
                };

                foreach (var pair in new[] { new KeyValuePair<string, SeriesChartType>("Cột", SeriesChartType.Column), new KeyValuePair<string, SeriesChartType>("Miền", SeriesChartType.SplineArea), new KeyValuePair<string, SeriesChartType>("Tròn", SeriesChartType.Doughnut) })
                {
                    var b = Ui.Button(pair.Key); b.Size = new Size(88, 36);
                    var chartType = pair.Value;
                    b.Click += (s, e) => applyBigType(chartType);
                    typeBar.Controls.Add(b);
                }
                topBar.Controls.Add(titleLbl);
                topBar.Controls.Add(typeBar);
                root.Controls.Add(topBar, 0, 0);

                if (pivotTable.Columns.Count > 7) datePivotGrid.Tag = "scrollgrid";
                datePivotGrid.DataSource = pivotTable;
                root.Controls.Add(Ui.Card("Bảng mốc thời gian & cột ngày cụ thể (" + dtp_StartDate.Value.ToString("dd/MM/yyyy") + " – " + dtp_EndDate.Value.ToString("dd/MM/yyyy") + ")", datePivotGrid), 0, 1);

                var bottomSplit = Ui.Table(2, 1);
                bottomSplit.ColumnStyles[0].Width = 46; bottomSplit.ColumnStyles[1].Width = 54;
                detailGrid.DataSource = detailTable;

                Action formatModalGrids = () =>
                {
                    if (datePivotGrid.Columns.Count > 0)
                    {
                        if (Convert.ToString(datePivotGrid.Tag) == "scrollgrid")
                        {
                            datePivotGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                            datePivotGrid.Columns[0].Width = 175;
                            for (int i = 1; i < datePivotGrid.Columns.Count; i++)
                            {
                                datePivotGrid.Columns[i].Width = 108;
                                datePivotGrid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                        }
                        else
                        {
                            datePivotGrid.Columns[0].FillWeight = 145;
                            datePivotGrid.Columns[0].MinimumWidth = 120;
                            for (int i = 1; i < datePivotGrid.Columns.Count; i++)
                            {
                                datePivotGrid.Columns[i].FillWeight = 90;
                                datePivotGrid.Columns[i].MinimumWidth = 85;
                                if (sectionKey != "TONKHO" || i == 3 || i == 4)
                                    datePivotGrid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                        }
                    }

                    foreach (DataGridViewColumn col in detailGrid.Columns)
                    {
                        string h = col.HeaderText ?? col.Name;
                        if (h.StartsWith("Ngày"))
                        {
                            col.FillWeight = 96;
                            col.MinimumWidth = 96;
                        }
                        else if (h.StartsWith("Mã"))
                        {
                            col.FillWeight = 74;
                            col.MinimumWidth = 70;
                        }
                        else if (h == "SL" || h == "Nhập kỳ" || h == "Tồn kho")
                        {
                            col.FillWeight = 62;
                            col.MinimumWidth = 58;
                            col.DefaultCellStyle.Format = "#,##0";
                            col.DefaultCellStyle.FormatProvider = AppTheme.ViCulture;
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                        else if (h.Contains("Thành tiền") || h.Contains("Tổng tiền") || h.Contains("₫"))
                        {
                            col.FillWeight = 118;
                            col.MinimumWidth = 112;
                            col.DefaultCellStyle.Format = "#,##0";
                            col.DefaultCellStyle.FormatProvider = AppTheme.ViCulture;
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                        else if (h == "Trạng thái")
                        {
                            col.FillWeight = 88;
                            col.MinimumWidth = 82;
                        }
                        else
                        {
                            col.FillWeight = 150;
                            col.MinimumWidth = 120;
                        }
                    }
                };

                datePivotGrid.DataBindingComplete += (s, e) => formatModalGrids();
                detailGrid.DataBindingComplete += (s, e) => formatModalGrids();

                bottomSplit.Controls.Add(Ui.Card("Biểu đồ chi tiết", bigChart), 0, 0);
                bottomSplit.Controls.Add(Ui.Card("Dữ liệu chi tiết theo ngày", detailGrid), 1, 0);
                root.Controls.Add(bottomSplit, 0, 2);

                dlg.Controls.Add(root);
                WorkflowDialogs.Ready(dlg);
                applyBigType(sectionKey == "TOP5" ? SeriesChartType.Doughnut : SeriesChartType.Column);
                AppTheme.Apply(datePivotGrid);
                AppTheme.Apply(detailGrid);
                formatModalGrids();
                dlg.ShowDialog(this);
            }
        }

        private void ShowBackupRestoreDialog()
        {
            using (var dlg = WorkflowDialogs.Dialog("Sao lưu & Phục hồi Cơ sở dữ liệu", new Size(560, 290)))
            {
                var layout = Ui.Table(1, 3); layout.RowStyles.Clear();
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                var desc = Ui.Label("Sao lưu toàn bộ 14 bảng dữ liệu của hệ thống ra tệp an toàn hoặc phục hồi lại dữ liệu khi cần thiết (chỉ dành cho Quản lý).", 11, false, "muted");
                desc.Dock = DockStyle.Fill;
                layout.Controls.Add(desc, 0, 0);
                var actions = Ui.Table(2, 1);
                var btnBackup = Ui.Button("Sao lưu dữ liệu (Backup)", "primary"); btnBackup.Dock = DockStyle.Fill;
                btnBackup.Click += (s, e) =>
                {
                    try
                    {
                        using (var sfd = new SaveFileDialog { Filter = "Tệp sao lưu Cối Xay Gió (*.xml)|*.xml", FileName = "SaoLuu_CoiXayGio_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xml" })
                        {
                            if (sfd.ShowDialog(dlg) == DialogResult.OK)
                            {
                                WorkflowDAO.ExportBackup(sfd.FileName);
                                MessageBox.Show(dlg, "Đã sao lưu toàn bộ dữ liệu thành công!", "Sao lưu dữ liệu");
                            }
                        }
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };
                var btnRestore = Ui.Button("Phục hồi dữ liệu (Restore)"); btnRestore.Dock = DockStyle.Fill;
                btnRestore.Click += (s, e) =>
                {
                    try
                    {
                        using (var ofd = new OpenFileDialog { Filter = "Tệp sao lưu Cối Xay Gió (*.xml)|*.xml" })
                        {
                            if (ofd.ShowDialog(dlg) == DialogResult.OK && MessageBox.Show(dlg, "Phục hồi dữ liệu từ tệp đã chọn?", "Xác nhận phục hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                WorkflowDAO.ImportBackup(ofd.FileName);
                                loadData();
                                MessageBox.Show(dlg, "Đã phục hồi dữ liệu thành công!", "Phục hồi dữ liệu");
                            }
                        }
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };
                actions.Controls.Add(btnBackup, 0, 0); actions.Controls.Add(btnRestore, 1, 0);
                layout.Controls.Add(actions, 0, 1);
                var close = Ui.Button("Đóng"); close.Dock = DockStyle.Fill; close.DialogResult = DialogResult.Cancel;
                layout.Controls.Add(close, 0, 2);
                dlg.Controls.Add(layout); WorkflowDialogs.Ready(dlg);
                dlg.ShowDialog(this);
            }
        }

        private static string Money(decimal value) { return WorkflowReceipt.Money(value); }

        private void loadData()
        {
            if (dtp_StartDate.Value.Date > dtp_EndDate.Value.Date) { loadStatus.Text = "Ngày bắt đầu phải trước ngày kết thúc."; return; }
            try
            {
                model.LoadData(dtp_StartDate.Value.Date, dtp_EndDate.Value.Date);
                lb_SoDonHang.Text = model.SoDH.ToString("#,##0", AppTheme.ViCulture);
                lb_TongSoPhieuNhap.Text = model.SoPN.ToString("#,##0", AppTheme.ViCulture);
                lb_TongDoanhThu.Text = Money(model.TongDoanhThu);
                lb_TongChi.Text = Money(model.TongChiTien);
                lb_LoiNhuan.Text = Money(model.TongDoanhThu - model.TongChiTien);
                lb_SoNCC.Text = model.SoNCC.ToString("#,##0", AppTheme.ViCulture);
                lb_SoMatHang.Text = model.SoSanPham.ToString("#,##0", AppTheme.ViCulture);
                Bind(Chart_TinhHinhDoanhThu, model.ListDoanhThu, "Date", "TotalAmount");
                Bind(Chart_TinhHinhChi, model.ListChiTien, "Date", "TotalAmount");
                Bind(Chart_Top5SanPham, model.ListTopSP, "Key", "Value");
                dgv_NLSapHetHang.DataSource = model.ListNLSapHetHang;
                AppTheme.Apply(dgv_NLSapHetHang);
                if (dgv_NLSapHetHang.Columns.Count >= 2)
                {
                    dgv_NLSapHetHang.Columns[0].HeaderText = "Nguyên liệu";
                    dgv_NLSapHetHang.Columns[0].FillWeight = 76;
                    dgv_NLSapHetHang.Columns[0].MinimumWidth = 110;
                    dgv_NLSapHetHang.Columns[1].HeaderText = "Tồn";
                    dgv_NLSapHetHang.Columns[1].FillWeight = 24;
                    dgv_NLSapHetHang.Columns[1].MinimumWidth = 54;
                    dgv_NLSapHetHang.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgv_NLSapHetHang.Columns[1].DefaultCellStyle.Format = "#,##0";
                    dgv_NLSapHetHang.Columns[1].DefaultCellStyle.FormatProvider = AppTheme.ViCulture;
                }
                loadStatus.Text = (model.SoDH == 0 && model.SoPN == 0 ? "Không có giao dịch phát sinh · " : "")
                    + dtp_StartDate.Value.ToString("dd/MM/yyyy") + " – " + dtp_EndDate.Value.ToString("dd/MM/yyyy");
                RefreshChartStyles();
            }
            catch (SqlException)
            {
                loadStatus.Text = "Chưa kết nối được cơ sở dữ liệu.";
                foreach (Label empty in emptyStates.Values) { empty.Text = "Chưa tải được dữ liệu. Vui lòng thử lại."; empty.Visible = true; }
            }
        }

        private void Bind(Chart chart, object data, string x, string y)
        {
            chart.DataSource = data; chart.Series[0].XValueMember = x; chart.Series[0].YValueMembers = y; chart.DataBind();
            bool isEmpty = chart.Series[0].Points.Count == 0 || chart.Series[0].Points.All(p => p.YValues[0] == 0);
            emptyStates[chart].Visible = false;
            chart.Annotations.Clear();
            if (isEmpty)
                chart.Annotations.Add(new TextAnnotation { Text = "Không có dữ liệu phát sinh trong kỳ đã chọn", X = 5, Y = 30, Width = 90, Height = 30, Font = AppTheme.Font(10), ForeColor = AppTheme.Muted });
        }

        private void SetDateMenuButtonUI(object sender)
        {
            currentButton = (Button)sender;
            foreach (Button button in new[] { btn_Chon, btn_HomNay, btn_7NgayGanNhat, btn_30NgayGanNhat, btn_ThangNay })
                ((RoundedButton)button).Selected = button == currentButton;
            dtp_StartDate.Enabled = dtp_EndDate.Enabled = currentButton == btn_Chon;
            btn_OK.Visible = currentButton == btn_Chon;
            btn_OK.Tag = "highlight";
            AppTheme.Apply(btn_OK);
        }

        private void Range(object sender, DateTime start) { dtp_StartDate.Value = start; dtp_EndDate.Value = DateTime.Today; SetDateMenuButtonUI(sender); loadData(); }
        private void btn_HomNay_Click(object sender, EventArgs e) { Range(sender, DateTime.Today); }
        private void btn_7NgayGanNhat_Click(object sender, EventArgs e) { Range(sender, DateTime.Today.AddDays(-6)); }
        private void btn_30NgayGanNhat_Click(object sender, EventArgs e) { Range(sender, DateTime.Today.AddDays(-29)); }
        private void btn_ThangNay_Click(object sender, EventArgs e) { Range(sender, new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)); }
        private void btn_Chon_Click(object sender, EventArgs e) { SetDateMenuButtonUI(sender); }
        private void btn_OK_Click(object sender, EventArgs e) { loadData(); }
        private void lb_NgayBD_Click(object sender, EventArgs e) { if (currentButton == btn_Chon) dtp_StartDate.Focus(); }
        private void lb_NgayKT_Click(object sender, EventArgs e) { if (currentButton == btn_Chon) dtp_EndDate.Focus(); }
        private void dtp_StartDate_ValueChanged(object sender, EventArgs e) { lb_NgayBD.Text = dtp_StartDate.Text; }
        private void dtp_EndDate_ValueChanged(object sender, EventArgs e) { lb_NgayKT.Text = dtp_EndDate.Text; }
        private void frmDashboard_Load(object sender, EventArgs e) { }
        private void ptc_Back_Click(object sender, EventArgs e) { Close(); }
    }
}
