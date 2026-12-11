using QL_CaPhe.GUI;
using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace QL_CaPhe
{
    public partial class frmTrangChu : Form
    {
        private Label pageTitle;
        private readonly string role;
        public frmTrangChu() { InitializeComponent(); role = Properties.Settings.Default.LoaiTK; BuildWorkspace(); }
        private string RoleName() { return role == "QL" ? "Quản lý cửa hàng" : role == "BH" ? "Nhân viên bán hàng" : role == "K" ? "Quản lý kho hàng" : "Nhân viên"; }
        private void BuildWorkspace()
        {
            SuspendLayout(); Controls.Clear();
            Text = "Cối Xay Gió • Quản lý cửa hàng"; MinimumSize = new Size(900, 600); WindowState = FormWindowState.Maximized;
            var shell = Ui.Table(2, 1);
            shell.ColumnStyles.Clear(); shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 232)); shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var sidebar = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 20, 16, 18), Tag = "surface" };
            var brand = new Panel { Dock = DockStyle.Top, Height = 222, Tag = "surface" };
            pictureBox1.Parent = brand; pictureBox1.Image = Properties.Resources.logo; pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; pictureBox1.SetBounds(46, 0, 108, 108);
            pictureBox1.Region = null;
            var name = Ui.Label("CỐI XAY GIÓ", 13, true); name.Dock = DockStyle.None; name.TextAlign = ContentAlignment.MiddleCenter; name.SetBounds(0, 116, 200, 30); brand.Controls.Add(name);
            var roleLabel = Ui.Label(RoleName(), 9.5F, false, "muted"); roleLabel.Dock = DockStyle.None; roleLabel.TextAlign = ContentAlignment.MiddleCenter; roleLabel.SetBounds(0, 151, 200, 32); brand.Controls.Add(roleLabel);
            var caption = Ui.Label("KHÔNG GIAN LÀM VIỆC", 8.5F, true, "muted"); caption.Dock = DockStyle.None; caption.SetBounds(8, 192, 188, 24); brand.Controls.Add(caption);
            brand.Layout += (s, e) =>
            {
                pictureBox1.Left = (brand.ClientSize.Width - pictureBox1.Width) / 2;
                name.Width = roleLabel.Width = brand.ClientSize.Width;
            };
            var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Tag = "surface" };
            ConfigureMenu(btnChamCong, "◷   Chấm công", true, menu);
            ConfigureMenu(btnBanHang, "▤   Bán hàng", role == "BH", menu);
            ConfigureMenu(btnKho, "▦   Quản lý kho", role == "K", menu);
            ConfigureMenu(btnThongKe, "▥   Thống kê", role == "QL", menu);
            ConfigureMenu(btnTinhLuong, "₫   Tính lương", role == "QL", menu);
            ConfigureMenu(btnQuanLi, "☷   Quản lý danh mục", role == "QL" || role == "K", menu);
            menu.Layout += (s, e) =>
            {
                foreach (Control item in menu.Controls) item.Width = Math.Max(1, menu.ClientSize.Width - item.Margin.Horizontal);
            };
            btnDangXuat.Parent = sidebar; btnDangXuat.Dock = DockStyle.Bottom; btnDangXuat.Height = 48; btnDangXuat.Text = "Đăng xuất"; btnDangXuat.Tag = "danger";
            var settingsRow = new Panel { Dock = DockStyle.Bottom, Height = 58, Name = "sidebarSettings", Tag = "surface" };
            var gear = UiSettings.Gear(); settingsRow.Controls.Add(gear);
            settingsRow.Layout += (s, e) => gear.Location = new Point((settingsRow.ClientSize.Width - gear.Width) / 2, (settingsRow.ClientSize.Height - gear.Height) / 2);
            sidebar.Controls.Add(settingsRow);
            sidebar.Controls.Add(menu); sidebar.Controls.Add(brand); sidebar.Controls.SetChildIndex(menu, 0);
            var workspace = new Panel { Dock = DockStyle.Fill };
            pn_TrangChu.Parent = workspace; pn_TrangChu.Dock = DockStyle.Fill; pn_TrangChu.Padding = new Padding(18);
            var header = new Panel { Dock = DockStyle.Top, Height = 96, Padding = new Padding(26, 12, 24, 12), Tag = "surface" };
            var titles = new Panel { Dock = DockStyle.Fill, Tag = "surface" };
            var subTitle = Ui.Label("Cối Xay Gió  /  " + RoleName(), 9.5F, false, "muted"); subTitle.Height = 26;
            titles.Controls.Add(subTitle);
            pageTitle = Ui.Label("Không gian làm việc", 20, true); pageTitle.Height = 46; titles.Controls.Add(pageTitle); header.Controls.Add(titles); header.Controls.SetChildIndex(titles, 0);
            workspace.Controls.Add(header); shell.Controls.Add(sidebar, 0, 0); shell.Controls.Add(workspace, 1, 0); Controls.Add(shell);
            AppTheme.Register(this); ResumeLayout(true);
        }
        private void ConfigureMenu(Button button, string text, bool allowed, Control menu)
        {
            button.Visible = allowed; button.Enabled = allowed; button.Text = text; button.Tag = "nav";
            button.Font = AppTheme.Font(10.5F, FontStyle.Bold); button.TextAlign = ContentAlignment.MiddleLeft;
            button.Size = new Size(194, 52); button.Margin = new Padding(0, 0, 0, 10);
            if (allowed) menu.Controls.Add(button);
        }
        private void OpenPage(Form page, Button active, string title)
        {
            foreach (Button button in new[] { btnBanHang, btnKho, btnThongKe, btnTinhLuong, btnQuanLi, btnChamCong })
                if (button is RoundedButton) ((RoundedButton)button).Selected = button == active;
            pageTitle.Text = title; Ui.ShowPage(pn_TrangChu, page);
        }
        private void btnBanHang_Click(object sender, EventArgs e) { if (role == "BH") OpenPage(new frmBanHang(), btnBanHang, "Bán hàng"); }
        private void btnThongKe_Click(object sender, EventArgs e) { if (role == "QL") OpenPage(new frmDashboard(), btnThongKe, "Tổng quan cửa hàng"); }
        public void frmTrangChu_Load(object sender, EventArgs e)
        {
            btnChamCong_Click(btnChamCong, e);
        }
        private void btnDangXuat_Click(object sender, EventArgs e) { Close(); }
        private void btnKho_Click(object sender, EventArgs e) { if (role == "K") OpenPage(new frmKho(), btnKho, "Quản lý kho hàng"); }
        private void btnTinhLuong_Click(object sender, EventArgs e) { if (role == "QL") OpenPage(new frmTinhLuong(), btnTinhLuong, "Lương & ca làm"); }
        private void btnQuanLi_Click(object sender, EventArgs e) { if (role == "QL" || role == "K") OpenPage(new frmDanhMuc(), btnQuanLi, "Quản lý danh mục"); }
        private void btnChamCong_Click(object sender, EventArgs e) { OpenPage(new frmChamCong(), btnChamCong, "Chấm công"); }
    }
}
