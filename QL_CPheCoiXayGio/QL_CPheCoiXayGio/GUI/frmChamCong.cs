using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmChamCong : Form
    {
        private readonly string role = Properties.Settings.Default.LoaiTK;
        private DataGridView history;
        private DataGridView scheduleGrid;
        private Label status;
        private Label liveClock;
        private Label liveDate;
        private Timer clockTimer;
        private ModernCheckBox completed;
        private TextBox txtGhiChu;

        public frmChamCong()
        {
            InitializeComponent();
            BuildAttendance();
            try { loadCaLam(); loadNhanVien(); }
            catch (SqlException) { status.Text = "Chưa tải được dữ liệu. Kiểm tra kết nối rồi mở lại Chấm công."; btnLuu.Enabled = false; }
        }

        private void BuildAttendance()
        {
            panel1.Controls.Clear(); panel1.Padding = new Padding(10);
            var layout = Ui.Table(2, 1); layout.ColumnStyles[0].Width = 52; layout.ColumnStyles[1].Width = 48;

            var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(24), Tag = "surface" };
            var fields = Ui.Table(1, 10); fields.RowStyles.Clear();
            foreach (int h in new[] { 48, 44, 32, 68, 32, 68, 32, 62, 92, 82 }) fields.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            fields.Controls.Add(Ui.Label("Chấm công sau ca làm", 20, true), 0, 0);
            fields.Controls.Add(Ui.Label("Kiểm tra lịch ca và xác nhận hoàn thành ca theo thời gian thực.", 10.5F, false, "muted"), 0, 1);
            fields.Controls.Add(Ui.Label("Tên nhân viên", 11, true), 0, 2);
            var employee = Ui.Field(cboNhanVien, 58); employee.Dock = DockStyle.Fill; fields.Controls.Add(employee, 0, 3);
            fields.Controls.Add(Ui.Label("Ca làm việc", 11, true), 0, 4);
            var shift = Ui.Field(cboMaCL, 58); shift.Dock = DockStyle.Fill; fields.Controls.Add(shift, 0, 5);

            fields.Controls.Add(Ui.Label("Ghi chú chấm công (tùy chọn)", 10.5F, true), 0, 6);
            txtGhiChu = new TextBox { MaxLength = 200 };
            Ui.Placeholder(txtGhiChu, "Ghi chú giờ vào/ra hoặc tình trạng ca làm…");
            var noteField = Ui.Field(txtGhiChu, 50); noteField.Dock = DockStyle.Fill; fields.Controls.Add(noteField, 0, 7);

            cboNhanVien.Font = cboMaCL.Font = AppTheme.Font(13.5F);
            cboNhanVien.ItemHeight = cboMaCL.ItemHeight = 34;
            cboNhanVien.SelectedIndexChanged += (s, e) => { completed.Checked = false; LoadHistory(); };
            cboMaCL.SelectedIndexChanged += (s, e) => completed.Checked = false;

            var checkContainer = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(6), Tag = "hero", HighlightBorder = true, Radius = 18, Margin = new Padding(0, 6, 0, 6) };
            completed = new ModernCheckBox
            {
                Name = "shiftCompleted",
                Text = "Đã kiểm tra lịch và hoàn thành ca đã chọn",
                Dock = DockStyle.Fill,
                AutoSize = false,
                Framed = true,
                SwitchScale = 1.3F,
                Font = AppTheme.Font(13F, FontStyle.Bold)
            };
            checkContainer.Controls.Add(completed);
            fields.Controls.Add(checkContainer, 0, 8);

            btnLuu.Text = "✓   CHẤM CÔNG"; btnLuu.Tag = "primary"; btnLuu.Font = AppTheme.Font(17, FontStyle.Bold); btnLuu.Dock = DockStyle.Fill; btnLuu.Margin = new Padding(0, 8, 0, 6);
            fields.Controls.Add(btnLuu, 0, 9);

            status = Ui.Label("Danh sách hiển thị nhân viên đang làm việc theo chức vụ.", 10, false, "muted");
            status.Dock = DockStyle.Fill; status.TextAlign = ContentAlignment.TopLeft;
            fields.Controls.Add(status, 0, 10);
            card.Controls.Add(fields);

            var right = Ui.Table(1, 3);
            right.RowStyles.Clear();
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 168));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 58));

            var dateCard = new RoundedPanel { Dock = DockStyle.Fill, Tag = "hero", HighlightBorder = true, Margin = new Padding(0, 0, 0, 10), Padding = new Padding(20, 14, 20, 14) };
            var clockTable = Ui.Table(1, 3); clockTable.RowStyles.Clear();
            clockTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            clockTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            clockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var dayLabel = Ui.Label("Thời gian thực ngoài đời thực (Chuẩn Việt Nam 00:00–24:00 · Cố định)", 10F, true, "muted");
            liveClock = new Label { Name = "liveClock", Dock = DockStyle.Fill, Font = AppTheme.Font(23, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            liveDate = new Label { Name = "liveDate", Dock = DockStyle.Fill, Font = AppTheme.Font(14, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Tag = AppTheme.Accent };
            UpdateLiveClock();

            clockTimer = new Timer { Interval = 1000, Enabled = true };
            clockTimer.Tick += (s, e) => UpdateLiveClock();
            Disposed += (s, e) => { if (clockTimer != null) clockTimer.Dispose(); };

            clockTable.Controls.Add(dayLabel, 0, 0);
            clockTable.Controls.Add(liveClock, 0, 1);
            clockTable.Controls.Add(liveDate, 0, 2);
            dateCard.Controls.Add(clockTable);

            scheduleGrid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = true };
            history = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = true };

            var historyCard = Ui.Card("Lịch sử chấm công thực tế của nhân viên", history);
            if (role == "QL")
            {
                var adminBar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
                var btnAssign = Ui.Button("Phân lịch ca"); btnAssign.Size = new Size(146, 36);
                btnAssign.Click += (s, e) => ShowScheduleDialog();
                var btnVerify = Ui.Button("Kiểm tra / Duyệt công"); btnVerify.Size = new Size(184, 36);
                btnVerify.Click += (s, e) => VerifySelectedAttendance();
                adminBar.Controls.Add(btnAssign);
                adminBar.Controls.Add(btnVerify);
                historyCard.Controls.Add(adminBar);
            }

            right.Controls.Add(dateCard, 0, 0);
            right.Controls.Add(Ui.Card("Lịch phân ca dự kiến", scheduleGrid), 0, 1);
            right.Controls.Add(historyCard, 0, 2);

            layout.Controls.Add(card, 0, 0); layout.Controls.Add(right, 1, 0); panel1.Controls.Add(layout);
            Ui.Frame(this, panel1, "Chấm công", "Kiểm tra lịch, hoàn thành ca và ghi nhận chấm công theo giờ thực tế", minimumBodyHeight: 740);
        }

        private void UpdateLiveClock()
        {
            DateTime now = DateTime.Now;
            if (liveClock != null && !liveClock.IsDisposed)
                liveClock.Text = "Giờ: " + now.ToString("HH:mm:ss");
            if (liveDate != null && !liveDate.IsDisposed)
                liveDate.Text = "Ngày: " + now.ToString("dd/MM/yyyy");
        }

        private void loadNhanVien()
        {
            DataTable dt = role == "QL" ? NhanVienDAO.layDSNhanVienTheoTrangThai(false) : NhanVienDAO.layDSNhanVienTheoChucVu(role);
            cboNhanVien.DisplayMember = "TenNhanVien"; cboNhanVien.ValueMember = "MaNhanVien"; cboNhanVien.DataSource = dt;
            btnLuu.Enabled = cboNhanVien.Items.Count > 0 && cboMaCL.Items.Count > 0;
            if (cboNhanVien.Items.Count == 0) status.Text = "Chưa có nhân viên đang làm việc thuộc chức vụ này.";
            LoadHistory();
        }

        private void loadCaLam()
        {
            DataTable table = CaLamDAO.layDSCaLam(); table.Columns.Add("HienThi", typeof(string));
            foreach (DataRow row in table.Rows) row["HienThi"] = row["MaCaLam"] + "  ·  " + ShiftTime(row["GioBatDau"]) + " – " + ShiftTime(row["GioKetThuc"]);
            cboMaCL.DisplayMember = "HienThi"; cboMaCL.ValueMember = "MaCaLam"; cboMaCL.DataSource = table;
        }

        private static string ShiftTime(object value)
        {
            if (value is TimeSpan) return ((TimeSpan)value).ToString(@"hh\:mm");
            if (value is DateTime) return ((DateTime)value).ToString("HH:mm");
            return Convert.ToString(value);
        }

        private void LoadHistory()
        {
            if (history == null || cboNhanVien.SelectedValue == null || cboNhanVien.SelectedValue is DataRowView) return;
            try
            {
                string maNV = cboNhanVien.SelectedValue.ToString();
                var raw = DanhMucDAO.Read(@"SELECT ct.MaCaLam, ct.NgayLam, c.GioBatDau, c.GioKetThuc
                    FROM ChiTietCaLam ct LEFT JOIN CaLam c ON c.MaCaLam = ct.MaCaLam
                    WHERE ct.MaNhanVien = @id ORDER BY ct.NgayLam DESC, ct.MaCaLam ASC;", new SqlParameter("@id", maNV));

                var viewTable = new DataTable();
                viewTable.Columns.Add("MaCaLam", typeof(string));
                viewTable.Columns.Add("NgayLam", typeof(DateTime));
                viewTable.Columns.Add("GioThucTe", typeof(string));
                viewTable.Columns.Add("TrangThai", typeof(string));
                viewTable.Columns.Add("GhiChu", typeof(string));

                foreach (DataRow r in raw.Rows)
                {
                    string maCa = Convert.ToString(r["MaCaLam"]);
                    DateTime ngay = Convert.ToDateTime(r["NgayLam"]);
                    string shiftHours = ShiftTime(r["GioBatDau"]) + " - " + ShiftTime(r["GioKetThuc"]);
                    var meta = WorkflowMeta.GetAttendanceMeta(maCa, maNV, ngay);
                    string gio = meta != null ? ((string)meta.Attribute("GioVao") + " - " + (string)meta.Attribute("GioRa")) : shiftHours;
                    string tt = meta != null ? (string)meta.Attribute("TrangThai") : "Đã xác nhận";
                    string gc = meta != null ? (string)meta.Attribute("GhiChu") : "";
                    viewTable.Rows.Add(maCa, ngay, gio, tt, gc);
                }
                history.DataSource = viewTable;
                if (history.Columns.Count >= 5)
                {
                    history.Columns[0].HeaderText = "Ca làm";
                    history.Columns[1].HeaderText = "Ngày chấm";
                    history.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
                    history.Columns[2].HeaderText = "Giờ vào - ra";
                    history.Columns[3].HeaderText = "Trạng thái";
                    history.Columns[4].HeaderText = "Ghi chú";
                }
                AppTheme.Apply(history);

                var schedList = WorkflowMeta.GetSchedules(maNV)
                    .Select(x => new
                    {
                        MaCaLam = (string)x.Attribute("MaCa"),
                        NgayPhanCa = DateTime.Parse((string)x.Attribute("Ngay")).ToString("dd/MM/yyyy"),
                        GhiChu = (string)x.Attribute("GhiChu")
                    }).OrderByDescending(x => x.NgayPhanCa).ToList();
                scheduleGrid.DataSource = schedList;
                if (scheduleGrid.Columns.Count >= 3)
                {
                    scheduleGrid.Columns[0].HeaderText = "Ca được phân";
                    scheduleGrid.Columns[1].HeaderText = "Ngày làm dự kiến";
                    scheduleGrid.Columns[2].HeaderText = "Ghi chú phân ca";
                }
                AppTheme.Apply(scheduleGrid);
            }
            catch (SqlException) { status.Text = "Chưa tải được lịch sử chấm công."; }
        }

        private void ShowScheduleDialog()
        {
            if (cboNhanVien.SelectedValue == null || cboMaCL.SelectedValue == null) return;
            string maNV = Convert.ToString(cboNhanVien.SelectedValue);
            string tenNV = cboNhanVien.Text;
            string maCa = Convert.ToString(cboMaCL.SelectedValue);
            using (var dlg = WorkflowDialogs.Dialog("Phân lịch làm việc cho " + tenNV, new Size(480, 310)))
            {
                var tbl = Ui.Table(1, 4); tbl.RowStyles.Clear();
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
                tbl.Controls.Add(Ui.Label("Nhân viên: " + tenNV + " · Ca: " + maCa, 12, true), 0, 0);
                var dtp = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today, Dock = DockStyle.Fill, Font = AppTheme.Font(12) };
                tbl.Controls.Add(dtp, 0, 1);
                var note = new TextBox { Dock = DockStyle.Fill }; Ui.Placeholder(note, "Ghi chú phân ca…");
                tbl.Controls.Add(Ui.Field(note, 50), 0, 2);
                var save = Ui.Button("Lưu lịch phân ca", "primary"); save.Dock = DockStyle.Fill;
                save.Click += (s, e) => { WorkflowMeta.SaveSchedule(maNV, maCa, dtp.Value.Date, note.Text.Trim()); dlg.DialogResult = DialogResult.OK; };
                tbl.Controls.Add(save, 0, 3);
                dlg.Controls.Add(tbl); WorkflowDialogs.Ready(dlg);
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadHistory();
            }
        }

        private void VerifySelectedAttendance()
        {
            var row = CatalogEditor.Selected(history);
            if (row == null || cboNhanVien.SelectedValue == null) { MessageBox.Show("Chọn một dòng chấm công để kiểm tra/điều chỉnh.", "Chấm công"); return; }
            string maNV = Convert.ToString(cboNhanVien.SelectedValue);
            string maCa = Convert.ToString(row.Cells["MaCaLam"].Value);
            DateTime ngay = Convert.ToDateTime(row.Cells["NgayLam"].Value);
            string currentNote = Convert.ToString(row.Cells["GhiChu"].Value);
            string updated = WorkflowDialogs.Input(this, "Duyệt / Điều chỉnh công (" + maCa + " - " + ngay.ToString("dd/MM/yyyy") + ")", currentNote);
            if (updated != null)
            {
                string gio = Convert.ToString(row.Cells["GioThucTe"].Value);
                string[] parts = gio.Split('-');
                string vao = parts.Length > 0 ? parts[0].Trim() : "08:00";
                string ra = parts.Length > 1 ? parts[1].Trim() : DateTime.Now.ToString("HH:mm");
                WorkflowMeta.SaveAttendanceMeta(maCa, maNV, ngay, vao, ra, "Đã kiểm tra", updated);
                LoadHistory();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null || cboMaCL.SelectedValue == null) { status.Text = "Vui lòng chọn nhân viên và ca làm."; return; }
            if (!completed.Checked) { status.Text = "Kiểm tra lịch và gạt nút xác nhận đã hoàn thành ca đã chọn."; return; }
            btnLuu.Enabled = false;
            try
            {
                DateTime now = DateTime.Now;
                string maNV = Convert.ToString(cboNhanVien.SelectedValue);
                string maCa = Convert.ToString(cboMaCL.SelectedValue);
                string empRole = role == "QL" ? NhanVienDAO.layMaChucVu(maNV) : role;
                bool saved = WorkflowDAO.CompleteShift(maCa, maNV, empRole, now.Date, now, txtGhiChu != null ? txtGhiChu.Text.Trim() : "");
                status.Text = saved
                    ? "✓ Đã chấm công lúc " + now.ToString("HH:mm:ss dd/MM/yyyy") + " cho " + cboNhanVien.Text + "."
                    : "Nhân viên đã chấm công ca này trong ngày hôm nay (" + now.ToString("dd/MM/yyyy") + ").";
                completed.Checked = false;
                if (txtGhiChu != null) txtGhiChu.Clear();
                LoadHistory();
            }
            catch (Exception ex) { status.Text = ex is SqlException ? "Không thể lưu chấm công. Kiểm tra kết nối và thông tin nhân viên." : ex.Message; }
            finally { btnLuu.Enabled = cboNhanVien.Items.Count > 0 && cboMaCL.Items.Count > 0; }
        }
    }
}
