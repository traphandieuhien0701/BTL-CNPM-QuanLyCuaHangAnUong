using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BTL_CNPM_TinhLuongNhanVien
{
    public partial class Themnv : Form
    {
        private Panel panel1;

        private Label lblThemNV, lblMaNV, lblHoTen, lblNgaySinh, lblGioiTinh,
                      lblDiaChi, lblEmail, lblSDT, lblChucVu;

        private TextBox txtMaNV, txtTen, txtDiaChi, txtEmail, txtSDT;

        private DateTimePicker dtpNgaySinh;

        private RadioButton rdoNam, rdoNu;

        private ComboBox cboChucVu;

        private Button btnThem, btnSua, btnXoa, btnKoGhi, btnThoat;

        private void Themnv_Load_1(object sender, EventArgs e)
        {

        }

        string connStr =
@"Data Source=.;Initial Catalog=QL_CuaHang_AnUong;Integrated Security=True";

        public Themnv()
        {
            InitializeComponent();
            this.Load += Themnv_Load;
            TaoGiaoDien();
        }
        //private void Themnv_Load(object sender, EventArgs e)
        //{
        // //   LoadChucVu();

        //    TaoMaNVTuDong();
        //}
        private void TaoMaNVTuDong()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        "SELECT TOP 1 MaNV FROM NHANVIEN ORDER BY MaNV DESC";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    object result =
                        cmd.ExecuteScalar();

                    if (result == null)
                    {
                        txtMaNV.Text = "NV001";
                    }
                    else
                    {
                        string maCuoi = result.ToString();

                        int so =
                            int.Parse(maCuoi.Substring(2)) + 1;

                        txtMaNV.Text =
                            "NV" + so.ToString("000");
                    }

                    txtMaNV.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tạo mã nhân viên: " + ex.Message
                );
            }
        }

        private void TaoGiaoDien()
        {
            // =========================
            // FORM
            // =========================

            this.Text = "Thêm nhân viên";

            this.Size = new Size(1200, 800);

            this.StartPosition = FormStartPosition.CenterScreen;

            this.BackColor = Color.White;

            Font = new Font("Segoe UI", 10);
            this.MinimumSize = new Size(1200, 800);

            // =========================
            // PANEL CHÍNH
            // =========================

            panel1 = new Panel();

            panel1.Size = new Size(1000, 650);

            panel1.Location = new Point(
    (this.ClientSize.Width - panel1.Width) / 2,
    (this.ClientSize.Height - panel1.Height) / 2
);

            panel1.BackColor = Color.White;

            //panel1.Paint += panel1_Paint;

            Controls.Add(panel1);

            // =========================
            // TITLE
            // =========================

            lblThemNV = new Label();

            lblThemNV.Text = "THÊM NHÂN VIÊN";

            lblThemNV.Font = new Font("Segoe UI", 22, FontStyle.Bold);

            lblThemNV.ForeColor = Color.FromArgb(0, 51, 153);

            lblThemNV.AutoSize = false;

            lblThemNV.Size = new Size(900, 50);

            lblThemNV.TextAlign = ContentAlignment.MiddleCenter;

            lblThemNV.Location = new Point(0, 10);

            panel1.Controls.Add(lblThemNV);

            // =========================
            // LABEL + TEXTBOX
            // =========================

            lblMaNV = new Label();
            lblMaNV.Text = "Mã nhân viên";
            lblMaNV.Location = new Point(60, 90);
            lblMaNV.AutoSize = true;
            panel1.Controls.Add(lblMaNV);

            txtMaNV = new TextBox();
            txtMaNV.Size = new Size(250, 30);
            txtMaNV.Location = new Point(200, 85);
            panel1.Controls.Add(txtMaNV);

            lblHoTen = new Label();
            lblHoTen.Text = "Họ và tên";
            lblHoTen.Location = new Point(500, 90);
            lblHoTen.AutoSize = true;
            panel1.Controls.Add(lblHoTen);

            txtTen = new TextBox();
            txtTen.Size = new Size(250, 30);
            txtTen.Location = new Point(620, 85);
            panel1.Controls.Add(txtTen);

            // =========================
            // NGÀY SINH
            // =========================

            lblNgaySinh = new Label();
            lblNgaySinh.Text = "Ngày sinh";
            lblNgaySinh.Location = new Point(60, 150);
            lblNgaySinh.AutoSize = true;
            panel1.Controls.Add(lblNgaySinh);

            dtpNgaySinh = new DateTimePicker();
            dtpNgaySinh.Size = new Size(250, 30);
            dtpNgaySinh.Location = new Point(200, 145);
            panel1.Controls.Add(dtpNgaySinh);

            // =========================
            // GIỚI TÍNH
            // =========================

            lblGioiTinh = new Label();
            lblGioiTinh.Text = "Giới tính";
            lblGioiTinh.Location = new Point(500, 150);
            lblGioiTinh.AutoSize = true;
            panel1.Controls.Add(lblGioiTinh);

            rdoNam = new RadioButton();
            rdoNam.Text = "Nam";
            rdoNam.Location = new Point(620, 145);
            rdoNam.Checked = true;
            panel1.Controls.Add(rdoNam);

            rdoNu = new RadioButton();
            rdoNu.Text = "Nữ";
            rdoNu.Location = new Point(730, 145);
            panel1.Controls.Add(rdoNu);

            // =========================
            // ĐỊA CHỈ
            // =========================

            lblDiaChi = new Label();
            lblDiaChi.Text = "Địa chỉ";
            lblDiaChi.Location = new Point(60, 210);
            lblDiaChi.AutoSize = true;
            panel1.Controls.Add(lblDiaChi);

            txtDiaChi = new TextBox();
            txtDiaChi.Size = new Size(670, 30);
            txtDiaChi.Location = new Point(200, 205);
            panel1.Controls.Add(txtDiaChi);

            // =========================
            // EMAIL
            // =========================

            lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.Location = new Point(60, 270);
            lblEmail.AutoSize = true;
            panel1.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Size = new Size(250, 30);
            txtEmail.Location = new Point(200, 265);
            panel1.Controls.Add(txtEmail);

            // =========================
            // SĐT
            // =========================

            lblSDT = new Label();
            lblSDT.Text = "Số điện thoại";
            lblSDT.Location = new Point(500, 270);
            lblSDT.AutoSize = true;
            panel1.Controls.Add(lblSDT);

            txtSDT = new TextBox();
            txtSDT.Size = new Size(250, 30);
            txtSDT.Location = new Point(620, 265);
            panel1.Controls.Add(txtSDT);

            // =========================
            // CHỨC VỤ
            // =========================

            lblChucVu = new Label();
            lblChucVu.Text = "Chức vụ";
            lblChucVu.Location = new Point(60, 330);
            lblChucVu.AutoSize = true;
            panel1.Controls.Add(lblChucVu);

            cboChucVu = new ComboBox();
            cboChucVu.Size = new Size(250, 35);
            cboChucVu.Location = new Point(200, 325);
            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            panel1.Controls.Add(cboChucVu);

            // =========================
            // BUTTON
            // =========================

            btnThem = TaoButton("Thêm", 80, 450);

            btnSua = TaoButton("Sửa", 250, 450);

            btnXoa = TaoButton("Xóa", 420, 450);

            btnKoGhi = TaoButton("Không ghi", 590, 450);

            btnThoat = TaoButton("Thoát", 760, 450);

            panel1.Controls.Add(btnThem);

            panel1.Controls.Add(btnSua);

            panel1.Controls.Add(btnXoa);

            panel1.Controls.Add(btnKoGhi);

            panel1.Controls.Add(btnThoat);

            // =========================
            // EVENT
            // =========================

            btnThem.Click += btnThem_Click;

            btnSua.Click += btnSua_Click;

            btnXoa.Click += btnXoa_Click;

            btnKoGhi.Click += btnKhongGhi_Click;

            btnThoat.Click += btnThoat_Click;
        }
        private void Themnv_Load(object sender, EventArgs e)
        {
            TaoMaNVTuDong();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql =
                    "SELECT MaCV, TenCV FROM CHUCVU";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cboChucVu.DataSource = dt;

                cboChucVu.DisplayMember = "TenCV";

                cboChucVu.ValueMember = "MaCV";

                cboChucVu.SelectedIndex = -1;
            }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panel1 != null)
            {
                panel1.Location = new Point(
                    (this.ClientSize.Width - panel1.Width) / 2,
                    (this.ClientSize.Height - panel1.Height) / 2
                );
            }
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ và tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập Email!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Email không hợp lệ!", "Lỗi định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập Số điện thoại!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            if (txtSDT.Text.Length < 10 || !txtSDT.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm ít nhất 10 chữ số!", "Lỗi định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            if (cboChucVu.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Chức vụ!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChucVu.Focus();
                return false;
            }

            // Kiểm tra tuổi từ 18 đến 60
            int tuoi = DateTime.Today.Year - dtpNgaySinh.Value.Year;
            if (dtpNgaySinh.Value.Date > DateTime.Today.AddYears(-tuoi)) tuoi--;
            if (tuoi < 18 || tuoi > 60)
            {
                MessageBox.Show("Tuổi nhân viên phải từ 18 đến 60!", "Lỗi dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }

            return true;
        }

        private void XoaForm()
        {
            txtTen.Clear();

            txtDiaChi.Clear();

            txtEmail.Clear();

            txtSDT.Clear();

            cboChucVu.SelectedIndex = -1;

            rdoNam.Checked = true;

            dtpNgaySinh.Value = DateTime.Today;

            TaoMaNVTuDong();
        }

        // ======== BUTTON THÊM ========
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    int gioiTinh = rdoNam.Checked ? 1 : 0;

                    string[] hoTen =
                        txtTen.Text.Trim().Split(' ');

                    string ho = hoTen[0];

                    string ten =
                        hoTen[hoTen.Length - 1];

                    string tenLot = "";

                    for (int i = 1; i < hoTen.Length - 1; i++)
                    {
                        tenLot += hoTen[i] + " ";
                    }

                    string sql =
                        @"INSERT INTO NHANVIEN
                        (
                            MaNV,
                            HoNV,
                            TenLot,
                            TenNV,
                            NgaySinh,
                            GioiTinh,
                            DiaChi,
                            Email,
                            SoDienThoai,
                            MaCV
                        )
                        VALUES
                        (
                            @MaNV,
                            @HoNV,
                            @TenLot,
                            @TenNV,
                            @NgaySinh,
                            @GioiTinh,
                            @DiaChi,
                            @Email,
                            @SDT,
                            @MaCV
                        )";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaNV",
                        txtMaNV.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@HoNV",
                        ho
                    );

                    cmd.Parameters.AddWithValue(
                        "@TenLot",
                        tenLot.Trim()
                    );

                    cmd.Parameters.AddWithValue(
                        "@TenNV",
                        ten
                    );

                    cmd.Parameters.AddWithValue(
                        "@NgaySinh",
                        dtpNgaySinh.Value
                    );

                    cmd.Parameters.AddWithValue(
                        "@GioiTinh",
                        gioiTinh
                    );

                    cmd.Parameters.AddWithValue(
                        "@DiaChi",
                        txtDiaChi.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        txtEmail.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@SDT",
                        txtSDT.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@MaCV",
                        cboChucVu.SelectedValue
                    );

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Thêm nhân viên thành công!"
                    );

                    XoaForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ======== BUTTON SỬA ========
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    int gioiTinh = rdoNam.Checked ? 1 : 0;

                    string[] hoTen =
                        txtTen.Text.Trim().Split(' ');

                    string ho = hoTen[0];

                    string ten =
                        hoTen[hoTen.Length - 1];

                    string tenLot = "";

                    for (int i = 1; i < hoTen.Length - 1; i++)
                    {
                        tenLot += hoTen[i] + " ";
                    }

                    string sql =
                        @"UPDATE NHANVIEN
                        SET
                            HoNV = @HoNV,
                            TenLot = @TenLot,
                            TenNV = @TenNV,
                            NgaySinh = @NgaySinh,
                            GioiTinh = @GioiTinh,
                            DiaChi = @DiaChi,
                            Email = @Email,
                            SoDienThoai = @SDT,
                            MaCV = @MaCV
                        WHERE MaNV = @MaNV";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaNV",
                        txtMaNV.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@HoNV",
                        ho
                    );

                    cmd.Parameters.AddWithValue(
                        "@TenLot",
                        tenLot.Trim()
                    );

                    cmd.Parameters.AddWithValue(
                        "@TenNV",
                        ten
                    );

                    cmd.Parameters.AddWithValue(
                        "@NgaySinh",
                        dtpNgaySinh.Value
                    );

                    cmd.Parameters.AddWithValue(
                        "@GioiTinh",
                        gioiTinh
                    );

                    cmd.Parameters.AddWithValue(
                        "@DiaChi",
                        txtDiaChi.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        txtEmail.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@SDT",
                        txtSDT.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@MaCV",
                        cboChucVu.SelectedValue
                    );

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Cập nhật nhân viên thành công!"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ======== BUTTON XÓA ========
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập mã nhân viên!"
                );

                return;
            }

            DialogResult kq =
                MessageBox.Show(
                    "Bạn có chắc muốn xóa?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo
                );

            if (kq == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn =
                        new SqlConnection(connStr))
                    {
                        conn.Open();

                        string sql =
                            "DELETE FROM NHANVIEN WHERE MaNV=@MaNV";

                        SqlCommand cmd =
                            new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue(
                            "@MaNV",
                            txtMaNV.Text
                        );

                        cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            "Xóa nhân viên thành công!"
                        );

                        XoaForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ======== BUTTON KHÔNG GHI ========
        private void btnKhongGhi_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có muốn hủy thao tác và xóa trắng form không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
                XoaForm();
        }

        // ======== BUTTON THOÁT ========
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn thoát không?",
                "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
                this.Close();
        }


        
        private Button TaoButton(string text, int x, int y)
        {
            Button btn = new Button();

            btn.Text = text;

            btn.Size = new Size(130, 45);

            btn.Location = new Point(x, y);

            btn.BackColor = Color.FromArgb(255, 140, 0);

            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;

            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            return btn;
        }
    }
}
