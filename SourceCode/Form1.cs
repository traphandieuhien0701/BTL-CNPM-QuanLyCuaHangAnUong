using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BTL_CNPM_TinhLuongNhanVien
{
    public partial class Form1 : Form
    {
        private Panel khungNoiDung;

        private Label lblTitle;

        private PictureBox picStore;

        private Button btnThemnv;
        private Button btnTraCuuNhanVien;
        private Button btnTinhLuong;
        private Button btnThongKeLuong;
        private Button btnThoat;
        
        public Form1()
        {
            InitializeComponent();
            Giaodienmanhinhchinh();
            
        }

        private void Giaodienmanhinhchinh()
        {
            // =========================================
            // FORM
            // =========================================

            this.Text = "Hệ thống quản lý cửa hàng ăn uống";
            this.Size = new Size(1000, 750);
            this.MinimumSize = new Size(1000, 750);

            this.StartPosition = FormStartPosition.CenterScreen;

            this.BackColor = Color.White;

            this.FormBorderStyle = FormBorderStyle.Sizable;

            this.MaximizeBox = true;

            // =========================================
            // PANEL CHỨA NỘI DUNG
            // =========================================

            khungNoiDung = new Panel();

            khungNoiDung.Size = new Size(950, 650);

            khungNoiDung.Location = new Point(
                (ClientSize.Width - khungNoiDung.Width) / 2,
                20
            );

            khungNoiDung.BackColor = Color.White;

            this.Controls.Add(khungNoiDung);

            // =========================================
            // TIÊU ĐỀ
            // =========================================

            lblTitle = new Label();

            lblTitle.Text = "HỆ THỐNG QUẢN LÝ CỬA HÀNG ĂN UỐNG";

            lblTitle.Font = new Font("Arial", 24, FontStyle.Bold);

            lblTitle.ForeColor = Color.FromArgb(0, 51, 153);

            lblTitle.AutoSize = false;

            lblTitle.Size = new Size(950, 60);

            lblTitle.Location = new Point(0, 20);

            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // =========================================
            // HÌNH ẢNH CỬA HÀNG
            // =========================================

            picStore = new PictureBox();

            picStore.Size = new Size(250, 250);

            picStore.Location = new Point(10, 200);

            picStore.SizeMode = PictureBoxSizeMode.StretchImage;

            string path = @"Image\store.png";

            picStore.Image = Image.FromFile(path);

            // =========================================
            // NÚT THÊM NHÂN VIÊN
            // =========================================

            btnThemnv = CreateMenuButton(
                @"Image\Themnv.png",
                "1. Thêm nhân viên",
                new Point(300, 130)
            );
            btnThemnv.Click += BtnThemnv_Click;
            // =========================================
            // NÚT TRA CỨU NHÂN VIÊN
            // =========================================

            btnTraCuuNhanVien = CreateMenuButton(
                @"Image\Timkiem.png",
                "2. Tra cứu nhân viên",
                new Point(300, 250)
            );
            btnTraCuuNhanVien.Click += BtnTraCuuNhanVien_Click;
            // =========================================
            // NÚT TÍNH LƯƠNG
            // =========================================

            btnTinhLuong = CreateMenuButton(
                @"Image\Tinhtoan.png",
                "3. Tính toán lương nhân viên",
                new Point(300, 370)
            );

            btnTinhLuong.Click += BtnTinhLuong_Click;

            // =========================================
            // NÚT THỐNG KÊ LƯƠNG
            // =========================================

            btnThongKeLuong = CreateMenuButton(
                @"Image\Baocao.png",
                "4. Thống kê lương nhân viên",
                new Point(300, 490)
            );

            btnThongKeLuong.Click += BtnThongKeLuong_Click;

            // =========================================
            // NÚT THOÁT
            // =========================================

            btnThoat = new Button();

            btnThoat.Text = "Thoát";

            btnThoat.Font = new Font("Arial", 14, FontStyle.Bold);

            btnThoat.BackColor = Color.Orange;

            btnThoat.ForeColor = Color.White;

            btnThoat.FlatStyle = FlatStyle.Flat;

            btnThoat.Size = new Size(160, 55);

            btnThoat.Location = new Point(760, 595);

            btnThoat.Click += (s, e) =>
            {
                Application.Exit();
            };

            // =========================================
            // ADD CONTROL
            // =========================================

            khungNoiDung.Controls.Add(lblTitle);

            khungNoiDung.Controls.Add(picStore);

            khungNoiDung.Controls.Add(btnThemnv);

            khungNoiDung.Controls.Add(btnTraCuuNhanVien);

            khungNoiDung.Controls.Add(btnTinhLuong);

            khungNoiDung.Controls.Add(btnThongKeLuong);

            khungNoiDung.Controls.Add(btnThoat);
        }

        // =========================================
        // HÀM TẠO BUTTON MENU
        // =========================================

        private Button CreateMenuButton(string imagePath, string text, Point location)
        {
            Button btn = new Button();

            btn.Image = new Bitmap(
                Image.FromFile(imagePath),
                new Size(50, 50)
            );

            btn.Text = "     " + text;

            btn.Font = new Font("Arial", 16, FontStyle.Bold);

            btn.ForeColor = Color.FromArgb(0, 51, 153);

            btn.BackColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;

            btn.FlatAppearance.BorderColor = Color.Green;

            btn.FlatAppearance.BorderSize = 1;

            btn.Size = new Size(620, 90);

            btn.Location = location;

            // Ảnh bên trái
            btn.ImageAlign = ContentAlignment.MiddleLeft;

            // Text bên trái
            btn.TextAlign = ContentAlignment.MiddleLeft;

            // Khoảng cách giữa ảnh và text
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;

            // Padding đẹp
            btn.Padding = new Padding(15, 0, 0, 0);

            return btn;
        }

        // =========================================
        // CĂN GIỮA KHI PHÓNG TO THU NHỎ
        // =========================================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (khungNoiDung != null)
            {
                khungNoiDung.Left =
                    (ClientSize.Width - khungNoiDung.Width) / 2;
            }
        }

        // =========================================
        // SỰ KIỆN
        // =========================================

        private void BtnThemnv_Click(object sender, EventArgs e)
        {
            Themnv frm = new Themnv();

            frm.ShowDialog();
        }
        private void BtnTraCuuNhanVien_Click(object sender, EventArgs e)
        {
            TraCuuNhanVien frm = new TraCuuNhanVien();

            frm.ShowDialog();
        }
        private void BtnTinhLuong_Click(object sender, EventArgs e)
        {
            TinhLuongNhanVien frm = new TinhLuongNhanVien();

            frm.ShowDialog();
        }

        private void BtnThongKeLuong_Click(object sender, EventArgs e)
        {
            Bc_tkLuongnhanvien frm = new Bc_tkLuongnhanvien();

            frm.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}