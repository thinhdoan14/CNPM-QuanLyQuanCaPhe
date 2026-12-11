using QL_CaPhe.GUI;
using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace QL_CaPhe
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            var vi = (CultureInfo)CultureInfo.GetCultureInfo("vi-VN").Clone();
            vi.NumberFormat.NumberGroupSeparator = ".";
            vi.NumberFormat.NumberDecimalSeparator = ",";
            vi.NumberFormat.CurrencyGroupSeparator = ".";
            vi.NumberFormat.CurrencyDecimalSeparator = ",";
            vi.NumberFormat.CurrencySymbol = "đ";
            vi.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            vi.DateTimeFormat.ShortTimePattern = "HH:mm";
            vi.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            CultureInfo.DefaultThreadCurrentCulture = vi;
            CultureInfo.DefaultThreadCurrentUICulture = vi;
            Thread.CurrentThread.CurrentCulture = vi;
            Thread.CurrentThread.CurrentUICulture = vi;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { DAO.DatabaseBootstrap.Initialize(); DAO.DanhMucDAO.EnsureSchema(); }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở cơ sở dữ liệu. Kiểm tra SQL Server và kết nối trong file .exe.config.\n" + ex.Message,
                    "Cối Xay Gió", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new frmDN_DK());
        }
    }
}
