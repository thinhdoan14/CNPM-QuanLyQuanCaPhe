using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    public partial class frmNhapHang : Form
    {
        public Panel pnNhapHang;
        public frmNhapHang()
        {
            InitializeComponent();
            ModernScreens.Build(this);
            CartWorkflow.Attach(this, dgvCTPN, capNhatTongTien_SL);
            var actions = Controls.Find("cartActions", true).First();
            actions.Height = 90;
            ((FlowLayoutPanel)actions).WrapContents = true;
            var request = Ui.Button("Nhận yêu cầu nhập");
            request.Size = new Size(170, 36);
            request.Click += (s, e) => ReceiveRequest();
            actions.Controls.Add(request);
            var list = Ui.Button("Danh sách gửi NCC");
            list.Size = new Size(170, 36);
            list.Click += (s, e) =>
            {
                try { WorkflowDialogs.Receipt(this, Draft("DANH SÁCH NHẬP GỬI NHÀ CUNG CẤP")); }
                catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
            };
            actions.Controls.Add(list);
            loadNCC();
            loadNhanVien();
            loadNguyenLieu();
            capNhatTongTien_SL();
        }

        private void loadNCC()
        {
            cboNCC.DisplayMember = "TenNhaCungCap";
            cboNCC.ValueMember = "MaNhaCungCap";
            cboNCC.DataSource = NhaCungCap.LayDSNhaCungCap();
        }

        private void loadNhanVien()
        {
            cboNhanVienKho.DisplayMember = "TenNhanVien";
            cboNhanVienKho.ValueMember = "MaNhanVien";
            cboNhanVienKho.DataSource = NhanVien.LayDanhSachNhanVienKho();
            string currentEmp = Properties.Settings.Default.MaNV;
            if (!string.IsNullOrWhiteSpace(currentEmp))
            {
                try { cboNhanVienKho.SelectedValue = currentEmp; } catch { }
            }
        }

        private void loadNguyenLieu() { dgvNguyenLieu.DataSource = NguyenLieu.LayDSNguyenLieu(); }
        private void txtNguyenLieu_TextChanged(object sender, EventArgs e) { btnTimNL_Click(sender, e); }
        private void btnTimNL_Click(object sender, EventArgs e) { dgvNguyenLieu.DataSource = NguyenLieu.TimNguyenLieu(txtNguyenLieu.Text); }

        private void btnChon_Click(object sender, EventArgs e)
        {
            try
            {
                var row = CatalogEditor.Selected(dgvNguyenLieu);
                int quantity, price;
                if (row == null) throw new InvalidOperationException("Vui lòng chọn nguyên liệu.");
                if (!int.TryParse(txtSoLuong.Text.Trim(), out quantity) || !Ui.ParseMoney(txtGiaNhap.Text, out price) || quantity <= 0 || price <= 0)
                    throw new InvalidOperationException("Số lượng và giá nhập phải là số nguyên lớn hơn 0.");
                CartWorkflow.Add(dgvCTPN, new WorkflowLine
                {
                    Code = Convert.ToString(row.Cells["MaNguyenLieu"].Value),
                    Name = Convert.ToString(row.Cells["TenNguyenLieu"].Value),
                    Quantity = quantity,
                    UnitPrice = price
                }, true);
                txtSoLuong.Clear();
                txtGiaNhap.Clear();
                capNhatTongTien_SL();
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private int tinhTongTien() { return CartWorkflow.Read(dgvCTPN).Sum(line => line.Amount); }
        private int tinhTongSL() { return CartWorkflow.Read(dgvCTPN).Sum(line => line.Quantity); }

        private void capNhatTongTien_SL()
        {
            lbTongTien.Text = WorkflowReceipt.FormatNumber(tinhTongTien());
            lbTongSoLuong.Text = tinhTongSL().ToString();
            lbTongTien.Visible = lbTongSoLuong.Visible = true;
            btnThanhToan.Enabled = dgvCTPN.Rows.Count > 0 && cboNhanVienKho.SelectedValue != null && cboNCC.SelectedValue != null;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvCTPN.SelectedRows.Cast<DataGridViewRow>().ToArray())
                if (!row.IsNewRow) dgvCTPN.Rows.Remove(row);
            capNhatTongTien_SL();
        }

        private WorkflowReceipt Draft(string title)
        {
            var lines = CartWorkflow.Read(dgvCTPN);
            WorkflowDAO.ValidateLines(lines, true);
            if (cboNhanVienKho.SelectedValue == null || cboNCC.SelectedValue == null)
                throw new InvalidOperationException("Vui lòng chọn nhân viên kho và nhà cung cấp.");
            return new WorkflowReceipt { Title = title, Code = "CHƯA HOÀN TẤT", Date = DateTime.Now, Employee = cboNhanVienKho.Text, Party = cboNCC.Text, Lines = lines };
        }

        private void ReceiveRequest()
        {
            try
            {
                var lines = SupplyRequests.Receive(this);
                if (lines == null) return;
                if (dgvCTPN.Rows.Count > 0 && MessageBox.Show(this.TopLevelControl as Form ?? this, "Thay phiếu đang nhập bằng yêu cầu đã chọn?", "Nhận yêu cầu", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                dgvCTPN.Rows.Clear();
                foreach (var line in lines) CartWorkflow.Add(dgvCTPN, line, true);
                capNhatTongTien_SL();
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            btnThanhToan.Enabled = false;
            try
            {
                var draft = Draft("PHIẾU NHẬP KIỂM TRA");
                if (!WorkflowDialogs.Check(this, "Kiểm tra hàng nhà cung cấp giao", "Đối chiếu nguyên liệu, số lượng và chất lượng thực nhận với danh sách đã yêu cầu. Nếu thiếu/sai hoặc hàng có vấn đề, quay lại sửa phiếu và liên hệ nhà cung cấp; chưa cập nhật tồn kho.", "Hàng đúng, đủ và đã được kiểm tra")) return;
                if (!WorkflowDialogs.Receipt(this, draft, "Phiếu đúng →")) return;
                if (!WorkflowDialogs.Check(this, "Thanh toán nhà cung cấp", "Nhà cung cấp: " + cboNCC.Text + "\nSố tiền: " + WorkflowReceipt.Money(draft.Total) + "\nThanh toán và kiểm tra với nhà cung cấp trước khi xác nhận. Hoàn tất sẽ lưu phiếu và cộng đúng số lượng thực nhập vào tồn kho.", "Đã thanh toán cho nhà cung cấp")) return;
                var receipt = WorkflowDAO.SaveImport(Convert.ToString(cboNhanVienKho.SelectedValue), Convert.ToString(cboNCC.SelectedValue), draft.Lines, true, true);
                dgvCTPN.Rows.Clear();
                capNhatTongTien_SL();
                loadNguyenLieu();
                WorkflowDialogs.Receipt(this, receipt, null, true);
            }
            catch (Exception ex) { WorkflowDialogs.Error(this, ex); }
            finally { capNhatTongTien_SL(); }
        }
    }
}
