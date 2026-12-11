using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmTinhLuong : Form
    {
        public Panel pn_TinhLuong;
        private PayrollQuote quote;
        private bool updatingDates;
        private readonly DateTimePicker dtpTuNgay;
        private readonly DateTimePicker dtpDenNgay;
        private readonly TextBox txtThuong;
        private readonly Label lbTrangThaiDuyet;
        private readonly Button btnDuyetLuong;

        public frmTinhLuong()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            dtpTuNgay = (DateTimePicker)Controls.Find("dtpTuNgay", true).First();
            dtpDenNgay = (DateTimePicker)Controls.Find("dtpDenNgay", true).First();
            txtThuong = (TextBox)Controls.Find("txtThuong", true).First();
            lbTrangThaiDuyet = (Label)Controls.Find("lbTrangThaiDuyet", true).First();
            btnDuyetLuong = (Button)Controls.Find("btnDuyetLuong", true).First();

            dtpTuNgay.ValueChanged += (s, e) => { if (!updatingDates) RefreshPayroll(true); };
            dtpDenNgay.ValueChanged += (s, e) => { if (!updatingDates) RefreshPayroll(true); };
            txtThuong.TextChanged += (s, e) =>
            {
                if (updatingDates || quote == null) return;
                int bonus;
                if (!Ui.ParseMoney(txtThuong.Text, out bonus) || bonus < 0) bonus = 0;
                quote.Bonus = bonus;
                lbTienLuong.Text = WorkflowReceipt.FormatNumber(quote.Total);
            };
            btnDuyetLuong.Click += btnDuyetLuong_Click;

            var print = Ui.Button("Xem / In lương đã trả");
            print.Dock = DockStyle.Bottom;
            print.Height = 42;
            print.Click += (s, e) =>
            {
                try
                {
                    var row = CatalogEditor.Selected(dgvTinhLuong);
                    if (row == null) throw new InvalidOperationException("Chọn một bảng lương đã trả.");
                    WorkflowDialogs.Receipt(this, WorkflowDAO.ReadPayrollReceipt(Convert.ToString(row.Cells["MaBangLuong"].Value)));
                }
                catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
            };
            dgvTinhLuong.Parent.Controls.Add(print);
            loadNhanVien();
            RefreshPayroll(false);
        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNV.SelectedValue is string) RefreshPayroll(false);
        }

        private void loadNhanVien()
        {
            cboMaNV.DisplayMember = "MaNhanVien";
            cboMaNV.ValueMember = "MaNhanVien";
            cboMaNV.DataSource = NhanVien.LayDanhSachNhanVien();
        }

        private void RefreshPayroll(bool useCustomPeriod)
        {
            quote = null;
            btnThanhToan.Enabled = btnDuyetLuong.Enabled = false;
            if (!(cboMaNV.SelectedValue is string)) return;
            try
            {
                string code = Convert.ToString(cboMaNV.SelectedValue);
                if (useCustomPeriod)
                {
                    if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
                    {
                        updatingDates = true;
                        dtpDenNgay.Value = dtpTuNgay.Value.Date;
                        updatingDates = false;
                    }
                    quote = WorkflowDAO.GetPayroll(code, dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
                }
                else
                {
                    quote = WorkflowDAO.GetPayroll(code);
                    updatingDates = true;
                    dtpTuNgay.Value = quote.From <= quote.Through ? quote.From : DateTime.Today;
                    dtpDenNgay.Value = quote.Through;
                    txtThuong.Text = quote.Bonus > 0 ? WorkflowReceipt.FormatNumber(quote.Bonus) : "0";
                    updatingDates = false;
                }

                int currentBonus;
                if (useCustomPeriod && Ui.ParseMoney(txtThuong.Text, out currentBonus) && currentBonus >= 0)
                    quote.Bonus = currentBonus;

                lbTienLuong.Text = WorkflowReceipt.FormatNumber(quote.Total);
                lbPhuCap.Text = WorkflowReceipt.FormatNumber(quote.Allowance);
                lbTongGio.Text = quote.Hours.ToString();
                lbTenNV.Text = quote.EmployeeName;
                lbChucVu.Text = quote.Role + " (" + WorkflowReceipt.FormatNumber(quote.HourlyRate) + " ₫/giờ)";
                lbTrangThaiDuyet.Text = quote.Approved ? "Đã duyệt ✓" : (quote.Hours > 0 ? "Chờ duyệt" : "Chưa có ca");

                dgvCaLam.DataSource = DanhMucDAO.Read(
                    "SELECT ct.MaCaLam,ct.NgayLam,c.GioBatDau,c.GioKetThuc,c.TongGio FROM ChiTietCaLam ct JOIN CaLam c ON c.MaCaLam=ct.MaCaLam WHERE ct.MaNhanVien=@id AND ct.NgayLam>=@from AND ct.NgayLam<=@to ORDER BY ct.NgayLam DESC;",
                    new SqlParameter("@id", code), new SqlParameter("@from", quote.From), new SqlParameter("@to", quote.Through));
                dgvTinhLuong.DataSource = BangLuong.LayDSBangLuong().Where(item => item.MaNhanVien == code).OrderByDescending(item => item.ThoiGianTraLuong).ToList();

                string[] shiftNames = { "Mã ca", "Ngày làm", "Bắt đầu", "Kết thúc", "Giờ làm" };
                for (int i = 0; i < dgvCaLam.Columns.Count; i++)
                {
                    dgvCaLam.Columns[i].HeaderText = shiftNames[i];
                    if (i == 1) dgvCaLam.Columns[i].DefaultCellStyle.Format = "dd/MM/yyyy";
                    if (i == 2 || i == 3) dgvCaLam.Columns[i].DefaultCellStyle.Format = @"hh\:mm";
                }
                if (dgvTinhLuong.Columns.Contains("MaBangLuong")) dgvTinhLuong.Columns["MaBangLuong"].HeaderText = "Mã BL";
                if (dgvTinhLuong.Columns.Contains("MaNhanVien")) dgvTinhLuong.Columns["MaNhanVien"].Visible = false;
                if (dgvTinhLuong.Columns.Contains("ThoiGianTraLuong"))
                {
                    dgvTinhLuong.Columns["ThoiGianTraLuong"].HeaderText = "Ngày trả lương";
                    dgvTinhLuong.Columns["ThoiGianTraLuong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvTinhLuong.Columns.Contains("TongGioLam")) dgvTinhLuong.Columns["TongGioLam"].HeaderText = "Tổng giờ";
                if (dgvTinhLuong.Columns.Contains("Luong")) dgvTinhLuong.Columns["Luong"].HeaderText = "Tiền lương (₫)";

                bool canPay = quote.Hours > 0 && quote.HourlyRate > 0;
                btnDuyetLuong.Enabled = canPay;
                btnThanhToan.Enabled = canPay;
                AppTheme.Apply(dgvCaLam);
                AppTheme.Apply(dgvTinhLuong);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private void btnDuyetLuong_Click(object sender, EventArgs e)
        {
            try
            {
                if (quote == null || quote.Hours <= 0) throw new InvalidOperationException("Chưa có ca làm trong kỳ để duyệt lương.");
                WorkflowDAO.ApprovePayroll(quote);
                lbTrangThaiDuyet.Text = "Đã duyệt ✓";
                MessageBox.Show(this, "Đã duyệt bảng lương kỳ " + quote.From.ToString("dd/MM/yyyy") + " - " + quote.Through.ToString("dd/MM/yyyy")
                    + " cho nhân viên " + quote.EmployeeName + ".\nTổng thực nhận: " + WorkflowReceipt.Money(quote.Total), "Duyệt bảng lương", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            btnThanhToan.Enabled = false;
            try
            {
                if (quote == null || quote.Hours <= 0) throw new InvalidOperationException("Không có ca chưa trả lương. Bỏ qua thanh toán.");
                var draft = WorkflowDAO.PayrollReceipt(quote);
                draft.Note += "\nKiểm tra đã chấm công đủ các ca đến hết ngày này. Sau khi chốt lương, không thể ghi thêm ca vào kỳ đã trả.";
                if (!WorkflowDialogs.Receipt(this, draft, "Bảng lương đúng →")) return;
                if (!WorkflowDialogs.Check(this, "Thanh toán lương", "Nhân viên: " + quote.EmployeeName + "\nTiền lương: " + WorkflowReceipt.Money(quote.Total) + "\nChỉ xác nhận sau khi đã thanh toán cho nhân viên.", "Đã kiểm tra đủ ca và thanh toán lương")) return;
                var receipt = WorkflowDAO.PayPayroll(quote, true);
                RefreshPayroll(false);
                WorkflowDialogs.Receipt(this, receipt, null, true);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); RefreshPayroll(false); }
            finally { btnThanhToan.Enabled = quote != null && quote.Hours > 0 && quote.HourlyRate > 0; }
        }
    }
}
