using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmDanhMuc : Form
    {
        private readonly List<RoundedButton> navButtons = new List<RoundedButton>();

        public frmDanhMuc()
        {
            InitializeComponent();
            Controls.Clear();
            string role = Properties.Settings.Default.LoaiTK;

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6), Tag = "canvas" };
            pn_DanhMuc.Parent = body;
            pn_DanhMuc.Dock = DockStyle.Fill;

            var tabs = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, AutoScroll = true, WrapContents = false };

            var btnNguyenLieu = new RoundedButton();
            var btnCaChucVu = new RoundedButton();
            var btnTaiKhoan = new RoundedButton();

            Action<Button, string, bool, Func<Form>> addTab = (btn, text, visible, factory) =>
            {
                if (!visible) { btn.Visible = false; return; }
                var rb = btn as RoundedButton ?? new RoundedButton();
                rb.Size = new Size(148, 46);
                rb.Text = text;
                rb.Font = AppTheme.Font(10, FontStyle.Bold);
                rb.Margin = new Padding(0, 0, 8, 10);
                rb.Click += (s, e) => Open(factory(), rb);
                navButtons.Add(rb);
                tabs.Controls.Add(rb);
            };

            // Tách sự kiện mặc định để gắn theo phân quyền
            btnSanPham.Click -= btnSanPham_Click;
            btnNhaCungCap.Click -= btnNhaCungCap_Click;
            btnNhanVien.Click -= btnNhanVien_Click;
            btnHoaDonBan.Click -= btnHoaDonBan_Click;
            btnHoaDonNhap.Click -= btnHoaDonNhap_Click;

            addTab(btnSanPham, "Sản phẩm", role == "QL", () => new frmDM_SanPham());
            addTab(btnNguyenLieu, "Nguyên liệu", role == "K", () => new frmNguyenLieu());
            addTab(btnNhaCungCap, "Nhà cung cấp", role == "QL" || role == "K", () => new frmDM_NCC());
            addTab(btnNhanVien, "Nhân viên", role == "QL", () => new frmDM_NhanVien());
            addTab(btnCaChucVu, "Ca & Chức vụ", role == "QL", CreateShiftAndRolePage);
            addTab(btnTaiKhoan, "Tài khoản", role == "QL", CreateAccountPage);
            addTab(btnHoaDonBan, "Hóa đơn bán", role == "QL", () => new frmDM_HoaDonBan());
            addTab(btnHoaDonNhap, "Phiếu nhập", role == "QL" || role == "K", () => new frmDM_HoaDonNhap());

            body.Controls.Add(tabs);
            Ui.Frame(this, body, "Quản lý danh mục", "Sản phẩm, đối tác, nhân sự, ca làm và hóa đơn", scroll: false);

            Load += (s, e) =>
            {
                if (navButtons.Count > 0) navButtons[0].PerformClick();
            };
        }

        private void Open(Form page, RoundedButton active)
        {
            foreach (var button in navButtons) button.Selected = button == active;
            Ui.ShowPage(pn_DanhMuc, page);
        }

        private Form CreateShiftAndRolePage()
        {
            var form = new Form { Text = "Ca làm & Chức vụ" };
            var root = Ui.Table(2, 1);
            root.Padding = new Padding(8);

            // Cột trái: Quản lý Chức vụ & Mức lương
            var roleBox = Ui.Table(1, 2);
            roleBox.RowStyles[0].SizeType = SizeType.Percent; roleBox.RowStyles[0].Height = 58;
            roleBox.RowStyles[1].SizeType = SizeType.Percent; roleBox.RowStyles[1].Height = 42;
            var dgvRole = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false };
            var roleCard = new RoundedPanel { Dock = DockStyle.Fill, Tag = "surface", Margin = new Padding(6), Padding = new Padding(16) };
            var txtMaCV = new TextBox();
            var txtTenCV = new TextBox();
            var txtLuongGio = new TextBox(); Ui.BindMoneyInput(txtLuongGio);

            var roleForm = Ui.Table(2, 3);
            roleForm.RowStyles[0].SizeType = SizeType.Absolute; roleForm.RowStyles[0].Height = 76;
            roleForm.RowStyles[1].SizeType = SizeType.Absolute; roleForm.RowStyles[1].Height = 76;
            roleForm.RowStyles[2].SizeType = SizeType.Absolute; roleForm.RowStyles[2].Height = 50;
            roleForm.Controls.Add(SmallField("Mã chức vụ (QL / BH / K)", txtMaCV), 0, 0);
            roleForm.Controls.Add(SmallField("Tên chức vụ", txtTenCV), 1, 0);
            var salaryField = SmallField("Lương cơ bản / giờ (₫)", txtLuongGio);
            roleForm.Controls.Add(salaryField, 0, 1); roleForm.SetColumnSpan(salaryField, 2);

            var roleBtns = Ui.Table(2, 1); roleBtns.Dock = DockStyle.Fill;
            var btnSaveRole = Ui.Button("Lưu / Cập nhật CV", "primary"); btnSaveRole.Dock = DockStyle.Fill;
            var btnDelRole = Ui.Button("Xóa CV", "danger"); btnDelRole.Dock = DockStyle.Fill;
            roleBtns.Controls.Add(btnSaveRole, 0, 0); roleBtns.Controls.Add(btnDelRole, 1, 0);
            roleForm.Controls.Add(roleBtns, 0, 2); roleForm.SetColumnSpan(roleBtns, 2);
            roleCard.Controls.Add(roleForm);

            Action reloadRoles = () =>
            {
                dgvRole.DataSource = DanhMucDAO.Read("SELECT MaChucVu, TenChucVu, LuongCoBan FROM ChucVu ORDER BY MaChucVu;");
                if (dgvRole.Columns.Contains("MaChucVu")) dgvRole.Columns["MaChucVu"].HeaderText = "Mã CV";
                if (dgvRole.Columns.Contains("TenChucVu")) dgvRole.Columns["TenChucVu"].HeaderText = "Chức vụ";
                if (dgvRole.Columns.Contains("LuongCoBan")) dgvRole.Columns["LuongCoBan"].HeaderText = "Lương/giờ (₫)";
                AppTheme.Apply(dgvRole);
            };
            dgvRole.SelectionChanged += (s, e) =>
            {
                var r = CatalogEditor.Selected(dgvRole);
                if (r == null) return;
                txtMaCV.Text = CatalogEditor.Value(r, "MaChucVu");
                txtTenCV.Text = CatalogEditor.Value(r, "TenChucVu");
                txtLuongGio.Text = CatalogEditor.Value(r, "LuongCoBan");
            };
            btnSaveRole.Click += (s, e) =>
            {
                try
                {
                    int rate;
                    if (!Ui.ParseMoney(txtLuongGio.Text, out rate)) rate = 0;
                    DanhMucDAO.SaveRole(txtMaCV.Text, txtTenCV.Text, rate);
                    reloadRoles();
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };
            btnDelRole.Click += (s, e) =>
            {
                try
                {
                    var r = CatalogEditor.Selected(dgvRole);
                    if (r == null) return;
                    CatalogEditor.Deleted(DanhMucDAO.Delete("ChucVu", CatalogEditor.Value(r, "MaChucVu")));
                    reloadRoles();
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };

            roleBox.Controls.Add(Ui.Card("Danh sách chức vụ & Mức lương", dgvRole), 0, 0);
            roleBox.Controls.Add(roleCard, 0, 1);

            // Cột phải: Quản lý Ca làm việc
            var shiftBox = Ui.Table(1, 2);
            shiftBox.RowStyles[0].SizeType = SizeType.Percent; shiftBox.RowStyles[0].Height = 58;
            shiftBox.RowStyles[1].SizeType = SizeType.Percent; shiftBox.RowStyles[1].Height = 42;
            var dgvShift = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false };
            var shiftCard = new RoundedPanel { Dock = DockStyle.Fill, Tag = "surface", Margin = new Padding(6), Padding = new Padding(16) };
            var txtMaCa = new TextBox { ReadOnly = true };
            var txtGioBD = new TextBox { Text = "07:00" };
            var txtGioKT = new TextBox { Text = "12:00" };
            var txtTongGio = new TextBox { Text = "5" };

            var shiftForm = Ui.Table(2, 3);
            shiftForm.RowStyles[0].SizeType = SizeType.Absolute; shiftForm.RowStyles[0].Height = 76;
            shiftForm.RowStyles[1].SizeType = SizeType.Absolute; shiftForm.RowStyles[1].Height = 76;
            shiftForm.RowStyles[2].SizeType = SizeType.Absolute; shiftForm.RowStyles[2].Height = 50;
            shiftForm.Controls.Add(SmallField("Mã ca làm", txtMaCa), 0, 0);
            shiftForm.Controls.Add(SmallField("Tổng số giờ", txtTongGio), 1, 0);
            shiftForm.Controls.Add(SmallField("Giờ bắt đầu (HH:mm)", txtGioBD), 0, 1);
            shiftForm.Controls.Add(SmallField("Giờ kết thúc (HH:mm)", txtGioKT), 1, 1);

            var shiftBtns = Ui.Table(3, 1); shiftBtns.Dock = DockStyle.Fill;
            var btnAddShift = Ui.Button("Thêm ca", "primary"); btnAddShift.Dock = DockStyle.Fill;
            var btnEditShift = Ui.Button("Cập nhật ca"); btnEditShift.Dock = DockStyle.Fill;
            var btnDelShift = Ui.Button("Xóa ca", "danger"); btnDelShift.Dock = DockStyle.Fill;
            shiftBtns.Controls.Add(btnAddShift, 0, 0); shiftBtns.Controls.Add(btnEditShift, 1, 0); shiftBtns.Controls.Add(btnDelShift, 2, 0);
            shiftForm.Controls.Add(shiftBtns, 0, 2); shiftForm.SetColumnSpan(shiftBtns, 2);
            shiftCard.Controls.Add(shiftForm);

            Action reloadShifts = () =>
            {
                dgvShift.DataSource = DanhMucDAO.Read("SELECT MaCaLam, GioBatDau, GioKetThuc, TongGio FROM CaLam ORDER BY MaCaLam;");
                if (dgvShift.Columns.Contains("MaCaLam")) dgvShift.Columns["MaCaLam"].HeaderText = "Mã ca";
                if (dgvShift.Columns.Contains("GioBatDau")) dgvShift.Columns["GioBatDau"].HeaderText = "Giờ bắt đầu";
                if (dgvShift.Columns.Contains("GioKetThuc")) dgvShift.Columns["GioKetThuc"].HeaderText = "Giờ kết thúc";
                if (dgvShift.Columns.Contains("TongGio")) dgvShift.Columns["TongGio"].HeaderText = "Tổng giờ";
                txtMaCa.Text = DanhMucDAO.NextCode("CaLam");
                AppTheme.Apply(dgvShift);
            };
            dgvShift.SelectionChanged += (s, e) =>
            {
                var r = CatalogEditor.Selected(dgvShift);
                if (r == null) return;
                txtMaCa.Text = CatalogEditor.Value(r, "MaCaLam");
                txtGioBD.Text = CatalogEditor.Value(r, "GioBatDau");
                txtGioKT.Text = CatalogEditor.Value(r, "GioKetThuc");
                txtTongGio.Text = CatalogEditor.Value(r, "TongGio");
            };
            Action<bool> saveShift = editing =>
            {
                try
                {
                    var r = CatalogEditor.Selected(dgvShift);
                    if (editing && r == null) return;
                    TimeSpan start, end; int hours;
                    if (!TimeSpan.TryParse(txtGioBD.Text.Trim(), out start) || !TimeSpan.TryParse(txtGioKT.Text.Trim(), out end))
                        throw new InvalidOperationException("Giờ bắt đầu và kết thúc phải đúng định dạng HH:mm.");
                    if (!int.TryParse(txtTongGio.Text.Trim(), out hours))
                        hours = Math.Max(1, (int)Math.Round((end - start).TotalHours));
                    DanhMucDAO.SaveShift(editing ? CatalogEditor.Value(r, "MaCaLam") : null, start, end, hours);
                    reloadShifts();
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };
            btnAddShift.Click += (s, e) => saveShift(false);
            btnEditShift.Click += (s, e) => saveShift(true);
            btnDelShift.Click += (s, e) =>
            {
                try
                {
                    var r = CatalogEditor.Selected(dgvShift);
                    if (r == null) return;
                    CatalogEditor.Deleted(DanhMucDAO.Delete("CaLam", CatalogEditor.Value(r, "MaCaLam")));
                    reloadShifts();
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };

            shiftBox.Controls.Add(Ui.Card("Danh sách ca làm việc", dgvShift), 0, 0);
            shiftBox.Controls.Add(shiftCard, 0, 1);

            root.Controls.Add(roleBox, 0, 0);
            root.Controls.Add(shiftBox, 1, 0);
            form.Controls.Add(root);
            reloadRoles();
            reloadShifts();
            AppTheme.Register(form);
            return form;
        }

        private Form CreateAccountPage()
        {
            var form = new Form { Text = "Quản lý tài khoản" };
            var layout = Ui.Table(2, 1);
            layout.ColumnStyles[0].Width = 62; layout.ColumnStyles[1].Width = 38;
            layout.Padding = new Padding(8);

            var dgvAcc = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false };
            var card = new RoundedPanel { Dock = DockStyle.Fill, Tag = "surface", Margin = new Padding(6), Padding = new Padding(20) };
            var fields = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            var txtUser = new TextBox();
            var txtPass = new TextBox { Text = "123" };
            var cboRole = new ModernComboBox();
            cboRole.Items.AddRange(new object[] { "QL", "BH", "K" });
            cboRole.SelectedIndex = 1;
            var chkLocked = new ModernCheckBox { Text = "Khóa tài khoản (Tạm ngưng đăng nhập)", Height = 46, AutoSize = false };

            fields.Controls.Add(SmallField("Tên đăng nhập", txtUser, 82));
            fields.Controls.Add(SmallField("Mật khẩu mới / Đặt lại", txtPass, 82));
            fields.Controls.Add(SmallField("Quyền hạn (QL / BH / K)", cboRole, 82));
            fields.Controls.Add(chkLocked);
            fields.Resize += (s, e) => { foreach (Control c in fields.Controls) c.Width = Math.Max(140, fields.ClientSize.Width - 22); };

            var actions = Ui.Table(2, 2); actions.Dock = DockStyle.Bottom; actions.Height = 112;
            var btnAdd = Ui.Button("Tạo TK", "primary"); btnAdd.Dock = DockStyle.Fill;
            var btnSave = Ui.Button("Lưu / Khóa TK"); btnSave.Dock = DockStyle.Fill;
            var btnReset = Ui.Button("Reset MK (123)", "highlight"); btnReset.Dock = DockStyle.Fill;
            var btnDel = Ui.Button("Xóa TK", "danger"); btnDel.Dock = DockStyle.Fill;
            actions.Controls.Add(btnAdd, 0, 0); actions.Controls.Add(btnSave, 1, 0);
            actions.Controls.Add(btnReset, 0, 1); actions.Controls.Add(btnDel, 1, 1);

            card.Controls.Add(fields);
            card.Controls.Add(Ui.Label("Thông tin tài khoản", 14, true));
            card.Controls.Add(actions);

            Action reload = () =>
            {
                dgvAcc.DataSource = TaiKhoanDAO.LayDSTaiKhoan();
                if (dgvAcc.Columns.Contains("TenTaiKhoan")) dgvAcc.Columns["TenTaiKhoan"].HeaderText = "Tài khoản";
                if (dgvAcc.Columns.Contains("LoaiTaiKhoan")) dgvAcc.Columns["LoaiTaiKhoan"].HeaderText = "Mã quyền";
                if (dgvAcc.Columns.Contains("TenChucVu")) dgvAcc.Columns["TenChucVu"].HeaderText = "Vai trò";
                if (dgvAcc.Columns.Contains("TrangThai")) dgvAcc.Columns["TrangThai"].HeaderText = "Trạng thái";
                AppTheme.Apply(dgvAcc);
            };
            dgvAcc.SelectionChanged += (s, e) =>
            {
                var r = CatalogEditor.Selected(dgvAcc);
                if (r == null) return;
                txtUser.Text = CatalogEditor.Value(r, "TenTaiKhoan");
                txtPass.Clear();
                string roleVal = CatalogEditor.Value(r, "LoaiTaiKhoan");
                if (cboRole.Items.Contains(roleVal)) cboRole.SelectedItem = roleVal;
                chkLocked.Checked = CatalogEditor.Value(r, "TrangThai") == "Đã khóa";
            };
            btnAdd.Click += (s, e) =>
            {
                try
                {
                    TaiKhoanDAO.LuuTaiKhoan(txtUser.Text, string.IsNullOrWhiteSpace(txtPass.Text) ? "123" : txtPass.Text,
                        Convert.ToString(cboRole.SelectedItem), chkLocked.Checked, false);
                    reload();
                    MessageBox.Show(form, "Đã tạo tài khoản.", "Thông báo");
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };
            btnSave.Click += (s, e) =>
            {
                try
                {
                    TaiKhoanDAO.LuuTaiKhoan(txtUser.Text, txtPass.Text,
                        Convert.ToString(cboRole.SelectedItem), chkLocked.Checked, true);
                    reload();
                    MessageBox.Show(form, "Đã cập nhật tài khoản.", "Thông báo");
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };
            btnReset.Click += (s, e) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtUser.Text)) return;
                    TaiKhoanDAO.LuuTaiKhoan(txtUser.Text, "123",
                        Convert.ToString(cboRole.SelectedItem), false, true);
                    reload();
                    MessageBox.Show(form, "Đã đặt lại mật khẩu về '123' và mở khóa tài khoản.", "Thông báo");
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };
            btnDel.Click += (s, e) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtUser.Text)) return;
                    TaiKhoanDAO.XoaTaiKhoan(txtUser.Text.Trim());
                    reload();
                    MessageBox.Show(form, "Đã xóa tài khoản.", "Thông báo");
                }
                catch (Exception ex) { WorkflowDialogs.Error(form, ex); }
            };

            layout.Controls.Add(Ui.Card("Danh sách tài khoản hệ thống", dgvAcc), 0, 0);
            layout.Controls.Add(card, 1, 0);
            form.Controls.Add(layout);
            reload();
            AppTheme.Register(form);
            return form;
        }

        private static Control SmallField(string title, Control input, int height = 74)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Height = height, Padding = new Padding(0, 0, 8, 6) };
            var field = Ui.Field(input, 44);
            field.Dock = DockStyle.Fill;
            panel.Controls.Add(field);
            var lbl = Ui.Label(title, 9.5F, true, "muted");
            lbl.Height = 24;
            panel.Controls.Add(lbl);
            return panel;
        }

        private void btnQuayLai_Click(object sender, EventArgs e) { Close(); }
        private void btnSanPham_Click(object sender, EventArgs e) { }
        private void btnNhaCungCap_Click(object sender, EventArgs e) { }
        private void btnNhanVien_Click(object sender, EventArgs e) { }
        private void btnHoaDon_Click(object sender, EventArgs e) { }
        private void btnHoaDonBan_Click(object sender, EventArgs e) { }
        private void btnHoaDonNhap_Click(object sender, EventArgs e) { }
    }
}
