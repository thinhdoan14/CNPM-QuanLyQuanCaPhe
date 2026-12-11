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
    public partial class frmDM_HoaDonBan : Form
    {
        public Panel pnHoaDon;

        public frmDM_HoaDonBan()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            WorkflowDialogs.AddPrintButton(this, () =>
            {
                var row = CatalogEditor.Selected(dgvHoaDon);
                if (row == null) throw new InvalidOperationException("Chọn hóa đơn cần xem/in.");
                return WorkflowDAO.ReadReceipt(false, Convert.ToString(row.Cells["MaHoaDon"].Value));
            });

            var actions = Controls.Find("invoiceActions", true).OfType<FlowLayoutPanel>().FirstOrDefault();
            if (actions != null)
            {
                var btnPayPending = Ui.Button("Thanh toán đơn chờ", "highlight");
                btnPayPending.Size = new Size(168, 42);
                btnPayPending.Margin = new Padding(0, 0, 10, 0);
                btnPayPending.Click += btnPayPending_Click;

                var btnCancelInv = Ui.Button("Hủy hóa đơn", "danger");
                btnCancelInv.Size = new Size(138, 42);
                btnCancelInv.Margin = new Padding(0, 0, 10, 0);
                btnCancelInv.Click += btnCancelInv_Click;

                actions.Controls.Add(btnPayPending);
                actions.Controls.Add(btnCancelInv);
            }
        }

        private void BindInvoiceTable(DataTable raw)
        {
            if (!raw.Columns.Contains("Ban")) raw.Columns.Add("Ban", typeof(string));
            if (!raw.Columns.Contains("TrangThai")) raw.Columns.Add("TrangThai", typeof(string));
            foreach (DataRow r in raw.Rows)
            {
                string note = Convert.ToString(r["GhiChu"]);
                r["Ban"] = PaymentConfirmation.ExtractTable(note);
                r["TrangThai"] = PaymentConfirmation.ParseStatus(note);
            }
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.DataSource = raw;

            if (dgvHoaDon.Columns.Contains("MaHoaDon")) dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã Hóa Đơn";
            if (dgvHoaDon.Columns.Contains("Ban")) dgvHoaDon.Columns["Ban"].HeaderText = "Bàn / Phục Vụ";
            if (dgvHoaDon.Columns.Contains("TongTien")) dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng Tiền (₫)";
            if (dgvHoaDon.Columns.Contains("ThoiGianLap"))
            {
                dgvHoaDon.Columns["ThoiGianLap"].HeaderText = "Thời Gian Lập";
                dgvHoaDon.Columns["ThoiGianLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvHoaDon.Columns.Contains("MaNhanVien")) dgvHoaDon.Columns["MaNhanVien"].HeaderText = "Mã Nhân Viên";
            if (dgvHoaDon.Columns.Contains("TrangThai")) dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng Thái";
            if (dgvHoaDon.Columns.Contains("GhiChu")) dgvHoaDon.Columns["GhiChu"].HeaderText = "Ghi Chú";
            AppTheme.Apply(dgvHoaDon);
        }

        private void loadDataGridViewHoaDon()
        {
            DataTable dt = DanhMucDAO.Read("SELECT MaHoaDon, TongTien, ThoiGianLap, MaNhanVien, GhiChu FROM HoaDon ORDER BY ThoiGianLap DESC, MaHoaDon DESC;");
            BindInvoiceTable(dt);
        }

        private void loadDataGridViewCTHD(string maHoaDon)
        {
            DataTable dt = DanhMucDAO.Read(
                "SELECT ct.MaHoaDon, ct.MaSanPham, sp.TenSanPham, ct.SoLuong, ct.ThanhTien, ct.GhiChu FROM ChiTietHoaDon ct LEFT JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham WHERE ct.MaHoaDon = @id;",
                new SqlParameter("@id", SqlDbType.VarChar, 10) { Value = maHoaDon });
            dgvCTHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCTHD.RowHeadersVisible = false;
            dgvCTHD.DataSource = dt;

            if (dgvCTHD.Columns.Contains("MaHoaDon")) dgvCTHD.Columns["MaHoaDon"].HeaderText = "Mã Hóa Đơn";
            if (dgvCTHD.Columns.Contains("MaSanPham")) dgvCTHD.Columns["MaSanPham"].HeaderText = "Mã Sản Phẩm";
            if (dgvCTHD.Columns.Contains("TenSanPham")) dgvCTHD.Columns["TenSanPham"].HeaderText = "Tên Sản Phẩm";
            if (dgvCTHD.Columns.Contains("SoLuong")) dgvCTHD.Columns["SoLuong"].HeaderText = "Số Lượng";
            if (dgvCTHD.Columns.Contains("ThanhTien")) dgvCTHD.Columns["ThanhTien"].HeaderText = "Thành Tiền (₫)";
            if (dgvCTHD.Columns.Contains("GhiChu")) dgvCTHD.Columns["GhiChu"].HeaderText = "Ghi Chú";
            AppTheme.Apply(dgvCTHD);
        }

        private void frmDM_HoaDonBan_Load(object sender, EventArgs e)
        {
            loadDataGridViewHoaDon();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
                string maHoaDon = Convert.ToString(row.Cells["MaHoaDon"].Value);
                loadDataGridViewCTHD(maHoaDon);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dtpNgayLap.Value.Date;
            DataTable dt = DanhMucDAO.Read(
                "SELECT MaHoaDon, TongTien, ThoiGianLap, MaNhanVien, GhiChu FROM HoaDon WHERE CAST(ThoiGianLap AS DATE) = @date ORDER BY ThoiGianLap DESC;",
                new SqlParameter("@date", SqlDbType.Date) { Value = selectedDate });
            BindInvoiceTable(dt);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            loadDataGridViewHoaDon();
            dgvCTHD.DataSource = null;
            dgvCTHD.Rows.Clear();
        }

        private void btnPayPending_Click(object sender, EventArgs e)
        {
            try
            {
                var row = CatalogEditor.Selected(dgvHoaDon);
                if (row == null) throw new InvalidOperationException("Vui lòng chọn hóa đơn chờ thanh toán.");
                string status = Convert.ToString(row.Cells["TrangThai"].Value);
                if (status != "Chưa thanh toán") throw new InvalidOperationException("Chỉ áp dụng cho hóa đơn ở trạng thái Chưa thanh toán.");
                string code = Convert.ToString(row.Cells["MaHoaDon"].Value);
                int total = Convert.ToInt32(row.Cells["TongTien"].Value);
                string table = Convert.ToString(row.Cells["Ban"].Value);
                var payment = WorkflowDialogs.Payment(this, total);
                if (payment == null) return;
                payment.TableCode = table;
                var receipt = WorkflowDAO.PayPendingInvoice(code, payment);
                loadDataGridViewHoaDon();
                WorkflowDialogs.Receipt(this, receipt, null, true);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private void btnCancelInv_Click(object sender, EventArgs e)
        {
            try
            {
                var row = CatalogEditor.Selected(dgvHoaDon);
                if (row == null) throw new InvalidOperationException("Vui lòng chọn hóa đơn cần hủy.");
                string code = Convert.ToString(row.Cells["MaHoaDon"].Value);
                string status = Convert.ToString(row.Cells["TrangThai"].Value);
                if (status == "Đã hủy") throw new InvalidOperationException("Hóa đơn này đã được hủy trước đó.");
                string reason = WorkflowDialogs.Input(this, "Lý do hủy hóa đơn " + code, "Khách yêu cầu hủy");
                if (reason == null) return;
                WorkflowDAO.CancelInvoice(code, reason);
                loadDataGridViewHoaDon();
                MessageBox.Show(this, "Đã chuyển hóa đơn " + code + " sang trạng thái Đã hủy.", "Thông báo");
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }
    }
}
