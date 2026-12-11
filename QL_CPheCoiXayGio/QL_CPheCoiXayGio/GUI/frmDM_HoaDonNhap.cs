using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmDM_HoaDonNhap : Form
    {
        public Panel pnPhieuNhap;

        public frmDM_HoaDonNhap()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            WorkflowDialogs.AddPrintButton(this, () =>
            {
                var row = CatalogEditor.Selected(dgvPhieuNhap);
                if (row == null) throw new InvalidOperationException("Chọn phiếu nhập cần xem/in.");
                return WorkflowDAO.ReadReceipt(true, Convert.ToString(row.Cells["MaPhieuNhap"].Value));
            });
        }

        private void BindImportTable(DataTable dt)
        {
            dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuNhap.RowHeadersVisible = false;
            dgvPhieuNhap.DataSource = dt;

            if (dgvPhieuNhap.Columns.Contains("MaPhieuNhap")) dgvPhieuNhap.Columns["MaPhieuNhap"].HeaderText = "Mã Phiếu Nhập";
            if (dgvPhieuNhap.Columns.Contains("NgayNhap"))
            {
                dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                dgvPhieuNhap.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvPhieuNhap.Columns.Contains("TongTien")) dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng Tiền (₫)";
            if (dgvPhieuNhap.Columns.Contains("MaNhaCungCap")) dgvPhieuNhap.Columns["MaNhaCungCap"].HeaderText = "Mã Nhà Cung Cấp";
            if (dgvPhieuNhap.Columns.Contains("MaNhanVien")) dgvPhieuNhap.Columns["MaNhanVien"].HeaderText = "Mã Nhân Viên";
            AppTheme.Apply(dgvPhieuNhap);
        }

        private void loadDataGridViewPhieuNhap()
        {
            DataTable dt = DanhMucDAO.Read("SELECT MaPhieuNhap, NgayNhap, TongTien, MaNhaCungCap, MaNhanVien FROM PhieuNhap ORDER BY NgayNhap DESC, MaPhieuNhap DESC;");
            BindImportTable(dt);
        }

        private void loadDataGridViewCTPN(string maPhieuNhap)
        {
            DataTable dt = DanhMucDAO.Read(
                "SELECT ct.MaPhieuNhap, ct.MaNguyenLieu, nl.TenNguyenLieu, ct.SoLuong, ct.DonGia, ct.ThanhTien, ct.GhiChu FROM ChiTietPhieuNhap ct LEFT JOIN NguyenLieu nl ON nl.MaNguyenLieu = ct.MaNguyenLieu WHERE ct.MaPhieuNhap = @id;",
                new SqlParameter("@id", SqlDbType.VarChar, 10) { Value = maPhieuNhap });
            dgvCTPN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCTPN.RowHeadersVisible = false;
            dgvCTPN.DataSource = dt;

            if (dgvCTPN.Columns.Contains("MaPhieuNhap")) dgvCTPN.Columns["MaPhieuNhap"].HeaderText = "Mã Phiếu Nhập";
            if (dgvCTPN.Columns.Contains("MaNguyenLieu")) dgvCTPN.Columns["MaNguyenLieu"].HeaderText = "Mã Nguyên Liệu";
            if (dgvCTPN.Columns.Contains("TenNguyenLieu")) dgvCTPN.Columns["TenNguyenLieu"].HeaderText = "Tên Nguyên Liệu";
            if (dgvCTPN.Columns.Contains("SoLuong")) dgvCTPN.Columns["SoLuong"].HeaderText = "Số Lượng";
            if (dgvCTPN.Columns.Contains("DonGia")) dgvCTPN.Columns["DonGia"].HeaderText = "Đơn Giá (₫)";
            if (dgvCTPN.Columns.Contains("ThanhTien")) dgvCTPN.Columns["ThanhTien"].HeaderText = "Thành Tiền (₫)";
            if (dgvCTPN.Columns.Contains("GhiChu")) dgvCTPN.Columns["GhiChu"].HeaderText = "Ghi Chú";
            AppTheme.Apply(dgvCTPN);
        }

        private void frmDM_HoaDonNhap_Load(object sender, EventArgs e)
        {
            loadDataGridViewPhieuNhap();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dtpNgayNhap.Value.Date;
            DataTable dt = DanhMucDAO.Read(
                "SELECT MaPhieuNhap, NgayNhap, TongTien, MaNhaCungCap, MaNhanVien FROM PhieuNhap WHERE CAST(NgayNhap AS DATE) = @date ORDER BY NgayNhap DESC;",
                new SqlParameter("@date", SqlDbType.Date) { Value = selectedDate });
            BindImportTable(dt);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            loadDataGridViewPhieuNhap();
            dgvCTPN.DataSource = null;
            dgvCTPN.Rows.Clear();
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuNhap.Rows[e.RowIndex];
                string maPhieuNhap = Convert.ToString(row.Cells["MaPhieuNhap"].Value);
                loadDataGridViewCTPN(maPhieuNhap);
            }
        }
    }
}
