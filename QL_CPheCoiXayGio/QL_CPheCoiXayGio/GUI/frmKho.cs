using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace QL_CaPhe.GUI
{
    public partial class frmKho : Form
    {
        public Panel pn_Kho;
        public frmKho()
        {
            InitializeComponent();
            pn_Kho.Controls.Clear(); pn_Kho.Padding = new Padding(6);
            pnKho.Parent = pn_Kho; pnKho.Dock = DockStyle.Fill;
            var tabs = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, WrapContents = false };
            foreach (Button button in new[] { btnUpdateNL, btnNhapHang }) { button.Size = new Size(212, 48); button.Margin = new Padding(4, 0, 12, 12); tabs.Controls.Add(button); }
            btnUpdateNL.Text = "▦   Tồn kho nguyên liệu"; btnNhapHang.Text = "+   Nhập hàng";
            pn_Kho.Controls.Add(tabs); Ui.Frame(this, pn_Kho, "Quản lý kho", "Theo dõi tồn kho và lập phiếu nhập hàng", scroll: false);
            Load += (s, e) => btnUpdateNL_Click(btnUpdateNL, e);
        }
        private void SelectTab(Button button)
        { ((RoundedButton)btnNhapHang).Selected = button == btnNhapHang; ((RoundedButton)btnUpdateNL).Selected = button == btnUpdateNL; }
        private void btnNhapHang_Click(object sender, EventArgs e) { SelectTab(btnNhapHang); Ui.ShowPage(pnKho, new frmNhapHang()); }
        private void btnUpdateNL_Click(object sender, EventArgs e) { SelectTab(btnUpdateNL); Ui.ShowPage(pnKho, new frmNguyenLieu()); }
    }
}
