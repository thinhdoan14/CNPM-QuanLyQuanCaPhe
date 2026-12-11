using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    internal static class ModernScreens
    {
        private static IEnumerable<Control> Descendants(Control root)
        {
            foreach (Control child in root.Controls)
            { yield return child; foreach (Control nested in Descendants(child)) yield return nested; }
        }
        public static void Build(Form form)
        {
            var originals = form.Controls.Cast<Control>().ToArray();
            var controls = Descendants(form).Where(c => !string.IsNullOrEmpty(c.Name)).GroupBy(c => c.Name).ToDictionary(g => g.Key, g => g.First());
            Func<string, Control> get = name => controls[name];
            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8), Tag = "canvas" };
            switch (form.Name)
            {
                case "frmBanHang":
                    var cboBan = new ModernComboBox { Name = "cboBan" };
                    cboBan.Items.Add("Mang đi");
                    for (int i = 1; i <= 15; i++) cboBan.Items.Add("Bàn " + i.ToString("00"));
                    cboBan.SelectedIndex = 0;
                    controls["cboBan"] = cboBan;
                    Transaction(body, get, false);
                    break;
                case "frmNhapHang":
                    Ui.BindMoneyInput((TextBox)get("txtGiaNhap"));
                    Transaction(body, get, true);
                    break;
                case "frmNguyenLieu": Inventory(body, get); break;
                case "frmTinhLuong": Payroll(body, get); break;
                case "frmDM_SanPham":
                    Ui.BindMoneyInput((TextBox)get("txtGiaBan"));
                    Catalog(body, get, "dgvSanPham", new[] { "Mã sản phẩm|txtMaSP", "Tên sản phẩm|txtTenSP", "Giá bán (₫)|txtGiaBan", "Loại sản phẩm|cboLoaiSP", "Trạng thái|cboTrangThai" });
                    break;
                case "frmDM_NCC":
                    var cboTrangThaiNCC = new ModernComboBox { Name = "cboTrangThaiNCC" };
                    cboTrangThaiNCC.Items.AddRange(new object[] { "Đang hợp tác", "Ngừng sử dụng" });
                    cboTrangThaiNCC.SelectedIndex = 0;
                    controls["cboTrangThaiNCC"] = cboTrangThaiNCC;
                    Catalog(body, get, "dgvNhaCungCap", new[] { "Mã nhà cung cấp|txtMaNCC", "Tên nhà cung cấp|txtTenNCC", "Số điện thoại|txtSDT", "Email|txtEmail", "Địa chỉ|txtDiaChi", "Trạng thái|cboTrangThaiNCC" });
                    break;
                case "frmDM_NhanVien": Catalog(body, get, "dgvNhanVien", new[] { "Mã nhân viên|txtMaNV", "Tên nhân viên|txtTenNV", "Địa chỉ|txtDiaChi", "Ngày sinh|dtpNgaySinh", "Ngày vào làm|dtpNgayVaoLam", "Chức vụ|cboChucVu" }); break;
                case "frmDM_HoaDonBan": Invoices(body, get, false); break;
                case "frmDM_HoaDonNhap": Invoices(body, get, true); break;
                default: return;
            }
            Ui.Frame(form, body, form.Text, "Cối Xay Gió • Quản lý cửa hàng");
            foreach (var grid in Descendants(form).OfType<DataGridView>())
            {
                grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
                grid.DataBindingComplete += (s, e) => { FormatGrid(grid); AppTheme.Apply(grid); };
                FormatGrid(grid);
                AppTheme.Apply(grid);
            }
            foreach (Control original in originals) if (original.Parent == null) original.Dispose();
        }
        private static void FormatGrid(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string name = column.DataPropertyName.Length > 0 ? column.DataPropertyName : column.Name;
                if (new[] { "Gia", "GiaBan", "GiaNhap", "DonGia", "TongTien", "ThanhTien", "Luong", "PhuCap", "LuongTheoGio", "Thuong" }.Contains(name))
                { column.DefaultCellStyle.Format = "#,##0"; column.DefaultCellStyle.FormatProvider = AppTheme.ViCulture; column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                if (name.StartsWith("Ten")) column.FillWeight = 180;
                if (name.StartsWith("Ma")) column.FillWeight = 85;
            }
        }
        private static Panel Search(Control input, Button button = null)
        {
            Ui.Placeholder((TextBox)input, input.Name == "txtSanPham" ? "Tìm tên món hoặc mã sản phẩm…" : input.Name == "txtNguyenLieu" || input.Name == "txtTimKiemNL" ? "Tìm nguyên liệu…" : "Tìm kiếm trong danh sách…");
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 6) };
            var field = Ui.Field(input); field.Dock = DockStyle.Fill; panel.Controls.Add(field);
            if (button != null) { button.Parent = panel; button.Dock = DockStyle.Right; button.Width = 112; button.Text = "Tìm kiếm"; }
            return panel;
        }
        private static Control Labeled(string title, Control input, int height = 88)
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = height, Padding = new Padding(0, 0, 0, 10) };
            if (input is TextBox || input is ComboBox) { var field = Ui.Field(input, 50); field.Dock = DockStyle.Fill; panel.Controls.Add(field); }
            else { input.AutoSize = false; input.Dock = DockStyle.Fill; panel.Controls.Add(input); if (!(input is Label)) input.Font = AppTheme.Font(11); }
            var label = Ui.Label(title, 9.5F, true, "muted"); label.Height = 30; panel.Controls.Add(label);
            return panel;
        }
        private static RoundedPanel ScrollCard(string title, out FlowLayoutPanel fields)
        {
            var card = new RoundedPanel { Dock = DockStyle.Fill, Tag = "surface", Margin = new Padding(6), Padding = new Padding(20) };
            fields = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            card.Controls.Add(fields);
            var titleLbl = Ui.Label(title, 14, true); titleLbl.Height = 42;
            card.Controls.Add(titleLbl);
            var current = fields;
            current.Resize += (s, e) => { foreach (Control control in current.Controls) control.Width = Math.Max(120, current.ClientSize.Width - 22); };
            return card;
        }
        private static void AddField(FlowLayoutPanel fields, string title, Control control, int height = 88)
        { var panel = Labeled(title, control, height); panel.Dock = DockStyle.None; panel.Margin = Padding.Empty; panel.Width = Math.Max(120, fields.ClientSize.Width - 22); fields.Controls.Add(panel); }
        private static void Transaction(Panel body, Func<string, Control> get, bool import)
        {
            var layout = Ui.Table(2, 1); layout.ColumnStyles[0].Width = 52; layout.ColumnStyles[1].Width = 48;
            var left = Ui.Table(1, 3); left.RowStyles.Clear(); left.RowStyles.Add(new RowStyle(SizeType.Absolute, 66)); left.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); left.RowStyles.Add(new RowStyle(SizeType.Absolute, import ? 148 : 102));
            left.Controls.Add(Search(get(import ? "txtNguyenLieu" : "txtSanPham"), (Button)get(import ? "btnTimNL" : "btnTim")), 0, 0);
            left.Controls.Add(Ui.Card(import ? "Danh sách nguyên liệu" : "Thực đơn", get(import ? "dgvNguyenLieu" : "dgvSanPham")), 0, 1);
            var add = Ui.Table(import ? 3 : 2, 1);
            add.Controls.Add(Labeled("Số lượng", get("txtSoLuong")), 0, 0);
            if (import) add.Controls.Add(Labeled("Giá nhập (₫)", get("txtGiaNhap")), 1, 0);
            var choose = (Button)get("btnChon"); choose.Text = import ? "+ Thêm vào phiếu" : "+ Thêm vào đơn"; choose.Tag = "primary"; choose.Dock = DockStyle.Fill; choose.Margin = new Padding(8, 30, 4, import ? 58 : 14);
            add.Controls.Add(choose, import ? 2 : 1, 0); left.Controls.Add(add, 0, 2);
            var right = Ui.Table(1, 3); right.RowStyles.Clear(); right.RowStyles.Add(new RowStyle(SizeType.Absolute, import ? 202 : 102)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); right.RowStyles.Add(new RowStyle(SizeType.Absolute, 184));
            if (import)
            {
                var people = Ui.Table(1, 2);
                people.Controls.Add(Labeled("Nhân viên phụ trách", get("cboNhanVienKho")), 0, 0);
                people.Controls.Add(Labeled("Nhà cung cấp", get("cboNCC")), 0, 1);
                right.Controls.Add(people, 0, 0);
            }
            else
            {
                var people = Ui.Table(2, 1);
                people.ColumnStyles[0].Width = 58; people.ColumnStyles[1].Width = 42;
                people.Controls.Add(Labeled("Nhân viên phụ trách", get("cboNhanVien")), 0, 0);
                people.Controls.Add(Labeled("Bàn / Phục vụ", get("cboBan")), 1, 0);
                right.Controls.Add(people, 0, 0);
            }
            right.Controls.Add(Ui.Card(import ? "Phiếu nhập hiện tại" : "Đơn hàng hiện tại", get(import ? "dgvCTPN" : "dgvCTHD")), 0, 1);
            var summary = new RoundedPanel { Dock = DockStyle.Fill, Tag = "surface", Padding = new Padding(18), Margin = new Padding(6) };
            var totals = Ui.Table(2, 1); totals.Dock = DockStyle.Top; totals.Height = 84;
            var count = get("lbTongSoLuong"); count.Text = "0"; count.Visible = true; count.Font = AppTheme.Font(18, FontStyle.Bold); count.Dock = DockStyle.Fill;
            var money = get("lbTongTien"); money.Text = "0"; money.Visible = true; money.Font = AppTheme.Font(20, FontStyle.Bold); money.Dock = DockStyle.Fill;
            totals.Controls.Add(SummaryValue("Số lượng", count), 0, 0); totals.Controls.Add(SummaryValue("Tổng tiền (₫)", money), 1, 0);
            var actions = Ui.Table(2, 1); actions.Dock = DockStyle.Bottom; actions.Height = 58; actions.ColumnStyles[0].Width = 31; actions.ColumnStyles[1].Width = 69;
            var remove = (Button)get("btnHuy"); remove.Text = "Bỏ món"; remove.Tag = "danger"; remove.Dock = DockStyle.Fill; actions.Controls.Add(remove, 0, 0);
            var pay = (Button)get("btnThanhToan"); pay.Text = import ? "Lưu phiếu nhập" : "Thanh toán   →"; pay.Tag = "primary"; pay.Font = AppTheme.Font(14, FontStyle.Bold); pay.Dock = DockStyle.Fill; actions.Controls.Add(pay, 1, 0);
            summary.Controls.Add(totals); summary.Controls.Add(actions); right.Controls.Add(summary, 0, 2);
            layout.Controls.Add(left, 0, 0); layout.Controls.Add(right, 1, 0); body.Controls.Add(layout);
        }
        private static Control SummaryValue(string title, Control value)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            value.AutoSize = false; value.Dock = DockStyle.Fill; panel.Controls.Add(value);
            var label = Ui.Label(title, 9.5F, true, "muted"); label.Height = 28; panel.Controls.Add(label);
            return panel;
        }
        private static void Inventory(Panel body, Func<string, Control> get)
        {
            var layout = Ui.Table(2, 1); layout.ColumnStyles[0].Width = 64; layout.ColumnStyles[1].Width = 36;
            var listing = Ui.Table(1, 2); listing.RowStyles[0].SizeType = SizeType.Absolute; listing.RowStyles[0].Height = 66;
            var txtTim = new TextBox { Name = "txtTimKiemNL" };
            listing.Controls.Add(Search(txtTim), 0, 0);
            listing.Controls.Add(Ui.Card("Danh sách nguyên liệu & Tồn kho", get("dgvNL")), 0, 1);

            FlowLayoutPanel fields; var card = ScrollCard("Thông tin nguyên liệu", out fields);
            var txtMaNL = new TextBox { Name = "txtMaNL", ReadOnly = true };
            var txtTenNL = (TextBox)get("txtNguyenLieu"); txtTenNL.Enabled = true; txtTenNL.ReadOnly = false;
            var cboDVT = new ModernComboBox { Name = "cboDonViTinh" };
            cboDVT.Items.AddRange(new object[] { "kg", "g", "lít", "ml", "hộp", "bịch", "gói", "lon", "chai", "quả", "cái" });
            cboDVT.SelectedIndex = 0;
            var txtXuatXu = new TextBox { Name = "txtXuatXu" };
            AddField(fields, "Mã nguyên liệu", txtMaNL);
            AddField(fields, "Tên nguyên liệu", txtTenNL);
            AddField(fields, "Đơn vị tính", cboDVT);
            AddField(fields, "Xuất xứ", txtXuatXu);
            AddField(fields, "Số lượng tồn", get("txtSoLuong"));

            var actions = Ui.Table(2, 2); actions.Dock = DockStyle.Bottom; actions.Height = 114; actions.Padding = new Padding(0, 12, 0, 0);
            var btnThem = new RoundedButton { Name = "btnThemNL", Text = "Thêm", Tag = "primary", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 8) };
            var btnSua = (Button)get("btnUpdate"); btnSua.Text = "Cập nhật"; btnSua.Tag = ""; btnSua.Dock = DockStyle.Fill; btnSua.Margin = new Padding(0, 0, 6, 8);
            var btnXoa = new RoundedButton { Name = "btnXoaNL", Text = "Xóa", Tag = "danger", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 8) };
            var btnLamMoi = new RoundedButton { Name = "btnLamMoiNL", Text = "Làm mới", Tag = "", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 8) };
            actions.Controls.Add(btnThem, 0, 0); actions.Controls.Add(btnSua, 1, 0);
            actions.Controls.Add(btnXoa, 0, 1); actions.Controls.Add(btnLamMoi, 1, 1);
            card.Controls.Add(actions);

            layout.Controls.Add(listing, 0, 0); layout.Controls.Add(card, 1, 0); body.Controls.Add(layout);
        }
        private static void Catalog(Panel body, Func<string, Control> get, string grid, string[] entries)
        {
            var layout = Ui.Table(2, 1); layout.ColumnStyles[0].Width = 65; layout.ColumnStyles[1].Width = 35;
            var listing = Ui.Table(1, 2); listing.RowStyles[0].SizeType = SizeType.Absolute; listing.RowStyles[0].Height = 66;
            Control search = Search(get("txtTimKiem"));
            if (grid == "dgvNhanVien")
            {
                listing.RowStyles[0].Height = 118;
                var filter = new Panel { Dock = DockStyle.Fill };
                search.Dock = DockStyle.Top; search.Height = 66; filter.Controls.Add(search);
                filter.Controls.Add(new ModernCheckBox { Name = "showFormerEmployees", Text = "Hiện nhân viên đã nghỉ việc", AccessibleName = "Chuyển danh sách nhân viên đang làm và đã nghỉ", Dock = DockStyle.Bottom, Height = 46, AutoSize = false });
                search = filter;
            }
            listing.Controls.Add(search, 0, 0); listing.Controls.Add(Ui.Card("Danh sách", get(grid)), 0, 1);
            FlowLayoutPanel fields; var card = ScrollCard("Thông tin chi tiết", out fields);
            foreach (string entry in entries) { var parts = entry.Split('|'); AddField(fields, parts[0], get(parts[1])); }
            if (grid == "dgvNhanVien")
            {
                var gender = new FlowLayoutPanel { Height = 48, Dock = DockStyle.Fill };
                foreach (string name in new[] { "rdoNam", "rdoNu" }) { var control = get(name); control.AutoSize = true; gender.Controls.Add(control); }
                AddField(fields, "Giới tính", gender, 80);
                var retired = get("cbNghiLam"); retired.Height = 44; fields.Controls.Add(retired);
                var retiredPanel = (Panel)get("pnNghiLam"); retiredPanel.Controls.Clear(); retiredPanel.Height = 88;
                var date = get("dtpNgayNghiLam"); date.Parent = retiredPanel; date.Dock = DockStyle.Top; retiredPanel.Controls.Add(Ui.Label("Ngày nghỉ làm", 10));
                fields.Controls.Add(retiredPanel);
            }
            var actions = Ui.Table(2, 2); actions.Dock = DockStyle.Bottom; actions.Height = 114; actions.Padding = new Padding(0, 12, 0, 0);
            string[] actionNames = { "btnThem", "btnSua", "btnXoa", "btnLamMoi" };
            for (int i = 0; i < actionNames.Length; i++)
            { string name = actionNames[i]; var button = (Button)get(name); button.Dock = DockStyle.Fill; button.Font = AppTheme.Font(10, FontStyle.Bold); button.Margin = new Padding(0, 0, 6, 8); button.Tag = name == "btnThem" ? "primary" : name == "btnXoa" ? "danger" : ""; actions.Controls.Add(button, i % 2, i / 2); }
            card.Controls.Add(actions); layout.Controls.Add(listing, 0, 0); layout.Controls.Add(card, 1, 0); body.Controls.Add(layout);
        }
        private static void Invoices(Panel body, Func<string, Control> get, bool import)
        {
            var layout = Ui.Table(1, 3); layout.RowStyles.Clear(); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 57)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 43));
            var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, Name = "invoiceActions" };
            filter.Controls.Add(new Label { Text = "Ngày lập", AutoSize = true, Margin = new Padding(0, 12, 16, 0) });
            var date = get(import ? "dtpNgayNhap" : "dtpNgayLap"); date.Width = 220; date.Margin = new Padding(0, 8, 16, 0); filter.Controls.Add(date);
            foreach (string name in new[] { "btnLoc", "btnLamMoi" }) { var button = (Button)get(name); button.Size = new Size(126, 42); button.Margin = new Padding(0, 0, 10, 0); filter.Controls.Add(button); }
            layout.Controls.Add(filter, 0, 0); layout.Controls.Add(Ui.Card(import ? "Danh sách phiếu nhập" : "Danh sách hóa đơn", get(import ? "dgvPhieuNhap" : "dgvHoaDon")), 0, 1);
            layout.Controls.Add(Ui.Card("Chi tiết dòng đang chọn", get(import ? "dgvCTPN" : "dgvCTHD")), 0, 2); body.Controls.Add(layout);
        }
        private static void Payroll(Panel body, Func<string, Control> get)
        {
            var layout = Ui.Table(2, 1); layout.ColumnStyles[0].Width = 38; layout.ColumnStyles[1].Width = 62;
            FlowLayoutPanel fields; var card = ScrollCard("Thông tin tính lương", out fields);
            AddField(fields, "Mã nhân viên", get("cboMaNV"));

            var dtpTuNgay = new DateTimePicker { Name = "dtpTuNgay", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
            var dtpDenNgay = new DateTimePicker { Name = "dtpDenNgay", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
            var txtThuong = new TextBox { Name = "txtThuong", Text = "0" };
            Ui.BindMoneyInput(txtThuong);
            var lbTrangThaiDuyet = new Label { Name = "lbTrangThaiDuyet", Text = "Chưa duyệt" };

            AddField(fields, "Kỳ lương: Từ ngày", dtpTuNgay, 76);
            AddField(fields, "Kỳ lương: Đến ngày", dtpDenNgay, 76);
            AddField(fields, "Thưởng thêm (₫)", txtThuong, 84);

            get("lbTuNgay").Visible = false;
            get("lbDenNgay").Visible = false;

            string[] names = { "Tên nhân viên|lbTenNV", "Chức vụ|lbChucVu", "Tổng giờ làm|lbTongGio", "Phụ cấp (₫)|lbPhuCap", "Tổng thực nhận (₫)|lbTienLuong" };
            foreach (string entry in names) { var parts = entry.Split('|'); var value = get(parts[1]); value.Font = AppTheme.Font(13.5F, FontStyle.Bold); AddField(fields, parts[0], value, 68); }
            lbTrangThaiDuyet.Font = AppTheme.Font(12.5F, FontStyle.Bold);
            AddField(fields, "Trạng thái bảng lương", lbTrangThaiDuyet, 68);

            var bottomActions = Ui.Table(2, 1); bottomActions.Dock = DockStyle.Bottom; bottomActions.Height = 56;
            var btnDuyet = new RoundedButton { Name = "btnDuyetLuong", Text = "✓ Duyệt lương", Tag = "highlight", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 0) };
            var pay = (Button)get("btnThanhToan"); pay.Text = "Thanh toán lương"; pay.Tag = "primary"; pay.Dock = DockStyle.Fill; pay.Margin = new Padding(6, 0, 0, 0);
            bottomActions.Controls.Add(btnDuyet, 0, 0);
            bottomActions.Controls.Add(pay, 1, 0);
            card.Controls.Add(bottomActions);

            var tables = Ui.Table(1, 2); tables.Controls.Add(Ui.Card("Ca làm của nhân viên trong kỳ", get("dgvCaLam")), 0, 0); tables.Controls.Add(Ui.Card("Lịch sử trả lương", get("dgvTinhLuong")), 0, 1);
            layout.Controls.Add(card, 0, 0); layout.Controls.Add(tables, 1, 0); body.Controls.Add(layout);
        }
    }
}
