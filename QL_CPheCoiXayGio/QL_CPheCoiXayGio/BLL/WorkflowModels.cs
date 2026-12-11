using QL_CaPhe.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace QL_CaPhe
{
    public sealed class WorkflowLine
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public string Note { get; set; }
        public int? StoredAmount { get; set; }
        public int Amount { get { return StoredAmount ?? checked(Quantity * UnitPrice); } }
    }

    public sealed class PaymentConfirmation
    {
        public bool Transfer { get; set; }
        public bool Confirmed { get; set; }
        public int Received { get; set; }
        public string BankDetails { get; set; }
        public string TableCode { get; set; }

        public string Validate(int total)
        {
            if (!Confirmed) throw new InvalidOperationException("Chưa xác nhận thanh toán.");
            if (!Transfer && Received < total) throw new InvalidOperationException("Tiền khách đưa chưa đủ để thanh toán.");
            string ban = string.IsNullOrWhiteSpace(TableCode) ? "" : ";Ban=" + TableCode.Trim();
            return Transfer
                ? "Paid;QR;Amt=" + total + ban
                : "Paid;Cash;Recv=" + Received + ";Chg=" + (Received - total) + ban;
        }

        public string Describe(int total)
        {
            string ban = FormatTable(TableCode);
            string prefix = string.IsNullOrEmpty(ban) ? "" : ban + " · ";
            return prefix + (Transfer
                ? "Chuyển khoản QR: " + WorkflowReceipt.Money(total) + " (Đã kiểm tra)"
                : "Tiền mặt: nhận " + WorkflowReceipt.Money(Received) + "; tiền thừa " + WorkflowReceipt.Money(Received - total));
        }

        public static string FormatTable(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code == "MangDi") return "Mang đi";
            if (code.StartsWith("B") && code.Length <= 4) return "Bàn " + code.Substring(1);
            return code;
        }

        public static string InvoiceStatus(string note)
        {
            if (string.IsNullOrWhiteSpace(note)) return "Đã thanh toán";
            if (note.StartsWith("Pending", StringComparison.OrdinalIgnoreCase)) return "Chưa thanh toán";
            if (note.StartsWith("Cancelled", StringComparison.OrdinalIgnoreCase)) return "Đã hủy";
            return "Đã thanh toán";
        }

        public static string ParseStatus(string note)
        {
            return InvoiceStatus(note);
        }

        public static string ExtractTable(string note)
        {
            if (string.IsNullOrWhiteSpace(note)) return "Mang đi";
            foreach (string part in note.Split(';'))
                if (part.StartsWith("Ban=", StringComparison.OrdinalIgnoreCase))
                    return FormatTable(part.Substring(4));
            return "Mang đi";
        }

        public static string StoredDescription(string note)
        {
            if (string.IsNullOrWhiteSpace(note)) return "Đã thanh toán";
            string table = ExtractTable(note);
            string prefix = string.IsNullOrEmpty(table) ? "" : table + " · ";
            if (note.StartsWith("Pending", StringComparison.OrdinalIgnoreCase))
                return prefix + "Hóa đơn lưu tạm (Chưa thanh toán)";
            if (note.StartsWith("Cancelled", StringComparison.OrdinalIgnoreCase))
                return prefix + "Hóa đơn đã hủy";
            if (note == "Transfer;Verified" || note.StartsWith("Paid;QR", StringComparison.OrdinalIgnoreCase))
            {
                int amt = 0;
                foreach (string p in note.Split(';'))
                    if (p.StartsWith("Amt=")) int.TryParse(p.Substring(4), out amt);
                return prefix + "Chuyển khoản QR" + (amt > 0 ? ": " + WorkflowReceipt.Money(amt) : "") + " (Đã kiểm tra)";
            }
            if (note.StartsWith("Cash;Received=") || note.StartsWith("Paid;Cash;", StringComparison.OrdinalIgnoreCase))
            {
                int received = 0, change = 0;
                foreach (string p in note.Split(';'))
                {
                    if (p.StartsWith("Received=")) int.TryParse(p.Substring(9), out received);
                    else if (p.StartsWith("Recv=")) int.TryParse(p.Substring(5), out received);
                    else if (p.StartsWith("Change=")) int.TryParse(p.Substring(7), out change);
                    else if (p.StartsWith("Chg=")) int.TryParse(p.Substring(4), out change);
                }
                return prefix + "Tiền mặt: nhận " + WorkflowReceipt.Money(received) + "; tiền thừa " + WorkflowReceipt.Money(change);
            }
            return note;
        }
    }

    public sealed class WorkflowReceipt
    {
        public WorkflowReceipt() { ShowPrices = true; }
        public bool ShowPrices { get; set; }
        public bool IsReport { get; set; }
        public string Title { get; set; }
        public string Code { get; set; }
        public DateTime Date { get; set; }
        public string Employee { get; set; }
        public string Party { get; set; }
        public string Note { get; set; }
        public string Payment { get; set; }
        public List<WorkflowLine> Lines { get; set; }
        public int Total { get { return Lines == null ? 0 : checked(Lines.Sum(line => line.Amount)); } }
        public static string FormatNumber(decimal value) { return value.ToString("#,##0", AppTheme.ViCulture); }
        public static string FormatNumber(int value) { return value.ToString("#,##0", AppTheme.ViCulture); }
        public static string Money(int value) { return value.ToString("#,##0", AppTheme.ViCulture) + " đ"; }
        public static string Money(decimal value) { return value.ToString("#,##0", AppTheme.ViCulture) + " đ"; }
    }

    public sealed class PayrollQuote
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Role { get; set; }
        public int HourlyRate { get; set; }
        public int Hours { get; set; }
        public int Allowance { get; set; }
        public int Bonus { get; set; }
        public int Total { get; set; }
        public DateTime From { get; set; }
        public DateTime Through { get; set; }
        public bool Approved { get; set; }
    }

    // Lưu trữ mở rộng cho lịch phân ca, giờ công thực tế và duyệt lương (giữ nguyên 14 bảng SQL)
    public static class WorkflowMeta
    {
        private static readonly object sync = new object();
        private static string FilePath
        {
            get
            {
                try
                {
                    string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CoiXayGio_Meta.xml");
                    return local;
                }
                catch { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CoiXayGio_Meta.xml"); }
            }
        }

        private static XDocument LoadDoc()
        {
            string path = FilePath;
            if (!File.Exists(path)) return new XDocument(new XElement("Meta", new XElement("Schedules"), new XElement("Attendance"), new XElement("ApprovedPayrolls")));
            try { return XDocument.Load(path); }
            catch { return new XDocument(new XElement("Meta", new XElement("Schedules"), new XElement("Attendance"), new XElement("ApprovedPayrolls"))); }
        }

        private static void SaveDoc(XDocument doc)
        {
            try { doc.Save(FilePath); } catch { }
        }

        public static void SaveSchedule(string maNV, string maCa, DateTime ngayLam, string ghiChu)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("Schedules");
                if (root == null) { root = new XElement("Schedules"); doc.Root.Add(root); }
                string dateStr = ngayLam.Date.ToString("yyyy-MM-dd");
                var existing = root.Elements("Item").FirstOrDefault(x => (string)x.Attribute("MaNV") == maNV && (string)x.Attribute("MaCa") == maCa && (string)x.Attribute("Ngay") == dateStr);
                if (existing != null) existing.Remove();
                root.Add(new XElement("Item", new XAttribute("MaNV", maNV), new XAttribute("MaCa", maCa), new XAttribute("Ngay", dateStr), new XAttribute("GhiChu", ghiChu ?? "")));
                SaveDoc(doc);
            }
        }

        public static void RemoveSchedule(string maNV, string maCa, DateTime ngayLam)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("Schedules");
                if (root == null) return;
                string dateStr = ngayLam.Date.ToString("yyyy-MM-dd");
                foreach (var el in root.Elements("Item").Where(x => (string)x.Attribute("MaNV") == maNV && (string)x.Attribute("MaCa") == maCa && (string)x.Attribute("Ngay") == dateStr).ToList())
                    el.Remove();
                SaveDoc(doc);
            }
        }

        public static List<XElement> GetSchedules(string maNV = null)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("Schedules");
                if (root == null) return new List<XElement>();
                return root.Elements("Item").Where(x => string.IsNullOrEmpty(maNV) || (string)x.Attribute("MaNV") == maNV).ToList();
            }
        }

        public static void SaveAttendanceMeta(string maCa, string maNV, DateTime ngayLam, string gioVao, string gioRa, string trangThai, string ghiChu)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("Attendance");
                if (root == null) { root = new XElement("Attendance"); doc.Root.Add(root); }
                string dateStr = ngayLam.Date.ToString("yyyy-MM-dd");
                var existing = root.Elements("Item").FirstOrDefault(x => (string)x.Attribute("MaCa") == maCa && (string)x.Attribute("MaNV") == maNV && (string)x.Attribute("Ngay") == dateStr);
                if (existing != null) existing.Remove();
                root.Add(new XElement("Item",
                    new XAttribute("MaCa", maCa),
                    new XAttribute("MaNV", maNV),
                    new XAttribute("Ngay", dateStr),
                    new XAttribute("GioVao", gioVao ?? ""),
                    new XAttribute("GioRa", gioRa ?? ""),
                    new XAttribute("TrangThai", trangThai ?? "Đã xác nhận"),
                    new XAttribute("GhiChu", ghiChu ?? "")));
                SaveDoc(doc);
            }
        }

        public static XElement GetAttendanceMeta(string maCa, string maNV, DateTime ngayLam)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("Attendance");
                if (root == null) return null;
                string dateStr = ngayLam.Date.ToString("yyyy-MM-dd");
                return root.Elements("Item").FirstOrDefault(x => (string)x.Attribute("MaCa") == maCa && (string)x.Attribute("MaNV") == maNV && (string)x.Attribute("Ngay") == dateStr);
            }
        }

        public static void SaveApprovedPayroll(string maNV, DateTime from, DateTime to, int bonus, bool approved)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("ApprovedPayrolls");
                if (root == null) { root = new XElement("ApprovedPayrolls"); doc.Root.Add(root); }
                foreach (var el in root.Elements("Item").Where(x => (string)x.Attribute("MaNV") == maNV).ToList()) el.Remove();
                if (approved || bonus > 0)
                {
                    root.Add(new XElement("Item",
                        new XAttribute("MaNV", maNV),
                        new XAttribute("From", from.Date.ToString("yyyy-MM-dd")),
                        new XAttribute("To", to.Date.ToString("yyyy-MM-dd")),
                        new XAttribute("Bonus", bonus),
                        new XAttribute("Approved", approved)));
                }
                SaveDoc(doc);
            }
        }

        public static XElement GetApprovedPayroll(string maNV)
        {
            lock (sync)
            {
                var doc = LoadDoc();
                var root = doc.Root.Element("ApprovedPayrolls");
                if (root == null) return null;
                return root.Elements("Item").FirstOrDefault(x => (string)x.Attribute("MaNV") == maNV);
            }
        }
    }
}
