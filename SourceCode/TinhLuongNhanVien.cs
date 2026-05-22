using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BTL_CNPM_TinhLuongNhanVien
{
    public partial class TinhLuongNhanVien : Form
    {
        Panel khungNoiDung;
        ComboBox cboMaNV, cboThang, cboNam;
        TextBox txtHoTen, txtGioiTinh, txtNgaySinh, txtChucVu;
        TextBox txtSoNgayCong, txtLuongCoBan, txtPhuCap, txtThuong, txtKhauTru, txtGhiChu;
        TextBox txtTongLuong, txtLuongThucNhan;
        DataGridView dgv;
        int stt = 1;
        bool dangNapDuLieu = false;

        string connStr = @"Data Source=.;Initial Catalog=QL_CuaHang_AnUong;Integrated Security=True;TrustServerCertificate=True";

        public TinhLuongNhanVien()
        {
            InitializeComponent();
            Controls.Clear();
            ThietKeGiaoDien();
            LoadMaNhanVien();
        }

        private void TinhLuongNhanVien_Load(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }

        void ThietKeGiaoDien()
        {
            Text = "Tính toán lương nhân viên";
            ClientSize = new Size(1250, 850);
            MinimumSize = new Size(1150, 820);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label title = new Label
            {
                Text = "TÍNH TOÁN LƯƠNG NHÂN VIÊN",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 55, 160),
                Dock = DockStyle.Top,
                Height = 75,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(title);

            khungNoiDung = new Panel
            {
                Size = new Size(1200, 760),
                Location = new Point((ClientSize.Width - 1200) / 2, 80),
                BackColor = Color.White
            };
            Controls.Add(khungNoiDung);

            GroupBox gbNV = TaoGroupBox("1. THÔNG TIN NHÂN VIÊN", 0, 0, 390, 390);
            GroupBox gbLuong = TaoGroupBox("2. THÔNG TIN TÍNH LƯƠNG", 405, 0, 390, 390);
            GroupBox gbKetQua = TaoGroupBox("3. KẾT QUẢ TÍNH LƯƠNG", 810, 0, 390, 390);

            khungNoiDung.Controls.Add(gbNV);
            khungNoiDung.Controls.Add(gbLuong);
            khungNoiDung.Controls.Add(gbKetQua);

            // 1. THÔNG TIN NHÂN VIÊN
            ThemLabel(gbNV, "Mã nhân viên:", 20, 45);
            cboMaNV = new ComboBox
            {
                Location = new Point(130, 42),
                Size = new Size(240, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            gbNV.Controls.Add(cboMaNV);
            gbNV.Controls.Add(cboMaNV);
            cboMaNV.SelectedIndexChanged += CboMaNV_SelectedIndexChanged;

            ThemLabel(gbNV, "Họ và tên:", 20, 95);
            txtHoTen = ThemTextBoxReadOnly(gbNV, 130, 92, 240);

            ThemLabel(gbNV, "Giới tính:", 20, 145);
            txtGioiTinh = ThemTextBoxReadOnly(gbNV, 130, 142, 240);

            ThemLabel(gbNV, "Ngày sinh:", 20, 195);
            txtNgaySinh = ThemTextBoxReadOnly(gbNV, 130, 192, 240);

            ThemLabel(gbNV, "Chức vụ:", 20, 245);
            txtChucVu = ThemTextBoxReadOnly(gbNV, 130, 242, 240);

            // 2. THÔNG TIN TÍNH LƯƠNG
            ThemLabel(gbLuong, "Kỳ lương:", 20, 45);
            cboThang = new ComboBox
            {
                Location = new Point(180, 42),
                Size = new Size(70, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cboNam = new ComboBox
            {
                Location = new Point(260, 42),
                Size = new Size(80, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cboThang.Items.AddRange(new string[] { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" });
            cboNam.Items.AddRange(new string[] { "2024", "2025", "2026" });
            cboThang.Text = "05";
            cboNam.Text = "2024";
            gbLuong.Controls.Add(cboThang);
            gbLuong.Controls.Add(cboNam);

            ThemLabel(gbLuong, "Số ngày công:", 20, 95);
            txtSoNgayCong = ThemTextBoxReadOnly(gbLuong, 180, 92, 135);
            ThemLabel(gbLuong, "ngày", 325, 98);

            ThemLabel(gbLuong, "Lương cơ bản:", 20, 145);
            txtLuongCoBan = ThemTextBoxReadOnly(gbLuong, 180, 142, 135);
            ThemLabel(gbLuong, "VNĐ", 325, 148);

            ThemLabel(gbLuong, "Phụ cấp:", 20, 195);
            txtPhuCap = ThemTextBoxReadOnly(gbLuong, 180, 192, 135);
            ThemLabel(gbLuong, "VNĐ", 325, 198);

            ThemLabel(gbLuong, "Thưởng:", 20, 245);
            txtThuong = ThemTextBoxReadOnly(gbLuong, 180, 242, 135);
            ThemLabel(gbLuong, "VNĐ", 325, 248);

            ThemLabel(gbLuong, "Khấu trừ:", 20, 295);
            txtKhauTru = ThemTextBoxReadOnly(gbLuong, 180, 292, 135);
            ThemLabel(gbLuong, "VNĐ", 325, 298);

            ThemLabel(gbLuong, "Ghi chú:", 20, 335);
            txtGhiChu = new TextBox
            {
                Location = new Point(90, 330),
                Size = new Size(280, 50),
                Multiline = true,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            gbLuong.Controls.Add(txtGhiChu);

            // 3. KẾT QUẢ TÍNH LƯƠNG
            ThemLabel(gbKetQua, "Tổng lương:", 20, 80);
            txtTongLuong = ThemTextBoxReadOnly(gbKetQua, 170, 72, 170);
            txtTongLuong.TextAlign = HorizontalAlignment.Right;
            txtTongLuong.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            ThemLabel(gbKetQua, "VNĐ", 345, 80);

            Label lblThucNhan = ThemLabel(gbKetQua, "Lương thực nhận:", 20, 145);
            lblThucNhan.ForeColor = Color.Green;
            lblThucNhan.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtLuongThucNhan = ThemTextBoxReadOnly(gbKetQua, 170, 137, 170);
            txtLuongThucNhan.TextAlign = HorizontalAlignment.Right;
            txtLuongThucNhan.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            txtLuongThucNhan.ForeColor = Color.FromArgb(0, 120, 40);
            ThemLabel(gbKetQua, "VNĐ", 345, 145);

            // 4. DANH SÁCH LƯƠNG NHÂN VIÊN
            GroupBox gbBang = TaoGroupBox("4. DANH SÁCH KẾT QUẢ TÍNH LƯƠNG NHÂN VIÊN", 0, 410, 1200, 205);
            khungNoiDung.Controls.Add(gbBang);

            dgv = new DataGridView
            {
                Location = new Point(15, 35),
                Size = new Size(1170, 155),
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BorderStyle = BorderStyle.FixedSingle
            };

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(0, 70, 170);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns.Add("STT", "STT");
            dgv.Columns.Add("MaNV", "Mã NV");
            dgv.Columns.Add("HoTen", "Họ và tên");
            dgv.Columns.Add("ChucVu", "Chức vụ");
            dgv.Columns.Add("KyLuong", "Kỳ lương");
            dgv.Columns.Add("NgayCong", "Ngày công");
            dgv.Columns.Add("LuongCB", "Lương cơ bản");
            dgv.Columns.Add("GhiChu", "Ghi chú");
            dgv.Columns.Add("TongLuong", "Tổng lương");
            dgv.Columns.Add("ThucNhan", "Lương thực nhận");

            dgv.Columns.Add("PhuCap", "Phụ cấp");
            dgv.Columns.Add("Thuong", "Thưởng");
            dgv.Columns.Add("KhauTru", "Khấu trừ");

            dgv.Columns["PhuCap"].Visible = false;
            dgv.Columns["Thuong"].Visible = false;
            dgv.Columns["KhauTru"].Visible = false;

            dgv.Columns["STT"].Width = 45;
            dgv.Columns["ThucNhan"].DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230);
            dgv.Columns["ThucNhan"].DefaultCellStyle.ForeColor = Color.FromArgb(0, 120, 40);
            dgv.Columns["ThucNhan"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            dgv.CellClick += Dgv_CellClick;
            dgv.SelectionChanged += Dgv_SelectionChanged;

            gbBang.Controls.Add(dgv);

            // Buttons - căn giữa toàn bộ cụm nút
            int buttonWidth = 170;
            int gap = 45;
            int yButton = 650;
            int totalButtonWidth = buttonWidth * 5 + gap * 4;
            int startX = (khungNoiDung.Width - totalButtonWidth) / 2;

            Button btnTinh = TaoButtonCam("Tính lương", startX, yButton);
            Button btnTinhTatCa = TaoButtonCam("Tính tất cả", startX + (buttonWidth + gap) * 1, yButton);
            Button btnLuu = TaoButtonCam("Lưu kết quả", startX + (buttonWidth + gap) * 2, yButton);
            Button btnLamMoi = TaoButtonCam("Làm mới", startX + (buttonWidth + gap) * 3, yButton);
            Button btnThoat = TaoButtonCam("Thoát", startX + (buttonWidth + gap) * 4, yButton);

            btnTinh.Click += BtnTinh_Click;
            btnTinhTatCa.Click += BtnTinhTatCa_Click;
            btnLuu.Click += BtnLuu_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnThoat.Click += BtnThoat_Click;

            khungNoiDung.Controls.Add(btnTinh);
            khungNoiDung.Controls.Add(btnTinhTatCa);
            khungNoiDung.Controls.Add(btnLuu);
            khungNoiDung.Controls.Add(btnLamMoi);
            khungNoiDung.Controls.Add(btnThoat);
        }

        private void LoadMaNhanVien()
        {
            cboMaNV.Items.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT MaNV FROM NHANVIEN ORDER BY MaNV", conn))
                {
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                            cboMaNV.Items.Add(rd["MaNV"].ToString());
                    }
                }

                if (cboMaNV.Items.Count > 0)
                {
                    dangNapDuLieu = true;
                    cboMaNV.SelectedIndex = 0;
                    dangNapDuLieu = false;
                    TimNhanVien(cboMaNV.SelectedItem.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải mã nhân viên:\n" + ex.Message, "Lỗi");
            }
        }

        private void CboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu) return;
            if (cboMaNV.SelectedItem == null) return;

            TimNhanVien(cboMaNV.SelectedItem.ToString());
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            if (cboMaNV.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn mã nhân viên.", "Thông báo");
                return;
            }

            TimNhanVien(cboMaNV.SelectedItem.ToString());
        }

        private void TimNhanVien(string maNV)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
SELECT NV.MaNV,
       NV.HoNV + CASE WHEN NV.TenLot IS NULL OR NV.TenLot = N'' THEN N' ' ELSE N' ' + NV.TenLot + N' ' END + NV.TenNV AS HoTen,
       CASE WHEN NV.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinh,
       CONVERT(VARCHAR(10), NV.NgaySinh, 103) AS NgaySinh,
       CV.TenCV,
       CV.LuongCoBan
FROM NHANVIEN NV
INNER JOIN CHUCVU CV ON NV.MaCV = CV.MaCV
WHERE NV.MaNV = @MaNV";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", maNV);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtHoTen.Text = rd["HoTen"].ToString();
                                txtGioiTinh.Text = rd["GioiTinh"].ToString();
                                txtNgaySinh.Text = rd["NgaySinh"].ToString();
                                txtChucVu.Text = rd["TenCV"].ToString();
                                txtLuongCoBan.Text = FormatNumber(rd["LuongCoBan"]);
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy nhân viên.", "Thông báo");
                                return;
                            }
                        }
                    }

                    txtSoNgayCong.Text = "26";
                    txtPhuCap.Text = LayThamSo("TS03").ToString("N0");
                    txtThuong.Text = LayThamSo("TS04").ToString("N0");
                    txtKhauTru.Text = LayThamSo("TS05").ToString("N0");
                    txtGhiChu.Clear();
                    txtTongLuong.Clear();
                    txtLuongThucNhan.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm nhân viên:\n" + ex.Message, "Lỗi");
            }
        }

        private decimal LayThamSo(string maTS)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT GiaTri FROM THAMSO WHERE MaTS = @MaTS AND TinhTrang = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTS", maTS);
                    conn.Open();
                    object kq = cmd.ExecuteScalar();
                    if (kq == null || kq == DBNull.Value) return 0;
                    return Convert.ToDecimal(kq);
                }
            }
            catch
            {
                return 0;
            }
        }

        private void BtnTinh_Click(object sender, EventArgs e)
        {
            ThemLuongVaoBang();
        }

        private void BtnTinhTatCa_Click(object sender, EventArgs e)
        {
            dangNapDuLieu = true;
            dgv.Rows.Clear();
            stt = 1;
            dangNapDuLieu = false;

            for (int i = 0; i < cboMaNV.Items.Count; i++)
            {
                cboMaNV.SelectedIndex = i;
                TimNhanVien(cboMaNV.SelectedItem.ToString());
                ThemLuongVaoBang();
            }

            MessageBox.Show("Đã tính lương cho toàn bộ nhân viên.", "Thông báo");
        }

        private void ThemLuongVaoBang()
        {
            if (cboMaNV.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thông báo");
                return;
            }

            string maNV = cboMaNV.SelectedItem.ToString();
            string kyLuong = cboThang.Text + "/" + cboNam.Text;
            int thang = int.Parse(cboThang.Text);
            int nam = int.Parse(cboNam.Text);

            int rowTrung = TimDongTrungTrongBang(maNV, kyLuong);
            if (rowTrung >= 0)
            {
                MessageBox.Show(
                    "Nhân viên này đã được tính lương trong kỳ " + kyLuong + ".\nVui lòng chọn dòng đã có hoặc bấm Làm mới nếu muốn tính lại.",
                    "Dữ liệu trùng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dgv.ClearSelection();
                dgv.Rows[rowTrung].Selected = true;
                dgv.CurrentCell = dgv.Rows[rowTrung].Cells["MaNV"];
                return;
            }

            if (DaCoLuongTrongCSDL(maNV, thang, nam))
            {
                DialogResult kq = MessageBox.Show(
                    "Nhân viên " + maNV + " đã có dữ liệu lương trong CSDL ở kỳ " + kyLuong + ".\nBạn vẫn muốn thêm vào danh sách hiện tại để xem lại không?",
                    "Cảnh báo trùng kỳ lương",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (kq != DialogResult.Yes) return;
            }

            decimal soNgayCong = ParseMoney(txtSoNgayCong.Text);
            decimal luongCoBan = ParseMoney(txtLuongCoBan.Text);
            decimal phuCap = ParseMoney(txtPhuCap.Text);
            decimal thuong = ParseMoney(txtThuong.Text);
            decimal khauTru = ParseMoney(txtKhauTru.Text);

            decimal tongLuong = luongCoBan * soNgayCong + phuCap + thuong;
            decimal luongThucNhan = tongLuong - khauTru;

            txtTongLuong.Text = tongLuong.ToString("N0");
            txtLuongThucNhan.Text = luongThucNhan.ToString("N0");

            int rowIndex = dgv.Rows.Add(
                stt++,
                maNV,
                txtHoTen.Text,
                txtChucVu.Text,
                kyLuong,
                soNgayCong.ToString("N0"),
                luongCoBan.ToString("N0"),
                txtGhiChu.Text,
                tongLuong.ToString("N0"),
                luongThucNhan.ToString("N0"),
                phuCap.ToString("N0"),
                thuong.ToString("N0"),
                khauTru.ToString("N0")
            );

            dgv.ClearSelection();
            dgv.Rows[rowIndex].Selected = true;
            dgv.CurrentCell = dgv.Rows[rowIndex].Cells["MaNV"];
        }

        private int TimDongTrungTrongBang(string maNV, string kyLuong)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                string maTrongBang = row.Cells["MaNV"].Value == null ? "" : row.Cells["MaNV"].Value.ToString();
                string kyTrongBang = row.Cells["KyLuong"].Value == null ? "" : row.Cells["KyLuong"].Value.ToString();

                if (maTrongBang == maNV && kyTrongBang == kyLuong)
                    return row.Index;
            }

            return -1;
        }

        private bool DaCoLuongTrongCSDL(string maNV, int thang, int nam)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM HOADONLUONG HD
