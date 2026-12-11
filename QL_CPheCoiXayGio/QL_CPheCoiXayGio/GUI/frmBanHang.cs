using QL_CaPhe.DAO;
using QL_CaPhe.POJO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmBanHang : Form
    {
        public Panel pn_BanHang;
        private readonly ComboBox cboBan;
        private string activePendingCode;

        public frmBanHang()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            cboBan = (ComboBox)Controls.Find("cboBan", true).First();
            CartWorkflow.Attach(this, dgvCTHD, capNhatTongTien_SL);

            var actions = (FlowLayoutPanel)Controls.Find("cartActions", true).First();
            actions.Height = 90;
            actions.WrapContents = true;
            var btnSaveDraft = Ui.Button("Lưu tạm (Chưa TT)");
            btnSaveDraft.Size = new Size(170, 36);
            btnSaveDraft.Click += (s, e) => SaveDraftOrder();
            var btnPendingList = Ui.Button("Đơn chờ TT", "highlight");
            btnPendingList.Size = new Size(170, 36);
            btnPendingList.Click += (s, e) => OpenPendingOrdersDialog();
            actions.Controls.Add(btnSaveDraft);
            actions.Controls.Add(btnPendingList);

            loadSanPham();
            loadNhanVien();
            capNhatTongTien_SL();
            AttachSalesTabs();
        }

        // Tích hợp mục Hóa đơn bán ngay trong giao diện Bán hàng
        private void AttachSalesTabs()
        {
            var posViewport = Controls.Find("pageScroll", false).FirstOrDefault();
            if (posViewport == null) return;
            Controls.Remove(posViewport);

            var wrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6), Tag = "canvas" };
            var contentHost = new Panel { Dock = DockStyle.Fill, Tag = "canvas" };
            var invoiceHost = new Panel { Dock = DockStyle.Fill, Tag = "canvas", Visible = false };
            posViewport.Dock = DockStyle.Fill;
            contentHost.Controls.Add(posViewport);
            contentHost.Controls.Add(invoiceHost);

            var tabs = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, WrapContents = false, Padding = new Padding(2, 2, 2, 6) };
            var btnTabPos = new RoundedButton { Text = "▤   Lập đơn bán hàng", Size = new Size(216, 46), Margin = new Padding(4, 0, 12, 8), Selected = true };
            var btnTabInvoices = new RoundedButton { Text = "🧾   Hóa đơn bán", Size = new Size(200, 46), Margin = new Padding(0, 0, 12, 8) };

            btnTabPos.Click += (s, e) =>
            {
                btnTabPos.Selected = true;
                btnTabInvoices.Selected = false;
                invoiceHost.Visible = false;
                posViewport.Visible = true;
                loadSanPham();
            };
            btnTabInvoices.Click += (s, e) =>
            {
                btnTabPos.Selected = false;
                btnTabInvoices.Selected = true;
                posViewport.Visible = false;
                invoiceHost.Visible = true;
                Ui.ShowPage(invoiceHost, new frmDM_HoaDonBan());
            };

            tabs.Controls.Add(btnTabPos);
            tabs.Controls.Add(btnTabInvoices);
            wrapper.Controls.Add(contentHost);
            wrapper.Controls.Add(tabs);
            Controls.Add(wrapper);
            Controls.SetChildIndex(wrapper, 0);
            AppTheme.Apply(wrapper);
        }

        private void loadNhanVien()
        {
            cboNhanVien.DisplayMember = "TenNhanVien";
            cboNhanVien.ValueMember = "MaNhanVien";
            cboNhanVien.DataSource = NhanVien.LayDanhSachNhanVienBanHang();
            string currentEmp = Properties.Settings.Default.MaNV;
            if (!string.IsNullOrWhiteSpace(currentEmp))
            {
                try { cboNhanVien.SelectedValue = currentEmp; } catch { }
            }
        }

        private void loadSanPham()
        {
            dgvSanPham.DataSource = SanPham.LayDSSanPham().Select(sp => new { sp.MaSanPham, sp.TenSanPham, sp.GiaBan }).ToList();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvSanPham.DataSource = SanPham.TimSanPham(txtSanPham.Text).Select(sp => new { sp.MaSanPham, sp.TenSanPham, sp.GiaBan }).ToList();
        }

        private void txtSanPham_TextChanged(object sender, EventArgs e) { btnTim_Click(sender, e); }

        private void btnChon_Click(object sender, EventArgs e)
        {
            try
            {
                var row = CatalogEditor.Selected(dgvSanPham);
                int quantity;
                if (row == null) throw new InvalidOperationException("Vui lòng chọn món. Nếu món không còn trong thực đơn, đề xuất món khác hoặc hủy đơn.");
                if (!int.TryParse(txtSoLuong.Text, out quantity) || quantity <= 0) throw new InvalidOperationException("Số lượng phải là số nguyên lớn hơn 0.");
                CartWorkflow.Add(dgvCTHD, new WorkflowLine
                {
                    Code = Convert.ToString(row.Cells["MaSanPham"].Value),
                    Name = Convert.ToString(row.Cells["TenSanPham"].Value),
                    Quantity = quantity,
                    UnitPrice = Convert.ToInt32(row.Cells["GiaBan"].Value)
                }, false);
                txtSoLuong.Clear();
                capNhatTongTien_SL();
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private int tinhTongTien() { return CartWorkflow.Read(dgvCTHD).Sum(line => line.Amount); }
        private int tinhTongSL() { return CartWorkflow.Read(dgvCTHD).Sum(line => line.Quantity); }

        private void capNhatTongTien_SL()
        {
            lbTongTien.Text = WorkflowReceipt.FormatNumber(tinhTongTien());
            lbTongSoLuong.Text = tinhTongSL().ToString();
            lbTongTien.Visible = lbTongSoLuong.Visible = true;
            if (dgvCTHD.Rows.Count == 0) activePendingCode = null;
            btnThanhToan.Enabled = dgvCTHD.Rows.Count > 0 && cboNhanVien.SelectedValue != null;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvCTHD.SelectedRows.Cast<DataGridViewRow>().ToArray())
                if (!row.IsNewRow) dgvCTHD.Rows.Remove(row);
            capNhatTongTien_SL();
        }

        private void SaveDraftOrder()
        {
            try
            {
                var lines = CartWorkflow.Read(dgvCTHD);
                WorkflowDAO.ValidateLines(lines, false);
                if (cboNhanVien.SelectedValue == null) throw new InvalidOperationException("Vui lòng chọn nhân viên bán hàng.");
                string tableCode = Convert.ToString(cboBan.SelectedItem ?? "Mang đi");
                string code = WorkflowDAO.SaveDraftSale(Convert.ToString(cboNhanVien.SelectedValue), lines, tableCode, activePendingCode);
                activePendingCode = null;
                dgvCTHD.Rows.Clear();
                capNhatTongTien_SL();
                MessageBox.Show(this, "Đã lưu đơn tạm (Chưa thanh toán): " + code + " - " + tableCode, "Lưu đơn tạm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private void OpenPendingOrdersDialog()
        {
            using (var dlg = WorkflowDialogs.Dialog("Danh sách đơn chờ thanh toán", new Size(860, 560)))
            {
                var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
                Action reload = () =>
                {
                    var dt = DanhMucDAO.Read("SELECT h.MaHoaDon, h.ThoiGianLap, ISNULL(n.TenNhanVien, h.MaNhanVien) AS NhanVien, h.TongTien, h.GhiChu FROM HoaDon h LEFT JOIN NhanVien n ON n.MaNhanVien = h.MaNhanVien WHERE h.GhiChu LIKE 'Pending%' ORDER BY h.ThoiGianLap DESC;");
                    var view = new DataTable();
                    view.Columns.Add("MaHoaDon", typeof(string));
                    view.Columns.Add("Ban", typeof(string));
                    view.Columns.Add("ThoiGianLap", typeof(DateTime));
                    view.Columns.Add("NhanVien", typeof(string));
                    view.Columns.Add("TongTien", typeof(int));
                    view.Columns.Add("TrangThai", typeof(string));
                    foreach (DataRow r in dt.Rows)
                    {
                        string note = Convert.ToString(r["GhiChu"]);
                        view.Rows.Add(
                            Convert.ToString(r["MaHoaDon"]),
                            PaymentConfirmation.ExtractTable(note),
                            r["ThoiGianLap"],
                            Convert.ToString(r["NhanVien"]),
                            Convert.ToInt32(r["TongTien"]),
                            PaymentConfirmation.ParseStatus(note));
                    }
                    grid.DataSource = view;
                    if (grid.Columns.Contains("MaHoaDon")) grid.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
                    if (grid.Columns.Contains("Ban")) grid.Columns["Ban"].HeaderText = "Bàn / Khu vực";
                    if (grid.Columns.Contains("ThoiGianLap")) { grid.Columns["ThoiGianLap"].HeaderText = "Thời gian lập"; grid.Columns["ThoiGianLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"; }
                    if (grid.Columns.Contains("NhanVien")) grid.Columns["NhanVien"].HeaderText = "Nhân viên";
                    if (grid.Columns.Contains("TongTien")) grid.Columns["TongTien"].HeaderText = "Tổng tiền (₫)";
                    if (grid.Columns.Contains("TrangThai")) grid.Columns["TrangThai"].HeaderText = "Trạng thái";
                    AppTheme.Apply(grid);
                };
                reload();

                var bar = Ui.Table(4, 1); bar.Dock = DockStyle.Bottom; bar.Height = 56;
                var btnPayNow = Ui.Button("Thanh toán ngay", "primary"); btnPayNow.Dock = DockStyle.Fill;
                var btnLoadCart = Ui.Button("Mở lại đơn"); btnLoadCart.Dock = DockStyle.Fill;
                var btnCancelOrder = Ui.Button("Hủy đơn", "danger"); btnCancelOrder.Dock = DockStyle.Fill;
                var btnClose = Ui.Button("Đóng"); btnClose.Dock = DockStyle.Fill; btnClose.DialogResult = DialogResult.Cancel;

                btnPayNow.Click += (s, e) =>
                {
                    try
                    {
                        var row = CatalogEditor.Selected(grid);
                        if (row == null) throw new InvalidOperationException("Vui lòng chọn đơn cần thanh toán.");
                        string code = Convert.ToString(row.Cells["MaHoaDon"].Value);
                        int total = Convert.ToInt32(row.Cells["TongTien"].Value);
                        string table = Convert.ToString(row.Cells["Ban"].Value);
                        var payment = WorkflowDialogs.Payment(dlg, total);
                        if (payment == null) return;
                        payment.TableCode = table;
                        var receipt = WorkflowDAO.PayPendingInvoice(code, payment);
                        reload();
                        WorkflowDialogs.Receipt(dlg, receipt, null, true);
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };

                btnLoadCart.Click += (s, e) =>
                {
                    try
                    {
                        var row = CatalogEditor.Selected(grid);
                        if (row == null) throw new InvalidOperationException("Vui lòng chọn đơn cần mở lại.");
                        string code = Convert.ToString(row.Cells["MaHoaDon"].Value);
                        string table = Convert.ToString(row.Cells["Ban"].Value);
                        var receipt = WorkflowDAO.ReadReceipt(false, code);
                        dgvCTHD.Rows.Clear();
                        foreach (var line in receipt.Lines) CartWorkflow.Add(dgvCTHD, line, false);
                        activePendingCode = code;
                        if (!string.IsNullOrWhiteSpace(table) && cboBan.Items.Contains(table)) cboBan.SelectedItem = table;
                        capNhatTongTien_SL();
                        dlg.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };

                btnCancelOrder.Click += (s, e) =>
                {
                    try
                    {
                        var row = CatalogEditor.Selected(grid);
                        if (row == null) throw new InvalidOperationException("Vui lòng chọn đơn cần hủy.");
                        string code = Convert.ToString(row.Cells["MaHoaDon"].Value);
                        string reason = WorkflowDialogs.Input(dlg, "Lý do hủy đơn " + code, "Khách đổi ý");
                        if (reason == null) return;
                        WorkflowDAO.CancelInvoice(code, reason);
                        reload();
                    }
                    catch (Exception ex) { WorkflowDialogs.Error(dlg, ex); }
                };

                bar.Controls.Add(btnPayNow, 0, 0);
                bar.Controls.Add(btnLoadCart, 1, 0);
                bar.Controls.Add(btnCancelOrder, 2, 0);
                bar.Controls.Add(btnClose, 3, 0);
                dlg.Controls.Add(Ui.Card("Các hóa đơn lưu tạm chưa thanh toán", grid));
                dlg.Controls.Add(bar);
                WorkflowDialogs.Ready(dlg);
                dlg.ShowDialog(this.TopLevelControl as Form ?? this);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            btnThanhToan.Enabled = false;
            try
            {
                var lines = CartWorkflow.Read(dgvCTHD);
                int total = WorkflowDAO.ValidateLines(lines, false);
                if (cboNhanVien.SelectedValue == null) throw new InvalidOperationException("Vui lòng chọn nhân viên bán hàng.");
                string tableCode = Convert.ToString(cboBan.SelectedItem ?? "Mang đi");
                var draft = WorkflowDAO.PreviewSale(Convert.ToString(cboNhanVien.SelectedValue), lines, tableCode);
                if (!WorkflowDialogs.Receipt(this, draft, "Thông tin đúng →")) return;
                var payment = WorkflowDialogs.Payment(this, total);
                if (payment == null) return;
                payment.TableCode = tableCode;

                var receipt = WorkflowDAO.SaveSale(Convert.ToString(cboNhanVien.SelectedValue), lines, payment, activePendingCode);
                activePendingCode = null;
                dgvCTHD.Rows.Clear();
                capNhatTongTien_SL();
                WorkflowDialogs.Receipt(this, receipt, null, true);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); loadSanPham(); }
            finally { capNhatTongTien_SL(); }
        }
    }
}
