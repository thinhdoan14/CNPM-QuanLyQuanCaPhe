using QL_CaPhe.DAO;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    internal static class CartWorkflow
    {
        public static List<WorkflowLine> Read(DataGridView grid)
        {
            return grid.Rows.Cast<DataGridViewRow>().Where(row => !row.IsNewRow).Select(row => new WorkflowLine {
                Code = Convert.ToString(row.Cells[0].Value), Name = Convert.ToString(row.Cells[1].Value), UnitPrice = Convert.ToInt32(row.Cells["Gia"].Value),
                Quantity = Convert.ToInt32(row.Cells["SoLuong"].Value), Note = grid.Columns.Contains("GhiChu") ? Convert.ToString(row.Cells["GhiChu"].Value) : "" }).ToList();
        }
        public static void Add(DataGridView grid, WorkflowLine line, bool import)
        {
            WorkflowDAO.ValidateLines(new List<WorkflowLine> { line }, import);
            var existing = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => Convert.ToString(row.Cells[0].Value) == line.Code);
            int quantity = existing == null ? line.Quantity : checked(Convert.ToInt32(existing.Cells["SoLuong"].Value) + line.Quantity);
            if (existing != null && Convert.ToInt32(existing.Cells["Gia"].Value) != line.UnitPrice)
                throw new InvalidOperationException("Mỗi mặt hàng trong một phiếu có một đơn giá. Bỏ dòng cũ để nhập lại đúng giá, hoặc lập phiếu riêng cho lô có giá khác.");
            int amount = checked(quantity * line.UnitPrice);
            int total = checked(Read(grid).Where(item => item.Code != line.Code).Sum(item => item.Amount) + amount);
            if (existing == null) grid.Rows.Add(line.Code, line.Name, line.UnitPrice, quantity, amount, line.Note ?? "");
            else { existing.Cells["SoLuong"].Value = quantity; existing.Cells["ThanhTien"].Value = amount; }
        }
        public static void Attach(Form owner, DataGridView grid, Action changed)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú", Visible = false });
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, WrapContents = false, Name = "cartActions" };
            var note = Ui.Button("Ghi chú"); note.Size = new Size(170, 36);
            note.Click += (s, e) => {
                var row = CatalogEditor.Selected(grid);
                if (row == null) return;
                string value = WorkflowDialogs.Input(owner, "Ghi chú cho " + Convert.ToString(row.Cells[1].Value), Convert.ToString(row.Cells["GhiChu"].Value));
                if (value != null) row.Cells["GhiChu"].Value = value;
            };
            var cancel = Ui.Button("Hủy toàn bộ phiếu", "danger"); cancel.Size = new Size(170, 36);
            cancel.Click += (s, e) => { if (grid.Rows.Count > 0 && MessageBox.Show(owner.TopLevelControl as Form ?? owner, "Hủy toàn bộ phiếu đang nhập? Chưa có giao dịch nào được lưu.", "Hủy phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { grid.Rows.Clear(); changed(); } };
            toolbar.Controls.Add(note); toolbar.Controls.Add(cancel); grid.Parent.Controls.Add(toolbar); AppTheme.Apply(toolbar);
        }
    }
}
