using QL_CaPhe.UI;
using Ui = QL_CaPhe.UI.UI;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace QL_CaPhe.GUI
{
    public partial class frmDN_DK : Form
    {
        private readonly TaiKhoan tk = new TaiKhoan();
        private bool loading;
        public frmDN_DK() { InitializeComponent(); BuildLogin(); }
        private void BuildLogin()
        {
            Controls.Clear(); Text = "Đăng nhập • Cối Xay Gió";
            ClientSize = new Size(960, 650); MinimumSize = new Size(900, 650);
            var header = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(24, 12, 24, 12) };
            var gear = UiSettings.Gear(); gear.Dock = DockStyle.Right; header.Controls.Add(gear);
            var smallBrand = Ui.Label("CỐI XAY GIÓ  /  QUẢN LÝ CỬA HÀNG", 10, true, "muted"); smallBrand.Dock = DockStyle.Fill; header.Controls.Add(smallBrand); header.Controls.SetChildIndex(smallBrand, 0);
            var layout = Ui.Table(2, 1); layout.Padding = new Padding(24, 4, 24, 24); layout.ColumnStyles[0].Width = 43; layout.ColumnStyles[1].Width = 57;
            var hero = new RoundedPanel { Dock = DockStyle.Fill, Tag = "hero", Margin = new Padding(0, 0, 20, 0), Padding = new Padding(28) };
            pictureBox2.Parent = hero; pictureBox2.Image = Properties.Resources.logo; pictureBox2.SizeMode = PictureBoxSizeMode.Zoom; pictureBox2.Size = new Size(250, 250);
            pictureBox2.Region = null;
            var slogan = Ui.Label("Một ngày mới,\nmột ly cà phê ngon.", 23, true); slogan.Dock = DockStyle.None; hero.Controls.Add(slogan);
            var detail = Ui.Label("Quản lý gọn gàng.\nBán hàng thật dễ dàng.", 11, false, "muted"); detail.Dock = DockStyle.None; hero.Controls.Add(detail);
            hero.Layout += (s, e) =>
            {
                float zoom = UiSettings.AppliedFactor(hero);
                pictureBox2.Size = new Size((int)(250 * zoom), (int)(250 * zoom));
                pictureBox2.Location = new Point((hero.Width - pictureBox2.Width) / 2, (int)(30 * zoom));
                slogan.SetBounds((int)(28 * zoom), (int)(300 * zoom), hero.Width - (int)(56 * zoom), (int)(94 * zoom));
                detail.SetBounds((int)(28 * zoom), (int)(416 * zoom), hero.Width - (int)(56 * zoom), (int)(64 * zoom));
            };
            var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(34, 24, 34, 24), Tag = "surface", Margin = Padding.Empty };
            var fields = Ui.Table(1, 9); fields.RowStyles.Clear();
            foreach (int h in new[] { 54, 48, 32, 58, 32, 58, 54, 66, 38 }) fields.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            fields.Controls.Add(Ui.Label("Chào mừng trở lại", 23, true), 0, 0);
            fields.Controls.Add(Ui.Label("Đăng nhập để bắt đầu ca làm việc của bạn.", 10.5F, false, "muted"), 0, 1);
            label1.Text = "Tên tài khoản"; label1.AutoSize = false; label1.Font = AppTheme.Font(10, FontStyle.Bold); label1.Dock = DockStyle.Fill; fields.Controls.Add(label1, 0, 2);
            var userField = Ui.Field(txt_TenTK); userField.Dock = DockStyle.Fill; fields.Controls.Add(userField, 0, 3);
            label2.Text = "Mật khẩu"; label2.AutoSize = false; label2.Font = AppTheme.Font(10, FontStyle.Bold); label2.Dock = DockStyle.Fill; fields.Controls.Add(label2, 0, 4);
            var passField = Ui.Field(txt_Password); passField.Dock = DockStyle.Fill; fields.Controls.Add(passField, 0, 5);
            pictureBox1.Visible = false;
            var showPassword = Ui.Button("Hiện", "field"); showPassword.Width = 64; showPassword.Dock = DockStyle.Right; showPassword.Font = AppTheme.Font(9);
            showPassword.Click += (s, e) => { pictureBox1_Click(s, e); showPassword.Text = txt_Password.UseSystemPasswordChar ? "Hiện" : "Ẩn"; };
            passField.Controls.Add(showPassword); passField.Resize += (s, e) => txt_Password.Width = Math.Max(40, passField.Width - 106);
            ck_RememberMe.AutoSize = false; ck_RememberMe.Text = "Ghi nhớ đăng nhập"; ck_RememberMe.Font = AppTheme.Font(); ck_RememberMe.Dock = DockStyle.Fill; fields.Controls.Add(ck_RememberMe, 0, 6);
            btn_Submit.Text = "Đăng nhập   →"; btn_Submit.Tag = "primary"; btn_Submit.Font = AppTheme.Font(13, FontStyle.Bold); btn_Submit.Dock = DockStyle.Fill; btn_Submit.Margin = new Padding(0, 4, 0, 6); fields.Controls.Add(btn_Submit, 0, 7);
            fields.Controls.Add(Ui.Label("Tài khoản được cấp bởi quản lý cửa hàng.", 9, false, "muted"), 0, 8);
            txt_TenTK.TabIndex = 0; txt_Password.TabIndex = 1; ck_RememberMe.TabIndex = 2; btn_Submit.TabIndex = 3;
            card.Controls.Add(fields); layout.Controls.Add(hero, 0, 0); layout.Controls.Add(card, 1, 0);
            Controls.Add(new PageViewport(layout, new Size(720, 560))); Controls.Add(header); AcceptButton = btn_Submit; AppTheme.Register(this);
        }
        private void From_DN_DK_Load(object sender, EventArgs e)
        {
            loading = true; txt_TenTK.Text = Properties.Settings.Default.Username; txt_Password.Text = Properties.Settings.Default.Password;
            ck_RememberMe.Checked = !string.IsNullOrEmpty(txt_TenTK.Text); loading = false; panel2.Visible = false;
        }
        private bool kiemTraThongTinDayDu() { return !string.IsNullOrWhiteSpace(txt_TenTK.Text) && !string.IsNullOrEmpty(txt_Password.Text); }
        private void btn_Submit_Click(object sender, EventArgs e)
        {
            if (!kiemTraThongTinDayDu()) { MessageBox.Show("Vui lòng nhập tên tài khoản và mật khẩu.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                if (!tk.KiemTraDangNhap(txt_TenTK.Text.Trim(), txt_Password.Text)) { MessageBox.Show("Tên tài khoản hoặc mật khẩu chưa đúng.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                SaveRememberedLogin();
                var home = new frmTrangChu();
                home.FormClosed += (s, args) => { Properties.Settings.Default.LoaiTK = ""; Properties.Settings.Default.MaNV = ""; Show(); txt_Password.UseSystemPasswordChar = true; };
                Hide(); home.Show();
            }
            catch (SqlException) { MessageBox.Show("Chưa kết nối được cơ sở dữ liệu. Vui lòng kiểm tra SQL Server rồi thử lại.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void SaveRememberedLogin()
        {
            Properties.Settings.Default.Username = ck_RememberMe.Checked ? txt_TenTK.Text.Trim() : "";
            Properties.Settings.Default.Password = ck_RememberMe.Checked ? txt_Password.Text : ""; Properties.Settings.Default.Save();
        }
        private void ck_RememberMe_CheckedChanged(object sender, EventArgs e)
        {
            if (!loading && !ck_RememberMe.Checked) { Properties.Settings.Default.Username = ""; Properties.Settings.Default.Password = ""; Properties.Settings.Default.Save(); }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        { txt_Password.UseSystemPasswordChar = !txt_Password.UseSystemPasswordChar; pictureBox1.Image = txt_Password.UseSystemPasswordChar ? Properties.Resources.view : Properties.Resources.hide; }
    }
}
