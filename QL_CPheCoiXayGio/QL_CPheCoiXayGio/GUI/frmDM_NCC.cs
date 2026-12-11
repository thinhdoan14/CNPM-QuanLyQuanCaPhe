using QL_CaPhe.DAO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmDM_NCC : Form
    {
        private bool refreshing;
        public Panel pnNhaCungCap;
        private readonly ComboBox cboTrangThaiNCC;

        public frmDM_NCC()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            cboTrangThaiNCC = (ComboBox)Controls.Find("cboTrangThaiNCC", true).First();
            txtMaNCC.ReadOnly = true;
            txtTenNCC.MaxLength = txtDiaChi.MaxLength = 180;
            txtSDT.MaxLength = 12;
            txtEmail.MaxLength = 100;
            dgvNhaCungCap.MultiSelect = false;
            dgvNhaCungCap.SelectionChanged += (sender, e) => ShowSelectedSupplier();
            btnSua.Enabled = btnXoa.Enabled = false;
        }

        private DataGridViewRow SelectedSupplier()
        {
            return dgvNhaCungCap.SelectedRows.Count == 0 ? null : dgvNhaCungCap.SelectedRows[0];
        }

        private void ShowSelectedSupplier()
        {
            if (refreshing) return;
            var row = SelectedSupplier();
            btnSua.Enabled = btnXoa.Enabled = row != null;
            if (row == null)
            {
                txtMaNCC.Clear();
                ClearDetails();
                return;
            }
            txtMaNCC.Text = Convert.ToString(row.Cells["MaNhaCungCap"].Value);
            txtTenNCC.Text = Convert.ToString(row.Cells["TenNhaCungCap"].Value);
            txtSDT.Text = Convert.ToString(row.Cells["SoDienThoai"].Value);
            txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["DiaChi"].Value);
            string status = dgvNhaCungCap.Columns.Contains("TrangThai") ? Convert.ToString(row.Cells["TrangThai"].Value) : "Đang hợp tác";
            if (!string.IsNullOrWhiteSpace(status) && !cboTrangThaiNCC.Items.Contains(status)) cboTrangThaiNCC.Items.Add(status);
            cboTrangThaiNCC.SelectedItem = string.IsNullOrWhiteSpace(status) ? "Đang hợp tác" : status;
        }

        private void ClearDetails()
        {
            txtTenNCC.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            if (cboTrangThaiNCC.Items.Count > 0) cboTrangThaiNCC.SelectedIndex = 0;
        }

        private void RefreshSuppliers()
        {
            refreshing = true;
            try
            {
                dgvNhaCungCap.DataSource = NhaCungCapDAO.layDSNhaCungCap();
                dgvNhaCungCap.Columns["MaNhaCungCap"].HeaderText = "Mã nhà cung cấp";
                dgvNhaCungCap.Columns["TenNhaCungCap"].HeaderText = "Tên nhà cung cấp";
                dgvNhaCungCap.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                dgvNhaCungCap.Columns["Email"].HeaderText = "Email";
                dgvNhaCungCap.Columns["DiaChi"].HeaderText = "Địa chỉ";
                if (dgvNhaCungCap.Columns.Contains("TrangThai"))
                    dgvNhaCungCap.Columns["TrangThai"].HeaderText = "Trạng thái";
                FilterSuppliers();
                dgvNhaCungCap.ClearSelection();
                dgvNhaCungCap.CurrentCell = null;
                btnSua.Enabled = btnXoa.Enabled = false;
                ClearDetails();
                AutoNhapMaNCC();
            }
            finally { refreshing = false; }
        }

        private void AutoNhapMaNCC()
        {
            using (var connection = new SqlConnection(DBConnect.conStr))
            using (var command = new SqlCommand("pc_TimMaTiepTheo", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@table", SqlDbType.VarChar).Value = "NhaCungCap";
                command.Parameters.Add("@id", SqlDbType.VarChar, 10).Direction = ParameterDirection.Output;
                connection.Open();
                command.ExecuteNonQuery();
                txtMaNCC.Text = Convert.ToString(command.Parameters["@id"].Value);
            }
        }

        private void frmDM_NCC_Load(object sender, EventArgs e)
        {
            try { RefreshSuppliers(); }
            catch (Exception ex) { ShowError("tải danh sách", ex); }
        }

        private bool ValidateDetails()
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenNCC.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text) && string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại hoặc email liên hệ của nhà cung cấp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSDT.Focus();
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateDetails()) return;
            try
            {
                bool stopped = string.Equals(Convert.ToString(cboTrangThaiNCC.SelectedItem), "Ngừng sử dụng", StringComparison.OrdinalIgnoreCase);
                int count = NhaCungCapDAO.themNhaCungCap(txtTenNCC.Text.Trim(), txtSDT.Text.Trim(), txtEmail.Text.Trim(), txtDiaChi.Text.Trim(), stopped);
                if (count > 0)
                {
                    RefreshSuppliers();
                    MessageBox.Show("Đã thêm nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else MessageBox.Show("Chưa thêm được nhà cung cấp.", "Thông báo");
            }
            catch (Exception ex) { ShowError("thêm", ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            var row = SelectedSupplier();
            if (row == null || !ValidateDetails()) return;
            string code = Convert.ToString(row.Cells["MaNhaCungCap"].Value);
            try
            {
                bool stopped = string.Equals(Convert.ToString(cboTrangThaiNCC.SelectedItem), "Ngừng sử dụng", StringComparison.OrdinalIgnoreCase);
                int count = NhaCungCapDAO.suaNhaCungCap(code, txtTenNCC.Text.Trim(), txtSDT.Text.Trim(), txtEmail.Text.Trim(), txtDiaChi.Text.Trim(), stopped);
                RefreshSuppliers();
                MessageBox.Show(count > 0 ? "Đã cập nhật nhà cung cấp." : "Nhà cung cấp này không còn trong danh sách.", "Thông báo");
            }
            catch (Exception ex) { ShowError("sửa", ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var row = SelectedSupplier();
            if (row == null) return;
            string code = Convert.ToString(row.Cells["MaNhaCungCap"].Value);
            try
            {
                var result = DanhMucDAO.Delete("NhaCungCap", code);
                RefreshSuppliers();
                CatalogEditor.Deleted(result);
            }
            catch (Exception ex) { ShowError("xóa", ex); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiem.Clear();
                RefreshSuppliers();
                txtTenNCC.Focus();
            }
            catch (Exception ex) { ShowError("làm mới", ex); }
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ShowSelectedSupplier();
        }

        private void FilterSuppliers()
        {
            var table = dgvNhaCungCap.DataSource as DataTable;
            if (table == null) return;
            var escaped = new System.Text.StringBuilder();
            foreach (char c in txtTimKiem.Text)
            {
                if (c == '\'') escaped.Append("''");
                else if (c == '[' || c == ']' || c == '%' || c == '*') escaped.Append('[').Append(c).Append(']');
                else escaped.Append(c);
            }
            table.DefaultView.RowFilter = "TenNhaCungCap LIKE '%" + escaped + "%'";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            FilterSuppliers();
            if (!refreshing) ShowSelectedSupplier();
        }

        private void ShowError(string action, Exception error)
        {
            MessageBox.Show("Không thể " + action + " nhà cung cấp.\n" + error.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