INNER JOIN CHITIETLUONG CT ON HD.MaHD = CT.MaHD
WHERE CT.MaNV = @MaNV AND HD.KyLuong = @KyLuong AND HD.Nam = @Nam", conn))
                {
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@KyLuong", thang);
                    cmd.Parameters.AddWithValue("@Nam", nam);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CapNhatThongTinTuDongDuocChon();
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatThongTinTuDongDuocChon();
        }

        private void CapNhatThongTinTuDongDuocChon()
        {
            if (dangNapDuLieu) return;
            if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow) return;

            DataGridViewRow row = dgv.CurrentRow;
            if (row.Cells["MaNV"].Value == null) return;

            string maNV = row.Cells["MaNV"].Value.ToString();

            if (cboMaNV.Items.Contains(maNV))
                cboMaNV.SelectedItem = maNV;

            TimNhanVien(maNV);

            if (row.Cells["KyLuong"].Value != null)
            {
                string[] parts = row.Cells["KyLuong"].Value.ToString().Split('/');
                if (parts.Length == 2)
                {
                    cboThang.Text = parts[0];
                    cboNam.Text = parts[1];
                }
            }

            txtSoNgayCong.Text = row.Cells["NgayCong"].Value == null ? "" : row.Cells["NgayCong"].Value.ToString();
            txtLuongCoBan.Text = row.Cells["LuongCB"].Value == null ? "" : row.Cells["LuongCB"].Value.ToString();
            txtGhiChu.Text = row.Cells["GhiChu"].Value == null ? "" : row.Cells["GhiChu"].Value.ToString();
            txtTongLuong.Text = row.Cells["TongLuong"].Value == null ? "" : row.Cells["TongLuong"].Value.ToString();
            txtLuongThucNhan.Text = row.Cells["ThucNhan"].Value == null ? "" : row.Cells["ThucNhan"].Value.ToString();

            if (row.Cells["PhuCap"].Value != null) txtPhuCap.Text = row.Cells["PhuCap"].Value.ToString();
            if (row.Cells["Thuong"].Value != null) txtThuong.Text = row.Cells["Thuong"].Value.ToString();
            if (row.Cells["KhauTru"].Value != null) txtKhauTru.Text = row.Cells["KhauTru"].Value.ToString();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            dgv.Rows.Clear();
            stt = 1;

            txtHoTen.Clear();
            txtGioiTinh.Clear();
            txtNgaySinh.Clear();
            txtChucVu.Clear();
            txtSoNgayCong.Clear();
            txtLuongCoBan.Clear();
            txtPhuCap.Clear();
            txtThuong.Clear();
            txtKhauTru.Clear();
            txtGhiChu.Clear();
            txtTongLuong.Clear();
            txtLuongThucNhan.Clear();

            if (cboMaNV.Items.Count > 0)
                cboMaNV.SelectedIndex = 0;

            cboThang.Text = "05";
            cboNam.Text = "2024";
        }
        private void BtnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn thoát không?",
                "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
                this.Close();
        }
        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu lương để lưu.", "Thông báo");
                return;
            }

            int thang = int.Parse(cboThang.Text);
            int nam = int.Parse(cboNam.Text);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string maHD = TaoMaMoi(conn, "HOADONLUONG", "MaHD", "HDL");

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmdHD = new SqlCommand(
                                "INSERT INTO HOADONLUONG(MaHD, KyLuong, Nam, NgayTao, NguoiTao) VALUES(@MaHD, @KyLuong, @Nam, GETDATE(), NULL)", conn, tran))
                            {
                                cmdHD.Parameters.AddWithValue("@MaHD", maHD);
                                cmdHD.Parameters.AddWithValue("@KyLuong", thang);
                                cmdHD.Parameters.AddWithValue("@Nam", nam);
                                cmdHD.ExecuteNonQuery();
                            }

                            foreach (DataGridViewRow row in dgv.Rows)
                            {
                                if (row.IsNewRow) continue;

                                string maNV = row.Cells["MaNV"].Value.ToString();

                                if (DaCoLuongTrongCSDLTrongTransaction(conn, tran, maNV, thang, nam))
                                    continue;

                                string maCT = TaoMaMoi(conn, "CHITIETLUONG", "MaCTLuong", "CTL", tran);
                                string maTT = TaoMaMoi(conn, "TINHTOANLUONG", "MaTT", "TT", tran);

                                decimal ngayCong = ParseMoney(row.Cells["NgayCong"].Value.ToString());
                                decimal luongCB = ParseMoney(row.Cells["LuongCB"].Value.ToString());
                                decimal phuCap = ParseMoney(row.Cells["PhuCap"].Value.ToString());
                                decimal thuong = ParseMoney(row.Cells["Thuong"].Value.ToString());
                                decimal khauTru = ParseMoney(row.Cells["KhauTru"].Value.ToString());
                                decimal tongLuong = ParseMoney(row.Cells["TongLuong"].Value.ToString());
                                decimal thucNhan = ParseMoney(row.Cells["ThucNhan"].Value.ToString());

                                using (SqlCommand cmdCT = new SqlCommand(@"
INSERT INTO CHITIETLUONG(MaCTLuong, MaHD, MaNV, SoNgayCong, LuongCoBan, PhuCap, Thuong, KhauTru, GhiChu)
VALUES(@MaCTLuong, @MaHD, @MaNV, @SoNgayCong, @LuongCoBan, @PhuCap, @Thuong, @KhauTru, @GhiChu)", conn, tran))
                                {
                                    cmdCT.Parameters.AddWithValue("@MaCTLuong", maCT);
                                    cmdCT.Parameters.AddWithValue("@MaHD", maHD);
                                    cmdCT.Parameters.AddWithValue("@MaNV", maNV);
                                    cmdCT.Parameters.AddWithValue("@SoNgayCong", Convert.ToInt32(ngayCong));
                                    cmdCT.Parameters.AddWithValue("@LuongCoBan", luongCB);
                                    cmdCT.Parameters.AddWithValue("@PhuCap", phuCap);
                                    cmdCT.Parameters.AddWithValue("@Thuong", thuong);
                                    cmdCT.Parameters.AddWithValue("@KhauTru", khauTru);
                                    cmdCT.Parameters.AddWithValue("@GhiChu", row.Cells["GhiChu"].Value == null ? "" : row.Cells["GhiChu"].Value.ToString());
                                    cmdCT.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdTT = new SqlCommand(@"
INSERT INTO TINHTOANLUONG(MaTT, MaCTLuong, TongLuong, LuongThucNhan)
VALUES(@MaTT, @MaCTLuong, @TongLuong, @LuongThucNhan)", conn, tran))
                                {
                                    cmdTT.Parameters.AddWithValue("@MaTT", maTT);
                                    cmdTT.Parameters.AddWithValue("@MaCTLuong", maCT);
                                    cmdTT.Parameters.AddWithValue("@TongLuong", tongLuong);
                                    cmdTT.Parameters.AddWithValue("@LuongThucNhan", thucNhan);
                                    cmdTT.ExecuteNonQuery();
                                }
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Đã lưu kết quả lương vào CSDL.", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu kết quả:\n" + ex.Message, "Lỗi");
            }
        }

        private bool DaCoLuongTrongCSDLTrongTransaction(SqlConnection conn, SqlTransaction tran, string maNV, int thang, int nam)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM HOADONLUONG HD
INNER JOIN CHITIETLUONG CT ON HD.MaHD = CT.MaHD
WHERE CT.MaNV = @MaNV AND HD.KyLuong = @KyLuong AND HD.Nam = @Nam", conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@KyLuong", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private string TaoMaMoi(SqlConnection conn, string table, string column, string prefix, SqlTransaction tran = null)
        {
            string sql = $@"
SELECT ISNULL(MAX(CAST(SUBSTRING({column}, {prefix.Length + 1}, 10) AS INT)), 0) + 1
FROM {table}
WHERE {column} LIKE @Prefix + '%'";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                int so = Convert.ToInt32(cmd.ExecuteScalar());
                return prefix + so.ToString("000");
            }
        }

        private decimal ParseMoney(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;

            value = value.Replace(",", "").Replace(".", "").Trim();

            decimal result;
            decimal.TryParse(value, out result);
            return result;
        }

        private string FormatNumber(object value)
        {
            if (value == null || value == DBNull.Value) return "0";

            decimal number;
            if (decimal.TryParse(value.ToString(), out number))
                return number.ToString("N0");

            return value.ToString();
        }

        GroupBox TaoGroupBox(string title, int x, int y, int w, int h)
        {
            return new GroupBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Green,
                BackColor = Color.White
            };
        }

        Label ThemLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black
            };
            parent.Controls.Add(label);
            return label;
        }

        TextBox ThemTextBox(Control parent, int x, int y, int w)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 32),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(txt);
            return txt;
        }

        TextBox ThemTextBoxReadOnly(Control parent, int x, int y, int w)
        {
            TextBox txt = ThemTextBox(parent, x, y, w);
            txt.ReadOnly = true;
            txt.BackColor = Color.FromArgb(235, 235, 235);
            return txt;
        }

        Button TaoButtonNho(string text, int x, int y, int w, int h)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = Color.FromArgb(230, 145, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        Button TaoButtonCam(string text, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(170, 45),
                BackColor = Color.FromArgb(230, 145, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (khungNoiDung != null)
                khungNoiDung.Left = (ClientSize.Width - khungNoiDung.Width) / 2;
        }
    }
}
