namespace QL_CaPhe
{
    partial class frmTrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pn_TrangChu = new System.Windows.Forms.Panel();
            this.btnThongKe = new QL_CaPhe.UI.RoundedButton();
            this.btnDangXuat = new QL_CaPhe.UI.RoundedButton();
            this.btnTinhLuong = new QL_CaPhe.UI.RoundedButton();
            this.btnKho = new QL_CaPhe.UI.RoundedButton();
            this.btnBanHang = new QL_CaPhe.UI.RoundedButton();
            this.btnChamCong = new QL_CaPhe.UI.RoundedButton();
            this.btnQuanLi = new QL_CaPhe.UI.RoundedButton();
            this.pictureBox1 = new QL_CaPhe.UI.LogoPictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pn_TrangChu
            // 
            this.pn_TrangChu.Location = new System.Drawing.Point(228, 3);
            this.pn_TrangChu.Name = "pn_TrangChu";
            this.pn_TrangChu.Size = new System.Drawing.Size(1025, 590);
            this.pn_TrangChu.TabIndex = 0;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(28, 330);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(169, 58);
            this.btnThongKe.TabIndex = 1;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(28, 543);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(169, 58);
            this.btnDangXuat.TabIndex = 1;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnTinhLuong
            // 
            this.btnTinhLuong.Location = new System.Drawing.Point(28, 401);
            this.btnTinhLuong.Name = "btnTinhLuong";
            this.btnTinhLuong.Size = new System.Drawing.Size(169, 58);
            this.btnTinhLuong.TabIndex = 3;
            this.btnTinhLuong.Text = "Tính lương";
            this.btnTinhLuong.UseVisualStyleBackColor = true;
            this.btnTinhLuong.Click += new System.EventHandler(this.btnTinhLuong_Click);
            // 
            // btnKho
            // 
            this.btnKho.Location = new System.Drawing.Point(28, 259);
            this.btnKho.Name = "btnKho";
            this.btnKho.Size = new System.Drawing.Size(169, 58);
            this.btnKho.TabIndex = 1;
            this.btnKho.Text = "Kho";
            this.btnKho.UseVisualStyleBackColor = true;
            this.btnKho.Click += new System.EventHandler(this.btnKho_Click);
            // 
            // btnBanHang
            // 
            this.btnBanHang.Location = new System.Drawing.Point(28, 188);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Size = new System.Drawing.Size(169, 58);
            this.btnBanHang.TabIndex = 1;
            this.btnBanHang.Text = "Bán hàng";
            this.btnBanHang.UseVisualStyleBackColor = true;
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
            // 
            // btnChamCong
            // 
            this.btnChamCong.Location = new System.Drawing.Point(28, 115);
            this.btnChamCong.Name = "btnChamCong";
            this.btnChamCong.Size = new System.Drawing.Size(169, 58);
            this.btnChamCong.TabIndex = 4;
            this.btnChamCong.Text = "Chấm công";
            this.btnChamCong.UseVisualStyleBackColor = true;
            this.btnChamCong.Click += new System.EventHandler(this.btnChamCong_Click);
            // 
            // btnQuanLi
            // 
            this.btnQuanLi.Enabled = false;
            this.btnQuanLi.Location = new System.Drawing.Point(29, 471);
            this.btnQuanLi.Name = "btnQuanLi";
            this.btnQuanLi.Size = new System.Drawing.Size(169, 58);
            this.btnQuanLi.TabIndex = 1;
            this.btnQuanLi.Text = "Quản lí";
            this.btnQuanLi.UseVisualStyleBackColor = true;
            this.btnQuanLi.Click += new System.EventHandler(this.btnQuanLi_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QL_CaPhe.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(210, 106);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // frmTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1265, 613);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnChamCong);
            this.Controls.Add(this.btnTinhLuong);
            this.Controls.Add(this.btnQuanLi);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.btnKho);
            this.Controls.Add(this.btnBanHang);
            this.Controls.Add(this.pn_TrangChu);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmTrangChu";
            this.Text = "Trang chủ";
            this.Load += new System.EventHandler(this.frmTrangChu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pn_TrangChu;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnTinhLuong;
        private System.Windows.Forms.Button btnKho;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.Button btnChamCong;
        private System.Windows.Forms.Button btnQuanLi;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

