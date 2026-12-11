using QL_CaPhe.DAO;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmNguyenLieu : Form
    {
        public Panel pn_NguyenLieu;
        private bool refreshing;
        private readonly TextBox txtMaNL;
        private readonly TextBox txtXuatXu;
        private readonly TextBox txtTimKiemNL;
        private readonly ComboBox cboDonViTinh;
        private readonly Button btnThemNL;
        private readonly Button btnXoaNL;
        private readonly Button btnLamMoiNL;

        public frmNguyenLieu()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            txtMaNL = (TextBox)Controls.Find("txtMaNL", true).First();
            txtXuatXu = (TextBox)Controls.Find("txtXuatXu", true).First();
            txtTimKiemNL = (TextBox)Controls.Find("txtTimKiemNL", true).First();
            cboDonViTinh = (ComboBox)Controls.Find("cboDonViTinh", true).First();
            btnThemNL = (Button)Controls.Find("btnThemNL", true).First();
            btnXoaNL = (Button)Controls.Find("btnXoaNL", true).First();
            btnLamMoiNL = (Button)Controls.Find("btnLamMoiNL", true).First();

            txtMaNL.ReadOnly = true;
            txtNguyenLieu.Enabled = true;
            txtNguyenLieu.ReadOnly = false;
            dgvNL.Columns.Clear();
            dgvNL.AutoGenerateColumns = true;
            dgvNL.MultiSelect = false;
            dgvNL.SelectionChanged += (s, e) => ShowSelectedIngredient();

            txtTimKiemNL.TextChanged += (s, e) =>
            {
                CatalogEditor.Filter(dgvNL, "TenNguyenLieu", txtTimKiemNL.Text);
                if (!refreshing) ShowSelectedIngredient();
            };
            btnThemNL.Click += (s, e) => SaveIngredient(false);
            btnXoaNL.Click += btnXoaNL_Click;
            btnLamMoiNL.Click += (s, e) =>
            {
                txtTimKiemNL.Clear();
                loadNguyenLieu();
                txtNguyenLieu.Focus();
            };

            loadNguyenLieu();
        }

        private void loadNguyenLieu()
        {
            refreshing = true;
            try
            {
                DataTable dt = NguyenLieuDAO.layDSNguyenLieu();
                dgvNL.DataSource = dt;
                if (dgvNL.Columns.Contains("MaNguyenLieu")) dgvNL.Columns["MaNguyenLieu"].HeaderText = "Mã NL";
                if (dgvNL.Columns.Contains("TenNguyenLieu")) dgvNL.Columns["TenNguyenLieu"].HeaderText = "Tên nguyên liệu";
                if (dgvNL.Columns.Contains("DonViTinh")) dgvNL.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
                if (dgvNL.Columns.Contains("XuatXu")) dgvNL.Columns["XuatXu"].HeaderText = "Xuất xứ";
                if (dgvNL.Columns.Contains("SoLuongTon")) dgvNL.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
                CatalogEditor.Filter(dgvNL, "TenNguyenLieu", txtTimKiemNL.Text);
                dgvNL.ClearSelection();
                dgvNL.CurrentCell = null;
                btnUpdate.Enabled = btnXoaNL.Enabled = false;
                ClearDetails();
                txtMaNL.Text = DanhMucDAO.NextCode("NguyenLieu");
            }
            finally { refreshing = false; }
        }

        private void ClearDetails()
        {
            txtNguyenLieu.Clear();
            txtXuatXu.Clear();
            txtSoLuong.Text = "0";
            if (cboDonViTinh.Items.Count > 0) cboDonViTinh.SelectedIndex = 0;
        }

        private void dgvNL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ShowSelectedIngredient();
        }

        private void ShowSelectedIngredient()
        {
            if (refreshing) return;
            var row = CatalogEditor.Selected(dgvNL);
            btnUpdate.Enabled = btnXoaNL.Enabled = row != null;
            if (row != null)
            {
                txtMaNL.Text = CatalogEditor.Value(row, "MaNguyenLieu");
                string fullName = CatalogEditor.Value(row, "TenNguyenLieu");
                txtNguyenLieu.Text = NguyenLieuDAO.ExtractBaseName(fullName);
                string unit = dgvNL.Columns.Contains("DonViTinh") ? CatalogEditor.Value(row, "DonViTinh") : NguyenLieuDAO.ExtractUnit(fullName);
                if (!string.IsNullOrWhiteSpace(unit) && !cboDonViTinh.Items.Contains(unit)) cboDonViTinh.Items.Add(unit);
                cboDonViTinh.SelectedItem = string.IsNullOrWhiteSpace(unit) ? "kg" : unit;
                txtXuatXu.Text = CatalogEditor.Value(row, "XuatXu");
                txtSoLuong.Text = CatalogEditor.Value(row, "SoLuongTon");
            }
            else
            {
                ClearDetails();
                txtMaNL.Text = DanhMucDAO.NextCode("NguyenLieu");
            }
        }

        private void SaveIngredient(bool editing)
        {
            var row = CatalogEditor.Selected(dgvNL);
            if (editing && row == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần cập nhật.", "Thông báo");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNguyenLieu.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu.", "Thiếu thông tin");
                txtNguyenLieu.Focus();
                return;
            }
            int soLuong;
            if (!int.TryParse(txtSoLuong.Text.Trim(), out soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên không âm.", "Thông báo");
                txtSoLuong.Focus();
                return;
            }
            try
            {
                string code = editing ? CatalogEditor.Value(row, "MaNguyenLieu") : null;
                string unit = Convert.ToString(cboDonViTinh.SelectedItem ?? cboDonViTinh.Text);
                int count = DanhMucDAO.SaveIngredient(code, txtNguyenLieu.Text.Trim(), unit, txtXuatXu.Text.Trim(), soLuong);
                loadNguyenLieu();
                MessageBox.Show(count > 0 ? "Đã lưu thông tin nguyên liệu." : "Không tìm thấy nguyên liệu.", "Thông báo");
            }
            catch (Exception ex) { CatalogEditor.Error("lưu nguyên liệu", ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SaveIngredient(true);
        }

        private void btnXoaNL_Click(object sender, EventArgs e)
        {
            var row = CatalogEditor.Selected(dgvNL);
            if (row == null) return;
            try
            {
                var result = DanhMucDAO.Delete("NguyenLieu", CatalogEditor.Value(row, "MaNguyenLieu"));
                loadNguyenLieu();
                CatalogEditor.Deleted(result);
            }
            catch (Exception ex) { CatalogEditor.Error("xóa nguyên liệu", ex); }
        }
    }
}
