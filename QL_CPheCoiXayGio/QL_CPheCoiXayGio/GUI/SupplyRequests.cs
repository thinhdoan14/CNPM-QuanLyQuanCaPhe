using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace QL_CaPhe.GUI
{
    internal static class SupplyRequests
    {
        public static void Write(string path, IList<WorkflowLine> lines)
        {
            if (lines == null || lines.Count == 0 || lines.Any(line => line.Quantity <= 0 || string.IsNullOrWhiteSpace(line.Code)) || lines.Select(line => line.Code).Distinct().Count() != lines.Count) throw new InvalidOperationException("Chọn ít nhất một nguyên liệu, không trùng mã và số lượng lớn hơn 0.");
            new XDocument(new XElement("YeuCauNhapHang", new XAttribute("NgayLap", DateTime.Now.ToString("o")), lines.Select(line => new XElement("NguyenLieu", new XAttribute("Ma", line.Code), new XAttribute("SoLuong", line.Quantity))))).Save(path);
        }
        public static List<WorkflowLine> Read(string path)
        {
            if (new FileInfo(path).Length > 1024 * 1024) throw new InvalidOperationException("Tệp yêu cầu quá lớn.");
            using (var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                var document = XDocument.Load(reader); var seen = new HashSet<string>();
                if (document.Root == null || document.Root.Name != "YeuCauNhapHang") throw new InvalidOperationException("Tệp không phải yêu cầu nhập hàng của Cối Xay Gió.");
                var inventory = DanhMucDAO.Read("SELECT MaNguyenLieu,TenNguyenLieu,SoLuongTon FROM NguyenLieu;");
                var lines = new List<WorkflowLine>();
                foreach (var element in document.Root.Elements("NguyenLieu"))
                {
                    string code = (string)element.Attribute("Ma"); int quantity;
                    if (string.IsNullOrWhiteSpace(code) || !seen.Add(code) || !int.TryParse((string)element.Attribute("SoLuong"), out quantity) || quantity <= 0 || lines.Count >= 1000) throw new InvalidOperationException("Yêu cầu có mã/số lượng không hợp lệ hoặc trùng nguyên liệu.");
                    var row = inventory.Rows.Cast<DataRow>().FirstOrDefault(item => Convert.ToString(item["MaNguyenLieu"]) == code);
                    if (row == null) throw new InvalidOperationException("Nguyên liệu không còn trong hệ thống: " + code);
                    lines.Add(new WorkflowLine { Code = code, Name = Convert.ToString(row["TenNguyenLieu"]), Quantity = quantity });
                }
                if (lines.Count == 0) throw new InvalidOperationException("Yêu cầu chưa có nguyên liệu.");
                return lines;
            }
        }
        private static DataGridView Grid(DataTable data, bool import)
        {
            var grid = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = false };
            foreach (DataColumn column in data.Columns) grid.Columns.Add(new DataGridViewTextBoxColumn { Name = column.ColumnName, DataPropertyName = column.ColumnName });
            grid.DataSource = data;
            grid.DataError += (s, e) => { e.ThrowException = false; e.Cancel = true; };
            foreach (DataGridViewColumn column in grid.Columns) column.ReadOnly = column.Name != "SoLuongNhap" && column.Name != "GiaNhap";
            grid.Columns["MaNguyenLieu"].HeaderText = "Mã"; grid.Columns["TenNguyenLieu"].HeaderText = "Nguyên liệu";
            grid.Columns["SoLuongTon"].HeaderText = "Tồn hiện tại"; grid.Columns["SoLuongNhap"].HeaderText = import ? "Số lượng thực nhận" : "Số lượng yêu cầu";
            if (import) grid.Columns["GiaNhap"].HeaderText = "Đơn giá thực nhập";
            return grid;
        }
        private static List<WorkflowLine> Lines(DataTable data, bool import)
        {
            var lines = new List<WorkflowLine>();
            foreach (DataRow row in data.Rows)
            {
                int quantity = row.IsNull("SoLuongNhap") ? 0 : Convert.ToInt32(row["SoLuongNhap"]);
                if (quantity < 0) throw new InvalidOperationException("Số lượng không được âm.");
                if (quantity == 0) continue;
                lines.Add(new WorkflowLine { Code = Convert.ToString(row["MaNguyenLieu"]), Name = Convert.ToString(row["TenNguyenLieu"]), Quantity = quantity, UnitPrice = import ? Convert.ToInt32(row["GiaNhap"]) : 0 });
            }
            if (lines.Count == 0) throw new InvalidOperationException("Chọn ít nhất một nguyên liệu và số lượng lớn hơn 0.");
            if (import) WorkflowDAO.ValidateLines(lines, true);
            return lines;
        }
        public static void Manage(Form owner)
        {
            if (Properties.Settings.Default.LoaiTK != "QL") throw new InvalidOperationException("Chức năng này dành cho người quản lý.");
            var data = DanhMucDAO.Read("SELECT MaNguyenLieu,TenNguyenLieu,ISNULL(SoLuongTon,0) AS SoLuongTon FROM NguyenLieu ORDER BY TenNguyenLieu;");
            data.Columns.Add(new DataColumn("SoLuongNhap", typeof(int)) { DefaultValue = 0 });
            using (var dialog = WorkflowDialogs.Dialog("Kiểm tra tồn kho và yêu cầu nhập hàng", new Size(860, 580)))
            {
                var grid = Grid(data, false); var caption = Ui.Label("Kiểm tra tồn kho, nhập số lượng cần mua. Lưu yêu cầu để giao cho nhân viên kho.", 11, true); caption.Height = 65;
                var buttons = Ui.Table(3, 1); buttons.Dock = DockStyle.Bottom; buttons.Height = 58;
                var print = Ui.Button("Xem / In yêu cầu"); print.Dock = DockStyle.Fill;
                print.Click += (s, e) => { try { if (!grid.EndEdit()) return; WorkflowDialogs.Receipt(dialog, new WorkflowReceipt { Title = "YÊU CẦU NHẬP NGUYÊN LIỆU", Code = "YÊU CẦU", Date = DateTime.Now, Employee = "Quản lý cửa hàng", Lines = Lines(data, false), ShowPrices = false, Note = "Giao danh sách này cho nhân viên kho để liên hệ nhà cung cấp." }); } catch (Exception ex) { WorkflowDialogs.Error(dialog, ex); } };
                var save = Ui.Button("Lưu yêu cầu gửi kho", "primary"); save.Dock = DockStyle.Fill;
                save.Click += (s, e) => {
                    try { if (!grid.EndEdit()) return; var lines = Lines(data, false); using (var file = new SaveFileDialog { Filter = "Yêu cầu nhập hàng (*.xml)|*.xml", FileName = "YeuCauNhapHang.xml" }) if (file.ShowDialog(dialog) == DialogResult.OK) { Write(file.FileName, lines); MessageBox.Show(dialog, "Đã lưu yêu cầu. Nhân viên kho mở tệp này bằng nút Nhận yêu cầu nhập.", "Yêu cầu nhập hàng"); } }
                    catch (Exception ex) { WorkflowDialogs.Error(dialog, ex); }
                };
                var close = Ui.Button("Đóng"); close.Dock = DockStyle.Fill; close.DialogResult = DialogResult.Cancel;
                buttons.Controls.Add(print, 0, 0); buttons.Controls.Add(save, 1, 0); buttons.Controls.Add(close, 2, 0);
                dialog.Controls.Add(grid); dialog.Controls.Add(caption); dialog.Controls.Add(buttons); WorkflowDialogs.Ready(dialog); dialog.ShowDialog(owner.TopLevelControl as Form ?? owner);
            }
        }
        public static List<WorkflowLine> Receive(Form owner)
        {
            string path;
            using (var file = new OpenFileDialog { Filter = "Yêu cầu nhập hàng (*.xml)|*.xml" }) { if (file.ShowDialog(owner.TopLevelControl as Form ?? owner) != DialogResult.OK) return null; path = file.FileName; }
            var requested = Read(path); var inventory = DanhMucDAO.Read("SELECT MaNguyenLieu,TenNguyenLieu,ISNULL(SoLuongTon,0) AS SoLuongTon FROM NguyenLieu;");
            var data = inventory.Clone(); data.Columns.Add("SoLuongNhap", typeof(int)); data.Columns.Add("GiaNhap", typeof(int));
            foreach (var line in requested) { var row = inventory.Rows.Cast<DataRow>().First(item => Convert.ToString(item["MaNguyenLieu"]) == line.Code); data.Rows.Add(row[0], row[1], row[2], line.Quantity, 0); }
            using (var dialog = WorkflowDialogs.Dialog("Đối chiếu yêu cầu và hàng thực nhận", new Size(860, 580)))
            {
                var grid = Grid(data, true); var caption = Ui.Label("Đối chiếu danh sách từ quản lý với nhà cung cấp. Nhập số lượng thực nhận và đơn giá trước khi lập phiếu.", 11, true); caption.Height = 70;
                var accept = Ui.Button("Đưa vào phiếu nhập", "primary"); accept.Dock = DockStyle.Bottom; accept.Height = 54;
                List<WorkflowLine> result = null;
                accept.Click += (s, e) => { try { if (!grid.EndEdit()) return; result = Lines(data, true); dialog.DialogResult = DialogResult.OK; } catch (Exception ex) { WorkflowDialogs.Error(dialog, ex); } };
                dialog.Controls.Add(grid); dialog.Controls.Add(caption); dialog.Controls.Add(accept); WorkflowDialogs.Ready(dialog);
                return dialog.ShowDialog(owner.TopLevelControl as Form ?? owner) == DialogResult.OK ? result : null;
            }
        }
    }
}
