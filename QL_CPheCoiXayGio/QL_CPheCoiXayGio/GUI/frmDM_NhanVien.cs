using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using System;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmDM_NhanVien : Form
    {
        public Panel pnNhanVien;
        private bool refreshing;
        private readonly CheckBox showFormerEmployees;

        public frmDM_NhanVien()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            showFormerEmployees = (CheckBox)Controls.Find("showFormerEmployees", true)[0];
            showFormerEmployees.CheckedChanged += (s, e) =>
            {
                if (refreshing) return;
                try { RefreshEmployees(); }
                catch (Exception error) { CatalogEditor.Error("tải danh sách nhân viên", error); }
            };
            btnXoa.Text = "Nghỉ việc";
            txtMaNV.ReadOnly = true;
            txtTenNV.MaxLength = txtDiaChi.MaxLength = 200;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionChanged += (s, e) => ShowSelectedEmployee();
            dtpNgaySinh.ShowCheckBox = dtpNgayVaoLam.ShowCheckBox = true;
            btnSua.Enabled = btnXoa.Enabled = false;
        }

        private void ClearDetails()
        {
            txtTenNV.Clear(); txtDiaChi.Clear();
            cboChucVu.SelectedIndex = -1;
            rdoNam.Checked = rdoNu.Checked = false;
            dtpNgaySinh.Value = dtpNgayVaoLam.Value = dtpNgayNghiLam.Value = DateTime.Today;
            dtpNgaySinh.Checked = false; dtpNgayVaoLam.Checked = true;
            cbNghiLam.Checked = false; pnNghiLam.Visible = false;
        }

        private static void SetDate(DateTimePicker picker, object value)
        {
            picker.Checked = value != null && value != DBNull.Value;
            picker.Value = picker.Checked ? Convert.ToDateTime(value) : DateTime.Today;
        }

        private void ShowSelectedEmployee()
        {
            if (refreshing) return;
            var row = CatalogEditor.Selected(dgvNhanVien);
            btnSua.Enabled = btnXoa.Enabled = row != null;
            if (row == null) { txtMaNV.Clear(); ClearDetails(); return; }
            txtMaNV.Text = CatalogEditor.Value(row, "MaNhanVien");
            txtTenNV.Text = CatalogEditor.Value(row, "TenNhanVien");
            txtDiaChi.Text = CatalogEditor.Value(row, "DiaChi");
            cboChucVu.SelectedValue = CatalogEditor.Value(row, "MaChucVu");
            object gender = row.Cells["GioiTinh"].Value;
            rdoNam.Checked = gender != DBNull.Value && gender != null && Convert.ToBoolean(gender);
            rdoNu.Checked = gender != DBNull.Value && gender != null && !Convert.ToBoolean(gender);
            SetDate(dtpNgaySinh, row.Cells["NgaySinh"].Value);
            SetDate(dtpNgayVaoLam, row.Cells["NgayVaoLam"].Value);
            object end = row.Cells["NgayNghi"].Value;
            cbNghiLam.Checked = end != null && end != DBNull.Value;
            SetDate(dtpNgayNghiLam, end);
            pnNghiLam.Visible = cbNghiLam.Checked;
        }

        private void RefreshEmployees()
        {
            refreshing = true;
            try
            {
                dgvNhanVien.DataSource = NhanVienDAO.layDSNhanVienTheoTrangThai(showFormerEmployees.Checked);
                btnXoa.Text = showFormerEmployees.Checked ? "Khôi phục" : "Nghỉ việc";
                btnXoa.Tag = showFormerEmployees.Checked ? "primary" : "danger";
                AppTheme.Apply(btnXoa);
                string[] columns = { "MaNhanVien", "TenNhanVien", "NgaySinh", "GioiTinh", "DiaChi", "NgayVaoLam", "NgayNghi", "MaChucVu" };
                string[] titles = { "Mã nhân viên", "Tên nhân viên", "Ngày sinh", "Giới tính", "Địa chỉ", "Ngày vào làm", "Ngày nghỉ", "Chức vụ" };
                for (int i = 0; i < columns.Length; i++) dgvNhanVien.Columns[columns[i]].HeaderText = titles[i];
                CatalogEditor.Filter(dgvNhanVien, "TenNhanVien", txtTimKiem.Text);
                dgvNhanVien.ClearSelection(); dgvNhanVien.CurrentCell = null;
                btnSua.Enabled = btnXoa.Enabled = false;
                ClearDetails(); txtMaNV.Text = DanhMucDAO.NextCode("NhanVien");
            }
            finally { refreshing = false; }
        }

        private void frmDM_NhanVien_Load(object sender, EventArgs e)
        {
            try
            {
                cboChucVu.DisplayMember = "TenChucVu"; cboChucVu.ValueMember = "MaChucVu";
                cboChucVu.DataSource = DanhMucDAO.Read("SELECT MaChucVu,TenChucVu FROM ChucVu ORDER BY MaChucVu");
                RefreshEmployees();
            }
            catch (Exception ex) { CatalogEditor.Error("tải nhân viên", ex); }
        }

        private void SaveEmployee(bool editing)
        {
            var row = CatalogEditor.Selected(dgvNhanVien);
            if (editing && row == null) return;
            if (string.IsNullOrWhiteSpace(txtTenNV.Text) || cboChucVu.SelectedIndex < 0)
            { MessageBox.Show("Vui lòng nhập tên nhân viên và chọn chức vụ.", "Thiếu thông tin"); return; }
            try
            {
                string code = editing ? CatalogEditor.Value(row, "MaNhanVien") : null;
                bool? gender = rdoNam.Checked ? true : rdoNu.Checked ? (bool?)false : null;
                int count = DanhMucDAO.SaveEmployee(code, txtTenNV.Text.Trim(),
                    dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value.Date : null, gender, txtDiaChi.Text.Trim(),
                    dtpNgayVaoLam.Checked ? (DateTime?)dtpNgayVaoLam.Value.Date : null,
                    cbNghiLam.Checked ? (DateTime?)dtpNgayNghiLam.Value.Date : null, Convert.ToString(cboChucVu.SelectedValue));
                if (count > 0) showFormerEmployees.Checked = cbNghiLam.Checked && dtpNgayNghiLam.Value.Date <= DateTime.Today;
                RefreshEmployees();
                MessageBox.Show(count > 0 ? "Đã lưu nhân viên." : "Nhân viên này không còn trong danh sách.", "Thông báo");
            }
            catch (Exception ex) { CatalogEditor.Error("lưu nhân viên", ex); }
        }

        private void btnThem_Click(object sender, EventArgs e) { SaveEmployee(false); }
        private void btnSua_Click(object sender, EventArgs e) { SaveEmployee(true); }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var row = CatalogEditor.Selected(dgvNhanVien);
            if (row == null) return;
            try
            {
                bool retiring = !showFormerEmployees.Checked;
                int count = DanhMucDAO.SetEmployeeEmployment(CatalogEditor.Value(row, "MaNhanVien"), retiring);
                RefreshEmployees();
                MessageBox.Show(count > 0
                    ? retiring ? "Đã ghi nhận nhân viên nghỉ việc. Hồ sơ, giao dịch và tiền lương vẫn được giữ." : "Đã khôi phục nhân viên về danh sách đang làm việc."
                    : "Trạng thái nhân viên đã thay đổi. Vui lòng chọn lại trong danh sách.", "Thông báo");
            }
            catch (Exception ex) { CatalogEditor.Error("cập nhật trạng thái nhân viên", ex); }
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try { txtTimKiem.Clear(); RefreshEmployees(); txtTenNV.Focus(); }
            catch (Exception ex) { CatalogEditor.Error("làm mới nhân viên", ex); }
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        { CatalogEditor.Filter(dgvNhanVien, "TenNhanVien", txtTimKiem.Text); ShowSelectedEmployee(); }
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        { if (e.RowIndex >= 0) ShowSelectedEmployee(); }
        private void cbNghiLam_CheckedChanged(object sender, EventArgs e)
        { pnNghiLam.Visible = cbNghiLam.Checked; }
    }
}
