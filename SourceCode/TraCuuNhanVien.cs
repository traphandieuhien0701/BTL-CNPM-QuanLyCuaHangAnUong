using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BTL_CNPM_TinhLuongNhanVien
{
    public partial class TraCuuNhanVien : Form
    {
        // =========================
        // KHAI BÁO
        // =========================

        private Panel panelTimKiem, panelKetQua;

        private Label lblTitle, lblMaNV, lblGioiTinh, lblChucVu, lblKetQua;

        private TextBox txtMaNV;

        private ComboBox cboChucVu;

        private RadioButton rdoNam, rdoNu;

        private Button btnTraCuu, btnLamMoi, btnThoat;

        private DataGridView dgvKetQua;

        private DataTable duLieuGoc;
        string connStr =
@"Data Source=.;Initial Catalog=QL_CuaHang_AnUong;Integrated Security=True";

        // =========================
        // CONSTRUCTOR
        // =========================

        public TraCuuNhanVien()
        {
            InitializeComponent();

            TaoGiaoDien();

            Load += TraCuuNhanVien_Load;
        }

        // =========================
        // TẠO GIAO DIỆN
        // =========================

        private void TaoGiaoDien()
        {
            // FORM
            this.Text = "Tra cứu nhân viên";

            this.Size = new Size(1250, 800);

            this.MinimumSize = new Size(1250, 800);

            this.StartPosition = FormStartPosition.CenterScreen;

            this.BackColor = Color.White;

            this.Font = new Font("Segoe UI", 10);

            // =========================
            // PANEL TÌM KIẾM
            // =========================

            panelTimKiem = new Panel();

            panelTimKiem.Size = new Size(1100, 260);

            panelTimKiem.BackColor = Color.White;

            panelTimKiem.Location = new Point(
                (this.ClientSize.Width - panelTimKiem.Width) / 2,
                20
            );

            Controls.Add(panelTimKiem);

            // =========================
            // TITLE
            // =========================

            lblTitle = new Label();

            lblTitle.Text = "TRA CỨU NHÂN VIÊN";

            lblTitle.Font = new Font("Times New Roman", 26, FontStyle.Bold);

            lblTitle.ForeColor = Color.FromArgb(0, 51, 153);

            lblTitle.Size = new Size(1100, 50);

            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblTitle.Location = new Point(0, 10);

            panelTimKiem.Controls.Add(lblTitle);

            // =========================
            // MÃ NHÂN VIÊN
            // =========================

            lblMaNV = new Label();

            lblMaNV.Text = "Mã nhân viên:";

            lblMaNV.Location = new Point(80, 90);

            lblMaNV.AutoSize = true;

            panelTimKiem.Controls.Add(lblMaNV);

            txtMaNV = new TextBox();

            txtMaNV.Size = new Size(350, 30);

            txtMaNV.Location = new Point(200, 85);

            panelTimKiem.Controls.Add(txtMaNV);

            // =========================
            // GIỚI TÍNH
            // =========================

            lblGioiTinh = new Label();

            lblGioiTinh.Text = "Giới tính:";

            lblGioiTinh.Location = new Point(640, 90);

            lblGioiTinh.AutoSize = true;

            panelTimKiem.Controls.Add(lblGioiTinh);

            rdoNam = new RadioButton();

            rdoNam.Text = "Nam";

            rdoNam.Location = new Point(710, 88);

            panelTimKiem.Controls.Add(rdoNam);

            rdoNu = new RadioButton();

            rdoNu.Text = "Nữ";

            rdoNu.Location = new Point(830, 88);

            panelTimKiem.Controls.Add(rdoNu);

            // =========================
            // CHỨC VỤ
            // =========================

            lblChucVu = new Label();

            lblChucVu.Text = "Chức vụ:";

            lblChucVu.Location = new Point(80, 160);

            lblChucVu.AutoSize = true;

            panelTimKiem.Controls.Add(lblChucVu);

            cboChucVu = new ComboBox();

            cboChucVu.Size = new Size(350, 35);

            cboChucVu.Location = new Point(200, 155);

            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;

            panelTimKiem.Controls.Add(cboChucVu);

            // =========================
            // BUTTON
            // =========================

            btnTraCuu = TaoButton("Tra cứu", 350, 210);

            btnLamMoi = TaoButton("Làm mới", 520, 210);

            btnThoat = TaoButton("Thoát", 690, 210);

            panelTimKiem.Controls.Add(btnTraCuu);

            panelTimKiem.Controls.Add(btnLamMoi);

            panelTimKiem.Controls.Add(btnThoat);

            // =========================
            // PANEL KẾT QUẢ
            // =========================

            panelKetQua = new Panel();

            panelKetQua.Size = new Size(1100, 400);

            panelKetQua.BackColor = Color.White;

            panelKetQua.Location = new Point(
                (this.ClientSize.Width - panelKetQua.Width) / 2,
                310
            );

            Controls.Add(panelKetQua);

            // =========================
            // LABEL KẾT QUẢ
            // =========================

            lblKetQua = new Label();

            lblKetQua.Text = "KẾT QUẢ TRA CỨU";

            lblKetQua.Font = new Font("Times New Roman", 24, FontStyle.Bold);

            lblKetQua.ForeColor = Color.FromArgb(0, 51, 153);

            lblKetQua.Size = new Size(1100, 50);

            lblKetQua.TextAlign = ContentAlignment.MiddleCenter;

            lblKetQua.Location = new Point(0, 10);

            panelKetQua.Controls.Add(lblKetQua);

            // =========================
            // DATAGRIDVIEW
            // =========================

            dgvKetQua = new DataGridView();

            dgvKetQua.Size = new Size(1040, 280);

            dgvKetQua.Location = new Point(30, 80);

            dgvKetQua.BackgroundColor = Color.White;

            dgvKetQua.AllowUserToAddRows = false;

            dgvKetQua.ReadOnly = true;

            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvKetQua.RowHeadersVisible = false;



            dgvKetQua.ColumnHeadersHeight = 35;

            panelKetQua.Controls.Add(dgvKetQua);

            // =========================
            // EVENT
            // =========================

            btnTraCuu.Click += btnTraCuu_Click;

            btnLamMoi.Click += btnLamMoi_Click;

            btnThoat.Click += btnThoat_Click;
        }

        // =========================
        // LOAD FORM
        // =========================

        private void TraCuuNhanVien_Load(object sender, EventArgs e)
        {
            LoadChucVu();

            LoadNhanVien();

            DinhDangGrid();
        }
        // =========================
        // LOAD CHỨC VỤ
        // =========================
        private void LoadChucVu()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                conn.Open();

                string sql =
                    "SELECT MaCV, TenCV FROM CHUCVU";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                // thêm dòng tất cả
                DataRow row = dt.NewRow();

                row["MaCV"] = "";

                row["TenCV"] = "-- Tất cả --";

                dt.Rows.InsertAt(row, 0);

                cboChucVu.DataSource = dt;

                cboChucVu.DisplayMember = "TenCV";

                cboChucVu.ValueMember = "MaCV";
            }
        }
        // =========================
        // DỮ LIỆU từ sql
        // =========================

        private void LoadNhanVien()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                conn.Open();

                string sql =
                @"SELECT 
            NV.MaNV AS [Mã NV],

            NV.HoNV + ' ' + 
            NV.TenLot + ' ' + 
            NV.TenNV AS [Họ tên],

            CONVERT(varchar,
            NV.NgaySinh, 103) AS [Ngày sinh],

            CASE WHEN NV.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],

            CV.TenCV AS [Chức vụ],

            NV.Email AS [Email],

            NV.SoDienThoai AS [SĐT]

        FROM NHANVIEN NV

        INNER JOIN CHUCVU CV
        ON NV.MaCV = CV.MaCV";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                duLieuGoc = new DataTable();

                da.Fill(duLieuGoc);

                dgvKetQua.DataSource = duLieuGoc;
            }
        }

        // =========================
        // HIỂN THỊ DỮ LIỆU
        // =========================

        private void HienThiDuLieu(DataTable dt)
        {
            dgvKetQua.DataSource = null;

            dgvKetQua.DataSource = dt;
        }

        // =========================
        // ĐỊNH DẠNG GRID
        // =========================

        private void DinhDangGrid()
        {
            dgvKetQua.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvKetQua.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvKetQua.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvKetQua.EnableHeadersVisualStyles = false;

            dgvKetQua.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Gainsboro;
        }

        // =========================
        // BUTTON TRA CỨU
        // =========================

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        @"SELECT 
                    NV.MaNV,
                    NV.HoNV + ' ' + NV.TenLot + ' ' + NV.TenNV AS [Họ tên],
                    CONVERT(varchar, NV.NgaySinh, 103) AS [Ngày sinh],
                    CASE WHEN NV.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
                    CV.TenCV AS [Chức vụ],
                    NV.Email,
                    NV.SoDienThoai AS [SĐT]
                  FROM NHANVIEN NV
                  INNER JOIN CHUCVU CV
                    ON NV.MaCV = CV.MaCV
                  WHERE 1=1";

                    SqlCommand cmd =
                        new SqlCommand();

                    cmd.Connection = conn;

                    // =========================
                    // TRA CỨU MÃ NV
                    // =========================

                    if (txtMaNV.Text.Trim() != "")
                    {
                        sql += " AND NV.MaNV LIKE @MaNV";

                        cmd.Parameters.AddWithValue(
                            "@MaNV",
                            "%" + txtMaNV.Text.Trim() + "%"
                        );
                    }

                    // =========================
                    // TRA CỨU GIỚI TÍNH
                    // =========================

                    if (rdoNam.Checked)
                    {
                        sql += " AND NV.GioiTinh = @GioiTinh";

                        cmd.Parameters.AddWithValue(
                            "@GioiTinh",
                            1
                        );
                    }
                    else if (rdoNu.Checked)
                    {
                        sql += " AND NV.GioiTinh = @GioiTinh";

                        cmd.Parameters.AddWithValue(
                            "@GioiTinh",
                            0
                        );
                    }

                    // =========================
                    // TRA CỨU CHỨC VỤ
                    // =========================

                    if (cboChucVu.SelectedIndex > 0)
                    {
                        sql += " AND NV.MaCV = @MaCV";

                        cmd.Parameters.AddWithValue(
                            "@MaCV",
                            cboChucVu.SelectedValue
                        );
                    }

                    cmd.CommandText = sql;

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dgvKetQua.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "Không tìm thấy nhân viên!"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // BUTTON LÀM MỚI
        // =========================

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaNV.Clear();

            cboChucVu.SelectedIndex = 0;

            rdoNam.Checked = false;

            rdoNu.Checked = false;

            HienThiDuLieu(duLieuGoc);
        }

        // =========================
        // BUTTON THOÁT
        // =========================

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =========================
        // TẠO BUTTON
        // =========================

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

        // =========================
        // CĂN GIỮA KHI THU PHÓNG
        // =========================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panelTimKiem != null)
            {
                panelTimKiem.Location = new Point(
                    (this.ClientSize.Width - panelTimKiem.Width) / 2,
                    20
                );
            }

            if (panelKetQua != null)
            {
                panelKetQua.Location = new Point(
                    (this.ClientSize.Width - panelKetQua.Width) / 2,
                    310
                );
            }
        }
    }
}