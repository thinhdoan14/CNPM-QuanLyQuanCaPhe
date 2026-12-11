using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmDM_SanPham : Form
    {
        public Panel pnSanPham;
        private bool refreshing;
        public frmDM_SanPham()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            txtMaSP.ReadOnly = true; txtTenSP.MaxLength = 200;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.SelectionChanged += (s, e) => ShowSelectedProduct();
            btnSua.Enabled = btnXoa.Enabled = false;

            if (txtTimKiem.Parent != null && txtTimKiem.Parent.Parent != null)
            {
                var btnLoai = Ui.Button("Loại SP...");
                btnLoai.Dock = DockStyle.Right;
                btnLoai.Width = 128;
                btnLoai.Margin = new Padding(8, 6, 0, 14);
                btnLoai.Click += (s, e) => OpenCategoryDialog();
                txtTimKiem.Parent.Parent.Controls.Add(btnLoai);
            }
        }
        private void ClearDetails()
        {
            txtTenSP.Clear(); txtGiaBan.Clear();
            cboLoaiSP.SelectedIndex = cboTrangThai.SelectedIndex = -1;
        }
        private void ShowSelectedProduct()
        {
            if (refreshing) return;
            var row = CatalogEditor.Selected(dgvSanPham);
            btnSua.Enabled = btnXoa.Enabled = row != null;
            if (row == null) { txtMaSP.Clear(); ClearDetails(); return; }
            txtMaSP.Text = CatalogEditor.Value(row, "MaSanPham");
            txtTenSP.Text = CatalogEditor.Value(row, "TenSanPham");
            txtGiaBan.Text = CatalogEditor.Value(row, "GiaBan");
            cboLoaiSP.SelectedValue = CatalogEditor.Value(row, "MaLoai");
            string status = CatalogEditor.Value(row, "TrangThai");
            if (status.Length > 0 && !cboTrangThai.Items.Contains(status)) cboTrangThai.Items.Add(status);
            cboTrangThai.SelectedItem = status;
        }
        private void LoadCategories()
        {
            cboLoaiSP.DisplayMember = "TenLoai"; cboLoaiSP.ValueMember = "MaLoai";
            cboLoaiSP.DataSource = DanhMucDAO.Read("SELECT MaLoai,TenLoai FROM LoaiSanPham ORDER BY MaLoai");
        }
        private void RefreshProducts()
        {
            refreshing = true;
            try
            {
                dgvSanPham.DataSource = SanPhamDAO.layDSSanPham();
                dgvSanPham.Columns["MaSanPham"].HeaderText = "Mã sản phẩm";
                dgvSanPham.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";
                dgvSanPham.Columns["GiaBan"].HeaderText = "Giá bán";
                dgvSanPham.Columns["MaLoai"].HeaderText = "Loại sản phẩm";
                dgvSanPham.Columns["TrangThai"].HeaderText = "Trạng thái";
                CatalogEditor.Filter(dgvSanPham, "TenSanPham", txtTimKiem.Text);
                dgvSanPham.ClearSelection(); dgvSanPham.CurrentCell = null;
                btnSua.Enabled = btnXoa.Enabled = false;
                ClearDetails(); txtMaSP.Text = DanhMucDAO.NextCode("SanPham");
            }
            finally { refreshing = false; }
        }
        private void frmDM_SanPham_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCategories();
                RefreshProducts();
            }
            catch (Exception ex) { CatalogEditor.Error("tải sản phẩm", ex); }
        }
        private void OpenCategoryDialog()
        {
            using (var dlg = WorkflowDialogs.Dialog("Quản lý loại sản phẩm", new Size(640, 480)))
            {
                var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
                var txtTenLoai = new TextBox();
                var field = Ui.Field(txtTenLoai, 48); field.Dock = DockStyle.Top;
                Action reload = () =>
                {
                    grid.DataSource = DanhMucDAO.Read("SELECT MaLoai, TenLoai FROM LoaiSanPham ORDER BY MaLoai;");
                    if (grid.Columns.Contains("MaLoai")) grid.Columns["MaLoai"].HeaderText = "Mã loại";
                    if (grid.Columns.Contains("TenLoai")) grid.Columns["TenLoai"].HeaderText = "Tên loại sản phẩm";
                    AppTheme.Apply(grid);
                };
                reload();
                grid.SelectionChanged += (s, e) =>
                {
                    var r = CatalogEditor.Selected(grid);
                    if (r != null) txtTenLoai.Text = CatalogEditor.Value(r, "TenLoai");
                };
                var bar = Ui.Table(4, 1); bar.Dock = DockStyle.Bottom; bar.Height = 52;
                var btnAdd = Ui.Button("Thêm loại", "primary"); btnAdd.Dock = DockStyle.Fill;
                var btnEdit = Ui.Button("Sửa tên"); btnEdit.Dock = DockStyle.Fill;
                var btnDel = Ui.Button("Xóa", "danger"); btnDel.Dock = DockStyle.Fill;
                var btnClose = Ui.Button("Đóng"); btnClose.Dock = DockStyle.Fill; btnClose.DialogResult = DialogResult.Cancel;

                btnAdd.Click += (s, e) =>
                {
                    try { DanhMucDAO.SaveProductCategory(null, txtTenLoai.Text); reload(); LoadCategories(); txtTenLoai.Clear(); }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };
                btnEdit.Click += (s, e) =>
                {
                    try
                    {
                        var r = CatalogEditor.Selected(grid);
                        if (r == null) return;
                        DanhMucDAO.SaveProductCategory(CatalogEditor.Value(r, "MaLoai"), txtTenLoai.Text);
                        reload(); LoadCategories();
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };
                btnDel.Click += (s, e) =>
                {
                    try
                    {
                        var r = CatalogEditor.Selected(grid);
                        if (r == null) return;
                        var res = DanhMucDAO.Delete("LoaiSanPham", CatalogEditor.Value(r, "MaLoai"));
                        reload(); LoadCategories(); CatalogEditor.Deleted(res);
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };

                bar.Controls.Add(btnAdd, 0, 0); bar.Controls.Add(btnEdit, 1, 0); bar.Controls.Add(btnDel, 2, 0); bar.Controls.Add(btnClose, 3, 0);
                dlg.Controls.Add(Ui.Card("Danh sách loại sản phẩm", grid));
                dlg.Controls.Add(field);
                dlg.Controls.Add(Ui.Label("Tên loại sản phẩm", 10, true, "muted"));
                dlg.Controls.Add(bar);
                WorkflowDialogs.Ready(dlg);
                dlg.ShowDialog(this.TopLevelControl as Form ?? this);
            }
        }
        private void SaveProduct(bool editing)
        {
            var row = CatalogEditor.Selected(dgvSanPham);
            if (editing && row == null) return;
            int price;
            if (string.IsNullOrWhiteSpace(txtTenSP.Text) || cboLoaiSP.SelectedIndex < 0 || cboTrangThai.SelectedIndex < 0)
            { MessageBox.Show("Vui lòng nhập tên, chọn loại và trạng thái sản phẩm.", "Thiếu thông tin"); return; }
            if (!Ui.ParseMoney(txtGiaBan.Text, out price) || price < 0)
            { MessageBox.Show("Giá bán phải là số nguyên lớn hơn hoặc bằng 0.", "Giá bán không hợp lệ"); return; }
            try
            {
                int count = DanhMucDAO.SaveProduct(editing ? CatalogEditor.Value(row, "MaSanPham") : null,
                    txtTenSP.Text.Trim(), price, Convert.ToString(cboLoaiSP.SelectedValue), Convert.ToString(cboTrangThai.SelectedItem));
                RefreshProducts();
                MessageBox.Show(count > 0 ? "Đã lưu sản phẩm." : "Sản phẩm này không còn trong danh sách.", "Thông báo");
            }
            catch (Exception ex) { CatalogEditor.Error("lưu sản phẩm", ex); }
        }
        private void btnThem_Click(object sender, EventArgs e) { SaveProduct(false); }
        private void btnSua_Click(object sender, EventArgs e) { SaveProduct(true); }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var row = CatalogEditor.Selected(dgvSanPham);
            if (row == null) return;
            try
            {
                var result = DanhMucDAO.Delete("SanPham", CatalogEditor.Value(row, "MaSanPham"));
                RefreshProducts(); CatalogEditor.Deleted(result);
            }
            catch (Exception ex) { CatalogEditor.Error("xóa sản phẩm", ex); }
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try { txtTimKiem.Clear(); RefreshProducts(); txtTenSP.Focus(); }
            catch (Exception ex) { CatalogEditor.Error("làm mới sản phẩm", ex); }
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        { CatalogEditor.Filter(dgvSanPham, "TenSanPham", txtTimKiem.Text); ShowSelectedProduct(); }
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        { if (e.RowIndex >= 0) ShowSelectedProduct(); }
    }
}
