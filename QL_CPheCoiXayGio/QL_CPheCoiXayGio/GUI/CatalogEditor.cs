using QL_CaPhe.DAO;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    internal static class CatalogEditor
    {
        public static DataGridViewRow Selected(DataGridView grid)
        {
            return grid.SelectedRows.Count == 0 ? null : grid.SelectedRows[0];
        }
        public static string Value(DataGridViewRow row, string column)
        {
            return Convert.ToString(row.Cells[column].Value);
        }
        public static void Filter(DataGridView grid, string column, string text)
        {
            var table = grid.DataSource as DataTable;
            if (table == null) return;
            var escaped = new StringBuilder();
            foreach (char c in text)
            {
                if (c == '\'') escaped.Append("''");
                else if (c == '[' || c == ']' || c == '%' || c == '*') escaped.Append('[').Append(c).Append(']');
                else escaped.Append(c);
            }
            table.DefaultView.RowFilter = column + " LIKE '%" + escaped + "%'";
        }
        public static void Deleted(DeleteResult result)
        {
            MessageBox.Show(result == DeleteResult.StoppedSelling
                ? "Bản ghi đã có giao dịch liên quan nên được chuyển sang Tạm ngưng / Ngừng sử dụng. Lịch sử vẫn được giữ nguyên."
                : result == DeleteResult.HasHistory ? "Hồ sơ đã có dữ liệu liên quan nên không thể xóa hẳn. Lịch sử vẫn được giữ nguyên."
                : result == DeleteResult.Deleted ? "Đã xóa." : "Bản ghi này không còn trong danh sách.", "Thông báo");
        }
        public static void Error(string action, Exception error)
        {
            MessageBox.Show("Không thể " + action + ".\n" + error.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
