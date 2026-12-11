using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace QL_CaPhe.GUI
{
    internal static class ReceiptPrinter
    {
        public static string Html(WorkflowReceipt receipt)
        {
            Func<string, string> h = value => WebUtility.HtmlEncode(value ?? "");
            if (!receipt.IsReport)
            {
                var sb = new StringBuilder();
                sb.Append("<!doctype html><html lang='vi'><head><meta charset='utf-8'><title>" + h(receipt.Title) + "</title>");
                sb.Append("<style>@page{size:80mm auto;margin:3mm}body{font-family:'Segoe UI',Arial,sans-serif;width:72mm;max-width:80mm;margin:12px auto;padding:10px;color:#111;font-size:12px;line-height:1.45;border:1px dashed #bbb;background:#fff}");
                sb.Append(".center{text-align:center}.bold{font-weight:700}.line{border-top:1px dashed #444;margin:8px 0}table{width:100%;border-collapse:collapse}th,td{padding:4px 0;vertical-align:top;font-size:12px}.right{text-align:right}.total{font-size:15px;font-weight:700;text-align:right;margin-top:6px}@media print{body{border:none;margin:0;width:72mm}}</style></head><body>");
                sb.Append("<div class='center bold' style='font-size:15px'>CÀ PHÊ CỐI XAY GIÓ</div>");
                sb.Append("<div class='center bold' style='font-size:14px;margin:2px 0 6px 0'>" + h(receipt.Title) + "</div>");
                sb.Append("<div class='line'></div>");
                sb.Append("<div><b>Mã:</b> " + h(receipt.Code) + "</div>");
                sb.Append("<div><b>Ngày:</b> " + receipt.Date.ToString("dd/MM/yyyy HH:mm") + "</div>");
                sb.Append("<div><b>Nhân viên:</b> " + h(receipt.Employee) + "</div>");
                if (!string.IsNullOrWhiteSpace(receipt.Party)) sb.Append("<div><b>Đối tác/Bàn:</b> " + h(receipt.Party) + "</div>");
                sb.Append("<div class='line'></div>");
                sb.Append("<table><thead><tr><th style='text-align:left'>Mặt hàng</th><th class='right'>SL</th>" + (receipt.ShowPrices ? "<th class='right'>Đ.Giá</th><th class='right'>T.Tiền</th>" : "") + "</tr></thead><tbody>");
                foreach (var line in receipt.Lines)
                {
                    sb.Append("<tr><td><b>" + h(line.Name) + "</b>" + (!string.IsNullOrWhiteSpace(line.Note) ? "<br><small>" + h(line.Note) + "</small>" : "") + "</td>");
                    sb.Append("<td class='right'>" + line.Quantity + "</td>");
                    if (receipt.ShowPrices)
                        sb.Append("<td class='right'>" + WorkflowReceipt.FormatNumber(line.UnitPrice) + "</td><td class='right bold'>" + WorkflowReceipt.FormatNumber(line.Amount) + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</tbody></table><div class='line'></div>");
                if (receipt.ShowPrices) sb.Append("<div class='total'>TỔNG CỘNG: " + WorkflowReceipt.Money(receipt.Total) + "</div>");
                if (!string.IsNullOrWhiteSpace(receipt.Payment)) sb.Append("<div style='margin-top:6px'>" + h(receipt.Payment) + "</div>");
                if (!string.IsNullOrWhiteSpace(receipt.Note)) sb.Append("<div style='margin-top:4px;color:#444'>" + h(receipt.Note).Replace("\n", "<br>") + "</div>");
                sb.Append("<div class='line'></div><div class='center' style='font-size:11px'>Cảm ơn quý khách &amp; Hẹn gặp lại!</div></body></html>");
                return sb.ToString();
            }
            var output = new StringBuilder("<!doctype html><html lang='vi'><meta charset='utf-8'><title>" + h(receipt.Title) + "</title><style>body{font-family:'Segoe UI',Arial,sans-serif;max-width:900px;margin:40px auto;color:#20252b}h1{color:#754621}table{width:100%;border-collapse:collapse}td,th{padding:12px;border-bottom:1px solid #ddd;text-align:left}.total{text-align:right;font-weight:bold;font-size:24px}@media print{body{margin:0}}</style><h2>CÀ PHÊ CỐI XAY GIÓ</h2><h1>" + h(receipt.Title) + "</h1>");
            output.Append("<p>Mã: " + h(receipt.Code) + " · Ngày: " + receipt.Date.ToString("dd/MM/yyyy HH:mm") + "</p><p>Người lập: " + h(receipt.Employee) + "</p>");
            if (!string.IsNullOrWhiteSpace(receipt.Party)) output.Append("<p>Đối tác: " + h(receipt.Party) + "</p>");
            output.Append("<table><thead><tr><th>Nội dung</th><th>Giá trị</th></tr></thead><tbody>");
            foreach (var line in receipt.Lines)
                output.Append("<tr><td>" + h(line.Name) + "</td><td>" + h(line.Note) + "</td></tr>");
            output.Append("</tbody></table><p>" + h(receipt.Note).Replace("\n", "<br>") + "</p><p>" + h(receipt.Payment) + "</p></html>");
            return output.ToString();
        }

        public static void Save(Form owner, WorkflowReceipt receipt)
        {
            using (var dialog = new SaveFileDialog { Filter = "Bản in HTML (*.html)|*.html", FileName = "CoiXayGio_" + (string.IsNullOrWhiteSpace(receipt.Code) ? "ChungTu" : receipt.Code) + ".html" })
                if (dialog.ShowDialog(owner) == DialogResult.OK) File.WriteAllText(dialog.FileName, Html(receipt), new UTF8Encoding(false));
        }

        public static IList<string> TextLines(WorkflowReceipt receipt)
        {
            var lines = new List<string>
            {
                "      CÀ PHÊ CỐI XAY GIÓ",
                "      " + receipt.Title,
                "----------------------------------------",
                "Mã: " + receipt.Code,
                "Ngày: " + receipt.Date.ToString("dd/MM/yyyy HH:mm"),
                "Nhân viên: " + receipt.Employee
            };
            if (!string.IsNullOrWhiteSpace(receipt.Party)) lines.Add("Đối tác/Bàn: " + receipt.Party);
            lines.Add("----------------------------------------");
            foreach (var line in receipt.Lines)
            {
                if (receipt.IsReport) { lines.Add(line.Name + ": " + line.Note); continue; }
                lines.Add(line.Name + (string.IsNullOrWhiteSpace(line.Code) ? "" : " (" + line.Code + ")"));
                lines.Add(receipt.ShowPrices
                    ? "  " + line.Quantity + " x " + WorkflowReceipt.FormatNumber(line.UnitPrice) + " = " + WorkflowReceipt.Money(line.Amount)
                    : "  Số lượng: " + line.Quantity);
                if (!string.IsNullOrWhiteSpace(line.Note)) lines.Add("  Ghi chú: " + line.Note);
            }
            lines.Add("----------------------------------------");
            if (receipt.ShowPrices) lines.Add("TỔNG CỘNG: " + WorkflowReceipt.Money(receipt.Total));
            if (!string.IsNullOrWhiteSpace(receipt.Payment)) lines.Add(receipt.Payment);
            if (!string.IsNullOrWhiteSpace(receipt.Note)) lines.Add(receipt.Note);
            if (!receipt.IsReport) lines.Add("   Cảm ơn quý khách & Hẹn gặp lại!");
            return lines;
        }

        internal static bool DrawPage(Graphics graphics, Rectangle bounds, IList<string> lines, ref int position)
        {
            using (var font = new Font("Segoe UI", 9.5F))
            using (var boldFont = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            {
                float y = bounds.Top;
                while (position < lines.Count)
                {
                    string text = lines[position] ?? "";
                    bool isBold = position <= 1 || text.StartsWith("TỔNG");
                    Font f = isBold ? boldFont : font;
                    SizeF size = graphics.MeasureString(text.Length == 0 ? " " : text, f, bounds.Width);
                    float height = Math.Max(f.GetHeight(graphics) + 4, size.Height + 4);
                    if (y + height > bounds.Bottom && y > bounds.Top) return true;
                    graphics.DrawString(text, f, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, height));
                    y += height; position++;
                }
            }
            return false;
        }

        public static void Print(Form owner, WorkflowReceipt receipt, bool autoPrint = false)
        {
            using (var document = new PrintDocument { DocumentName = receipt.Title + " " + receipt.Code })
            {
                IList<string> lines = TextLines(receipt);
                int dynamicHeight = Math.Max(500, 180 + lines.Count * 32);
                document.DefaultPageSettings.Landscape = false;
                document.DefaultPageSettings.PaperSize = new PaperSize("K80", 315, dynamicHeight);
                document.DefaultPageSettings.Margins = new Margins(12, 12, 14, 14);
                int position = 0;
                document.BeginPrint += (s, e) => position = 0;
                document.PrintPage += (s, e) =>
                {
                    Rectangle printArea = new Rectangle(12, 12, Math.Min(285, Math.Max(220, e.PageBounds.Width - 24)), Math.Max(400, e.PageBounds.Height - 24));
                    e.HasMorePages = DrawPage(e.Graphics, printArea, lines, ref position);
                };
                if (autoPrint)
                {
                    document.Print();
                    return;
                }
                using (var dialog = new PrintDialog { Document = document, UseEXDialog = true, AllowSomePages = false })
                    if (dialog.ShowDialog(owner) == DialogResult.OK) document.Print();
            }
        }
    }

    internal static class WorkflowDialogs
    {
        private static Form Window(Form owner) { return owner.TopLevelControl as Form ?? owner; }
        internal static Form Dialog(string title, Size size)
        {
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            var form = new Form { Name = "workflowDialog", Text = title, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(Math.Min(size.Width, area.Width - 60), Math.Min(size.Height, area.Height - 60)), MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false, Font = AppTheme.Font(11), Padding = new Padding(18), AutoScroll = true, AutoScrollMinSize = new Size(size.Width - 40, size.Height - 40) };
            AppTheme.Apply(form);
            return form;
        }
        internal static void Ready(Form dialog) { AppTheme.Register(dialog); dialog.StartPosition = FormStartPosition.CenterParent; }
        public static void Error(Form owner, Exception error)
        {
            string message = error is System.Data.SqlClient.SqlException ? "Không thể lưu dữ liệu. Kiểm tra kết nối và thông tin phiếu; dữ liệu của thao tác này chưa được lưu." : error is OverflowException ? "Số lượng hoặc tổng tiền vượt giới hạn. Vui lòng chia thành các phiếu nhỏ hơn." : error.Message;
            MessageBox.Show(Window(owner), message, "Cối Xay Gió", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Check(Form owner, string title, string details, string confirmation)
        {
            using (var dialog = Dialog(title, new Size(590, 350)))
            {
                var layout = Ui.Table(1, 3); layout.RowStyles.Clear();
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
                var text = new Label { Text = details, Dock = DockStyle.Fill, AutoSize = false, Font = AppTheme.Font(11.5F), Tag = "muted" }; layout.Controls.Add(text, 0, 0);
                var check = new ModernCheckBox { Text = confirmation, Dock = DockStyle.Fill, AutoSize = false, Framed = true, SwitchScale = 1.2F }; layout.Controls.Add(check, 0, 1);
                var buttons = Ui.Table(2, 1); var cancel = Ui.Button("Quay lại / Sửa thông tin"); cancel.Dock = DockStyle.Fill; cancel.DialogResult = DialogResult.Cancel;
                var ok = Ui.Button("Xác nhận", "primary"); ok.Dock = DockStyle.Fill; ok.Enabled = false; ok.DialogResult = DialogResult.OK;
                check.CheckedChanged += (s, e) => ok.Enabled = check.Checked; buttons.Controls.Add(cancel, 0, 0); buttons.Controls.Add(ok, 1, 0); layout.Controls.Add(buttons, 0, 2);
                dialog.Controls.Add(layout); dialog.CancelButton = cancel; Ready(dialog);
                return dialog.ShowDialog(Window(owner)) == DialogResult.OK;
            }
        }

        public static string Input(Form owner, string title, string initial)
        {
            using (var dialog = Dialog(title, new Size(560, 250)))
            {
                var field = new TextBox { Text = initial ?? "", Multiline = true, MaxLength = 500, Dock = DockStyle.Fill };
                var save = Ui.Button("Lưu ghi chú", "primary"); save.Dock = DockStyle.Bottom; save.Height = 50; save.DialogResult = DialogResult.OK;
                dialog.Controls.Add(field); dialog.Controls.Add(save); Ready(dialog);
                return dialog.ShowDialog(Window(owner)) == DialogResult.OK ? field.Text.Trim() : null;
            }
        }

        // Hiển thị hóa đơn định dạng dọc Khổ K80 tự động kéo dài theo số dòng
        public static bool Receipt(Form owner, WorkflowReceipt receipt, string continueText = null, bool triggerAutoPrint = false)
        {
            if (receipt.IsReport) return ShowReportDialog(owner, receipt, continueText);

            int itemCount = receipt.Lines == null ? 0 : receipt.Lines.Count;
            int dialogHeight = Math.Min(760, Math.Max(560, 380 + itemCount * 58));
            using (var dialog = Dialog(receipt.Title + " (Khổ K80)", new Size(470, dialogHeight)))
            {
                var main = Ui.Table(1, 2); main.RowStyles.Clear();
                main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                main.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

                var scrollHost = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12, 4, 12, 8), Tag = "canvas" };
                var k80Paper = new RoundedPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(18, 16, 18, 18), Tag = "surface", Radius = 14, HighlightBorder = true };

                var paperStack = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
                Action<Control> addRow = ctrl =>
                {
                    ctrl.Width = Math.Max(260, scrollHost.ClientSize.Width - 68);
                    paperStack.Controls.Add(ctrl);
                };
                scrollHost.Resize += (s, e) =>
                {
                    int w = Math.Max(260, scrollHost.ClientSize.Width - 68);
                    k80Paper.Width = w + 36;
                    foreach (Control c in paperStack.Controls) c.Width = w;
                };

                var storeTitle = new Label { Text = "CÀ PHÊ CỐI XAY GIÓ", Font = AppTheme.Font(13, FontStyle.Bold), Height = 28, TextAlign = ContentAlignment.MiddleCenter };
                var billTitle = new Label { Text = receipt.Title + " (KHỔ K80)", Font = AppTheme.Font(11.5F, FontStyle.Bold), Height = 26, TextAlign = ContentAlignment.MiddleCenter };
                var sep1 = new Label { Text = "--------------------------------------------------------", Height = 18, TextAlign = ContentAlignment.MiddleCenter, Tag = "muted" };
                string metaText = "Mã chứng từ: " + receipt.Code + "\nNgày giờ: " + receipt.Date.ToString("dd/MM/yyyy HH:mm") + "\nNhân viên: " + receipt.Employee + (string.IsNullOrWhiteSpace(receipt.Party) ? "" : "\nĐối tác / Bàn: " + receipt.Party);
                var metaLbl = new Label { Text = metaText, Font = AppTheme.Font(10F), AutoSize = true, MaximumSize = new Size(340, 0), Padding = new Padding(0, 2, 0, 4) };
                var sep2 = new Label { Text = "--------------------------------------------------------", Height = 18, TextAlign = ContentAlignment.MiddleCenter, Tag = "muted" };

                addRow(storeTitle); addRow(billTitle); addRow(sep1); addRow(metaLbl); addRow(sep2);

                if (receipt.Lines != null)
                {
                    foreach (var line in receipt.Lines)
                    {
                        var itemPanel = new Panel { Height = string.IsNullOrWhiteSpace(line.Note) ? 48 : 68, Margin = new Padding(0, 2, 0, 4) };
                        var nameLbl = new Label { Text = line.Name, Font = AppTheme.Font(10.5F, FontStyle.Bold), Dock = DockStyle.Top, Height = 24, TextAlign = ContentAlignment.MiddleLeft };
                        string detailLeft = receipt.ShowPrices ? (line.Quantity + " x " + WorkflowReceipt.FormatNumber(line.UnitPrice) + " đ") : ("Số lượng: " + line.Quantity);
                        string detailRight = receipt.ShowPrices ? WorkflowReceipt.Money(line.Amount) : "";
                        var priceRow = Ui.Table(2, 1); priceRow.Dock = DockStyle.Top; priceRow.Height = 22;
                        priceRow.ColumnStyles[0].Width = 55; priceRow.ColumnStyles[1].Width = 45;
                        priceRow.Controls.Add(new Label { Text = "  " + detailLeft, Font = AppTheme.Font(9.5F), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Tag = "muted" }, 0, 0);
                        priceRow.Controls.Add(new Label { Text = detailRight, Font = AppTheme.Font(10F, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight }, 1, 0);
                        if (!string.IsNullOrWhiteSpace(line.Note))
                        {
                            var noteLbl = new Label { Text = "  Ghi chú: " + line.Note, Font = AppTheme.Font(9F, FontStyle.Italic), Dock = DockStyle.Bottom, Height = 20, Tag = "muted" };
                            itemPanel.Controls.Add(noteLbl);
                        }
                        itemPanel.Controls.Add(priceRow);
                        itemPanel.Controls.Add(nameLbl);
                        addRow(itemPanel);
                    }
                }

                var sep3 = new Label { Text = "--------------------------------------------------------", Height = 18, TextAlign = ContentAlignment.MiddleCenter, Tag = "muted" };
                addRow(sep3);

                if (receipt.ShowPrices)
                {
                    var totalLbl = new Label { Name = "receiptTotal", Text = "TỔNG CỘNG: " + WorkflowReceipt.Money(receipt.Total), Font = AppTheme.Font(14F, FontStyle.Bold), Height = 34, TextAlign = ContentAlignment.MiddleRight };
                    addRow(totalLbl);
                }

                if (!string.IsNullOrWhiteSpace(receipt.Payment))
                {
                    var payLbl = new Label { Text = receipt.Payment, Font = AppTheme.Font(10F, FontStyle.Bold), AutoSize = true, MaximumSize = new Size(340, 0), Padding = new Padding(0, 4, 0, 2) };
                    addRow(payLbl);
                }
                if (!string.IsNullOrWhiteSpace(receipt.Note))
                {
                    var noteFooter = new Label { Text = receipt.Note, Font = AppTheme.Font(9.5F), AutoSize = true, MaximumSize = new Size(340, 0), Tag = "muted", Padding = new Padding(0, 4, 0, 4) };
                    addRow(noteFooter);
                }

                var thanksLbl = new Label { Text = "Cảm ơn quý khách & Hẹn gặp lại!", Font = AppTheme.Font(9.5F, FontStyle.Italic), Height = 28, TextAlign = ContentAlignment.MiddleCenter, Tag = "muted" };
                addRow(thanksLbl);

                k80Paper.Controls.Add(paperStack);
                scrollHost.Controls.Add(k80Paper);
                main.Controls.Add(scrollHost, 0, 0);

                var actions = Ui.Table(3, 1);
                var print = Ui.Button("In K80 / PDF"); print.Dock = DockStyle.Fill; print.Click += (s, e) => { try { ReceiptPrinter.Print(dialog, receipt); } catch (Exception ex) { Error(dialog, ex); } };
                var save = Ui.Button("Lưu HTML K80"); save.Dock = DockStyle.Fill; save.Click += (s, e) => { try { ReceiptPrinter.Save(dialog, receipt); } catch (Exception ex) { Error(dialog, ex); } };
                var next = Ui.Button(continueText ?? "Đóng", "primary"); next.Dock = DockStyle.Fill; next.DialogResult = DialogResult.OK;
                actions.Controls.Add(print, 0, 0); actions.Controls.Add(save, 1, 0); actions.Controls.Add(next, 2, 0);
                main.Controls.Add(actions, 0, 1);

                dialog.Controls.Add(main); Ready(dialog);
                if (triggerAutoPrint && UiSettings.AutoPrintReceipt)
                {
                    dialog.Shown += (s, e) =>
                    {
                        try { ReceiptPrinter.Print(dialog, receipt, false); }
                        catch (Exception ex) { Error(dialog, ex); }
                    };
                }
                return dialog.ShowDialog(Window(owner)) == DialogResult.OK;
            }
        }

        private static bool ShowReportDialog(Form owner, WorkflowReceipt receipt, string continueText)
        {
            using (var dialog = Dialog(receipt.Title, new Size(840, 650)))
            {
                var layout = Ui.Table(1, 4); layout.RowStyles.Clear();
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
                var heading = new Label { Text = "CỐI XAY GIÓ · " + receipt.Title + "\nMã: " + receipt.Code + " · " + receipt.Date.ToString("dd/MM/yyyy HH:mm") + "\nNgười lập: " + receipt.Employee, Dock = DockStyle.Fill, Font = AppTheme.Font(12, FontStyle.Bold) };
                layout.Controls.Add(heading, 0, 0);
                var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoGenerateColumns = true };
                grid.DataBindingComplete += (s, e) =>
                {
                    string[] headers = { "Nội dung", "Giá trị" };
                    for (int i = 0; i < grid.Columns.Count && i < headers.Length; i++) grid.Columns[i].HeaderText = headers[i];
                    if (grid.Columns.Count > 0) grid.Columns[0].FillWeight = 190;
                    AppTheme.Apply(grid);
                };
                grid.DataSource = receipt.Lines.Select(line => new { NoiDung = line.Name, GiaTri = line.Note }).ToList();
                layout.Controls.Add(grid, 0, 1);
                var total = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                var totalText = new Label { Name = "receiptTotal", Text = receipt.Note + "\n" + receipt.Payment, AutoSize = true, Font = AppTheme.Font(11, FontStyle.Bold), MaximumSize = new Size(760, 0) };
                total.Controls.Add(totalText); total.Resize += (s, e) => totalText.MaximumSize = new Size(Math.Max(100, total.ClientSize.Width - 22), 0);
                layout.Controls.Add(total, 0, 2);
                var actions = Ui.Table(3, 1);
                var print = Ui.Button("In / Lưu PDF"); print.Dock = DockStyle.Fill; print.Click += (s, e) => { try { ReceiptPrinter.Print(dialog, receipt); } catch (Exception ex) { Error(dialog, ex); } };
                var save = Ui.Button("Lưu bản in HTML"); save.Dock = DockStyle.Fill; save.Click += (s, e) => { try { ReceiptPrinter.Save(dialog, receipt); } catch (Exception ex) { Error(dialog, ex); } };
                var next = Ui.Button(continueText ?? "Đóng", "primary"); next.Dock = DockStyle.Fill; next.DialogResult = DialogResult.OK;
                actions.Controls.Add(print, 0, 0); actions.Controls.Add(save, 1, 0); actions.Controls.Add(next, 2, 0);
                layout.Controls.Add(actions, 0, 3);
                dialog.Controls.Add(layout); Ready(dialog);
                return dialog.ShowDialog(Window(owner)) == DialogResult.OK;
            }
        }

        // Tạo mã QR Demo hiển thị trực quan số tiền thanh toán, không liên quan đến ngân hàng
        private static Bitmap BuildDemoQrBitmap(string payload, int pixelSize = 210)
        {
            const int modules = 25;
            bool[,] matrix = new bool[modules, modules];
            bool[,] reserved = new bool[modules, modules];

            Action<int, int> placeFinder = (rowOffset, colOffset) =>
            {
                for (int r = -1; r <= 7; r++)
                {
                    for (int c = -1; c <= 7; c++)
                    {
                        int rr = rowOffset + r, cc = colOffset + c;
                        if (rr < 0 || rr >= modules || cc < 0 || cc >= modules) continue;
                        reserved[rr, cc] = true;
                        bool inOuter = r >= 0 && r <= 6 && c >= 0 && c <= 6 && (r == 0 || r == 6 || c == 0 || c == 6);
                        bool inInner = r >= 2 && r <= 4 && c >= 2 && c <= 4;
                        matrix[rr, cc] = inOuter || inInner;
                    }
                }
            };
            placeFinder(0, 0);
            placeFinder(0, modules - 7);
            placeFinder(modules - 7, 0);

            for (int i = 8; i < modules - 8; i++)
            {
                reserved[6, i] = reserved[i, 6] = true;
                matrix[6, i] = matrix[i, 6] = (i % 2 == 0);
            }

            for (int r = 16; r <= 20; r++)
            {
                for (int c = 16; c <= 20; c++)
                {
                    reserved[r, c] = true;
                    matrix[r, c] = (r == 16 || r == 20 || c == 16 || c == 20 || (r == 18 && c == 18));
                }
            }

            byte[] bytes = Encoding.UTF8.GetBytes(payload ?? "COIXAYGIO");
            int bitIndex = 0;
            for (int r = 0; r < modules; r++)
            {
                for (int c = 0; c < modules; c++)
                {
                    if (reserved[r, c]) continue;
                    int b = bytes[(bitIndex / 8) % bytes.Length];
                    bool bit = ((b >> (bitIndex % 8)) & 1) == 1;
                    matrix[r, c] = bit ^ ((r * 3 + c * 5 + bitIndex) % 3 == 0);
                    bitIndex++;
                }
            }

            var bmp = new Bitmap(pixelSize, pixelSize);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.None;
                int quiet = 2;
                float cell = (float)pixelSize / (modules + quiet * 2);
                for (int r = 0; r < modules; r++)
                {
                    for (int c = 0; c < modules; c++)
                    {
                        if (!matrix[r, c]) continue;
                        int x = (int)Math.Floor((c + quiet) * cell);
                        int y = (int)Math.Floor((r + quiet) * cell);
                        int w = (int)Math.Ceiling((c + quiet + 1) * cell) - x;
                        int h = (int)Math.Ceiling((r + quiet + 1) * cell) - y;
                        g.FillRectangle(Brushes.Black, x, y, w, h);
                    }
                }
            }
            return bmp;
        }

        public static PaymentConfirmation Payment(Form owner, int total, string tableCode = null)
        {
            using (var dialog = Dialog("Thanh toán hóa đơn", new Size(640, 650)))
            {
                var layout = Ui.Table(1, 5); layout.RowStyles.Clear();
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

                layout.Controls.Add(Ui.Label("Cần thanh toán: " + WorkflowReceipt.Money(total), 20, true), 0, 0);

                var method = new ModernComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                method.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
                method.SelectedIndex = 0;
                var field = Ui.Field(method); field.Dock = DockStyle.Fill; layout.Controls.Add(field, 0, 1);

                var dynamicArea = new Panel { Dock = DockStyle.Fill };

                var cashPanel = Ui.Table(1, 3); cashPanel.RowStyles.Clear();
                cashPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
                cashPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
                cashPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var caption = Ui.Label("Tiền khách đưa (đ)", 12, true); cashPanel.Controls.Add(caption, 0, 0);
                var entry = new TextBox { Dock = DockStyle.Fill, MaxLength = 18 };
                Ui.BindMoneyInput(entry);
                var input = Ui.Field(entry, 56); input.Dock = DockStyle.Fill; cashPanel.Controls.Add(input, 0, 1);
                var status = Ui.Label("Nhập số tiền khách đưa để tính tiền thừa.", 13, true, "muted");
                status.Height = 48; cashPanel.Controls.Add(status, 0, 2);

                var qrPanel = new RoundedPanel { Dock = DockStyle.Fill, Tag = "surface", HighlightBorder = true, Padding = new Padding(16), Visible = false };
                var qrLayout = Ui.Table(1, 3); qrLayout.RowStyles.Clear();
                qrLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                qrLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                qrLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

                var qrBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    Image = BuildDemoQrBitmap("COIXAYGIO|THANHTOAN|" + WorkflowReceipt.Money(total), 196)
                };
                var qrAmountLabel = new Label
                {
                    Text = WorkflowReceipt.Money(total),
                    Dock = DockStyle.Fill,
                    Font = AppTheme.Font(25, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Tag = AppTheme.Accent
                };
                var qrNoteLabel = new Label
                {
                    Text = "Số tiền cần thanh toán sẽ tự động hiển thị trên điện thoại của khách hàng khi quét mã",
                    Dock = DockStyle.Fill,
                    Font = AppTheme.Font(10.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Tag = "muted"
                };
                qrLayout.Controls.Add(qrBox, 0, 0);
                qrLayout.Controls.Add(qrAmountLabel, 0, 1);
                qrLayout.Controls.Add(qrNoteLabel, 0, 2);
                qrPanel.Controls.Add(qrLayout);

                dynamicArea.Controls.Add(cashPanel);
                dynamicArea.Controls.Add(qrPanel);
                layout.Controls.Add(dynamicArea, 0, 2);

                var checkFrame = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 6, 8, 6), Tag = "hero", HighlightBorder = true, Radius = 18, Margin = new Padding(0, 6, 0, 8) };
                var checkedPayment = new ModernCheckBox
                {
                    Text = "Đã nhận tiền và kiểm tra số tiền",
                    Dock = DockStyle.Fill,
                    AutoSize = false,
                    Framed = true,
                    SwitchScale = 1.25F,
                    Font = AppTheme.Font(13F, FontStyle.Bold)
                };
                checkFrame.Controls.Add(checkedPayment);
                layout.Controls.Add(checkFrame, 0, 3);

                var actions = Ui.Table(2, 1);
                var cancel = Ui.Button("Quay lại hóa đơn"); cancel.Dock = DockStyle.Fill; cancel.DialogResult = DialogResult.Cancel;
                var ok = Ui.Button("Hoàn tất thanh toán", "primary"); ok.Dock = DockStyle.Fill; ok.Enabled = false; ok.Font = AppTheme.Font(12F, FontStyle.Bold);

                Action refresh = () =>
                {
                    bool transfer = method.SelectedIndex == 1;
                    cashPanel.Visible = !transfer;
                    qrPanel.Visible = transfer;
                    int received;
                    bool validCash = Ui.ParseMoney(entry.Text, out received) && received >= total;
                    bool valid = transfer || validCash;
                    if (!transfer)
                    {
                        status.Text = validCash
                            ? "Tiền thừa trả khách: " + WorkflowReceipt.Money(received - total)
                            : "Số tiền khách đưa chưa đủ hoặc chưa nhập.";
                    }
                    ok.Enabled = valid && checkedPayment.Checked;
                };

                method.SelectedIndexChanged += (s, e) =>
                {
                    entry.Clear();
                    checkedPayment.Checked = false;
                    checkedPayment.Text = method.SelectedIndex == 0
                        ? "Đã nhận tiền và kiểm tra số tiền"
                        : "Đã kiểm tra thông tin thanh toán chuyển khoản";
                    refresh();
                };
                entry.TextChanged += (s, e) => refresh();
                checkedPayment.CheckedChanged += (s, e) => refresh();
                ok.Click += (s, e) => dialog.DialogResult = DialogResult.OK;

                actions.Controls.Add(cancel, 0, 0);
                actions.Controls.Add(ok, 1, 0);
                layout.Controls.Add(actions, 0, 4);
                dialog.Controls.Add(layout); dialog.CancelButton = cancel; Ready(dialog);
                if (dialog.ShowDialog(Window(owner)) != DialogResult.OK) return null;
                int amount; Ui.ParseMoney(entry.Text, out amount);
                return new PaymentConfirmation
                {
                    Transfer = method.SelectedIndex == 1,
                    Received = method.SelectedIndex == 1 ? total : amount,
                    Confirmed = checkedPayment.Checked,
                    BankDetails = method.SelectedIndex == 1 ? "QR-DEMO" : null,
                    TableCode = tableCode
                };
            }
        }

        public static void AddPrintButton(Form form, Func<WorkflowReceipt> load)
        {
            var row = form.Controls.Find("invoiceActions", true).FirstOrDefault();
            if (row == null) return;
            var button = Ui.Button("Xem / In K80"); button.Name = "printReceipt"; button.Size = new Size(156, 42);
            button.Click += (s, e) => { try { Receipt(form, load()); } catch (Exception ex) { Error(form, ex); } };
            row.Controls.Add(button);
        }
    }
}
