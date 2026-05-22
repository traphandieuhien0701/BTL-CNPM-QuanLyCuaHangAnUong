
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BTL_CNPM_TinhLuongNhanVien
{
    public partial class Bc_tkLuongnhanvien : Form
    {
        Label lblTitle, lblKetQua, lblTongHop;

        ComboBox cboTuThang, cboDenThang, cboChucVu;

        Button btnXemBaoCao, btnInBaoCao, btnXuatExcel, btnThoat;

        DataGridView dgvLuong;

        Panel pnlTongNV, pnlTongLuong, pnlLuongTB;

        Panel khungNoiDung;

        PrintDocument pd = new PrintDocument();

        PrintPreviewDialog preview = new PrintPreviewDialog();

        string connStr =
            @"Data Source=.;Initial Catalog=QL_CuaHang_AnUong;Integrated Security=True;TrustServerCertificate=True";

        public Bc_tkLuongnhanvien()
        {
            InitializeComponent();

            Controls.Clear();

            ThietKeGiaoDien();

            Load += Bc_tkLuongnhanvien_Load;
        }

        void ThietKeGiaoDien()
        {
            Text = "Thống kê lương nhân viên";

            ClientSize = new Size(1280, 820);

            StartPosition = FormStartPosition.CenterScreen;

            BackColor = Color.White;

            Font = new Font("Segoe UI", 10);

            lblTitle = new Label
            {
                Text = "THỐNG KÊ LƯƠNG NHÂN VIÊN",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 55, 130),
                Dock = DockStyle.Top,
                Height = 75,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(lblTitle);

            khungNoiDung = new Panel
            {
                Size = new Size(1220, 720),
                BackColor = Color.White
            };

            Controls.Add(khungNoiDung);

            CanGiuaPanel();

            ThemLabel(khungNoiDung, "Từ tháng:", 40, 30);

            cboTuThang = TaoComboBox(150, 23, 240);

            cboTuThang.Items.AddRange(new string[]
            {
                "01/2024",
                "02/2024",
                "03/2024",
                "04/2024",
                "05/2024",
                "06/2024",
                "07/2024",
                "08/2024",
                "09/2024",
                "10/2024",
                "11/2024",
                "12/2024",
                "01/2025",
                "02/2025",
                "03/2025",
                "04/2025",
                "05/2025",
                "06/2025",
                "07/2025",
                "08/2025",
                "09/2025",
                "10/2025",
                "11/2025",
                "12/2025",
                "01/2026",
                "02/2026",
                "03/2026",
                "04/2026",
                "05/2026",
                "06/2026",
                "07/2026",
                "08/2026",
                "09/2026",
                "10/2026",
                "11/2026",
                "12/2026"
            });

            cboTuThang.Text = "01/2024";

            khungNoiDung.Controls.Add(cboTuThang);

            ThemLabel(khungNoiDung, "Đến tháng:", 560, 30);

            cboDenThang = TaoComboBox(690, 23, 240);

            cboDenThang.Items.AddRange(new string[]
            {
                "01/2024",
                "02/2024",
                "03/2024",
                "04/2024",
                "05/2024",
                "06/2024",
                "07/2024",
                "08/2024",
                "09/2024",
                "10/2024",
                "11/2024",
                "12/2024",
                "01/2025",
                "02/2025",
                "03/2025",
                "04/2025",
                "05/2025",
                "06/2025",
                "07/2025",
                "08/2025",
                "09/2025",
                "10/2025",
                "11/2025",
                "12/2025",
                "01/2026",
                "02/2026",
                "03/2026",
                "04/2026",
                "05/2026",
                "06/2026",
                "07/2026",
                "08/2026",
                "09/2026",
                "10/2026",
                "11/2026",
                "12/2026"
            });

            cboDenThang.Text = "12/2026";

            khungNoiDung.Controls.Add(cboDenThang);

            btnXemBaoCao = TaoButton(
                "Xem báo cáo",
                960,
                23,
                210,
                45,
                Color.FromArgb(255, 130, 0)
            );

            btnXemBaoCao.Click += BtnXemBaoCao_Click;

            khungNoiDung.Controls.Add(btnXemBaoCao);

            ThemLabel(khungNoiDung, "Chức vụ:", 40, 95);

            cboChucVu = TaoComboBox(150, 90, 400);

            khungNoiDung.Controls.Add(cboChucVu);

            lblKetQua = new Label
            {
                Text = "KẾT QUẢ BÁO CÁO",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 55, 130),
                AutoSize = true,
                Location = new Point(470, 130)
            };

            khungNoiDung.Controls.Add(lblKetQua);

            dgvLuong = new DataGridView
            {
                Location = new Point(15, 170),
                Size = new Size(1190, 300),
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.FixedSingle
            };

            dgvLuong.ColumnHeadersHeight = 45;

            dgvLuong.RowTemplate.Height = 40;

            dgvLuong.EnableHeadersVisualStyles = false;

            dgvLuong.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(220, 230, 245);

            dgvLuong.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvLuong.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvLuong.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvLuong.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvLuong.GridColor = Color.LightGray;

            dgvLuong.ReadOnly = true;

            dgvLuong.MultiSelect = false;

            dgvLuong.AutoGenerateColumns = false;

            dgvLuong.Columns.Clear();

            dgvLuong.Columns.Add("STT", "STT");
            dgvLuong.Columns.Add("MANV", "Mã NV");
            dgvLuong.Columns.Add("HOTEN", "Họ và tên");
            dgvLuong.Columns.Add("THANG", "Tháng lương");
            dgvLuong.Columns.Add("CHUCVU", "Chức vụ");
            dgvLuong.Columns.Add("TONGLUONG", "Tổng lương");
            dgvLuong.Columns.Add("PHUCAP", "Phụ cấp");
            dgvLuong.Columns.Add("KHAUTRU", "Khấu trừ");
            dgvLuong.Columns.Add("THUCNHAN", "Lương thực nhận");

            khungNoiDung.Controls.Add(dgvLuong);

            lblTongHop = new Label
            {
                Text = "TỔNG HỢP",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 55, 130),
                AutoSize = false,
                Size = new Size(220, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(500, 480)
            };

            khungNoiDung.Controls.Add(lblTongHop);

            pnlTongNV = TaoPanelTongHop(
                "Tổng số nhân viên",
                "0",
                "(người)",
                80,
                520,
                Color.FromArgb(245, 248, 255),
                Color.Blue
            );

            khungNoiDung.Controls.Add(pnlTongNV);

            pnlTongLuong = TaoPanelTongHop(
                "Tổng quỹ lương",
                "0",
                "(VND)",
                500,
                520,
                Color.FromArgb(245, 255, 245),
                Color.Green
            );

            khungNoiDung.Controls.Add(pnlTongLuong);

            pnlLuongTB = TaoPanelTongHop(
                "Lương trung bình",
                "0",
                "(VND)",
                920,
                520,
                Color.FromArgb(255, 250, 240),
                Color.OrangeRed
            );

            khungNoiDung.Controls.Add(pnlLuongTB);

            btnInBaoCao = TaoButton(
                "In báo cáo",
                80,
                630,
                240,
                50,
                Color.FromArgb(255, 140, 0)
            );

            btnInBaoCao.Click += BtnInBaoCao_Click;

            khungNoiDung.Controls.Add(btnInBaoCao);

            btnXuatExcel = TaoButton(
                "Xuất Excel",
                500,
                630,
                240,
                50,
                Color.FromArgb(255, 140, 0)
            );

            btnXuatExcel.Click += BtnExcel_Click;

            khungNoiDung.Controls.Add(btnXuatExcel);

            btnThoat = TaoButton(
                "Thoát",
                920,
                630,
                240,
                50,
                Color.FromArgb(255, 140, 0)
            );

            btnThoat.Click += (s, e) => Close();

            khungNoiDung.Controls.Add(btnThoat);
        }

        private void Bc_tkLuongnhanvien_Load(object sender, EventArgs e)
        {
            LoadChucVu();

            TaiDuLieuLuong();
        }

        private void BtnXemBaoCao_Click(object sender, EventArgs e)
        {
            TaiDuLieuLuong();

            MessageBox.Show(
                "Đã cập nhật báo cáo!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void TaiDuLieuLuong()
        {
            try
            {
                dgvLuong.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
SELECT
    nv.MaNV,
    nv.HoNV + CASE 
        WHEN nv.TenLot IS NULL OR nv.TenLot = N'' THEN N' '
        ELSE N' ' + nv.TenLot + N' '
    END + nv.TenNV AS HoTen,
    cv.TenCV,
    h.KyLuong,
    h.Nam,
    ct.LuongCoBan,
    ct.PhuCap,
    ct.Thuong,
    ct.KhauTru,
    ct.SoNgayCong,
    tt.TongLuong,
    tt.LuongThucNhan
FROM HOADONLUONG h
INNER JOIN CHITIETLUONG ct
    ON h.MaHD = ct.MaHD
INNER JOIN TINHTOANLUONG tt
    ON ct.MaCTLuong = tt.MaCTLuong
INNER JOIN NHANVIEN nv
    ON ct.MaNV = nv.MaNV
INNER JOIN CHUCVU cv
    ON nv.MaCV = cv.MaCV
WHERE
    (h.Nam * 100 + h.KyLuong) >= @TuKy
    AND (h.Nam * 100 + h.KyLuong) <= @DenKy
";

                    if (cboChucVu.Text != "-- Tất cả --")
                    {
                        sql += " AND cv.TenCV = @ChucVu";
                    }

                    sql += " ORDER BY h.Nam, h.KyLuong, nv.MaNV";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int tuThang = int.Parse(cboTuThang.Text.Split('/')[0]);
                    int tuNam = int.Parse(cboTuThang.Text.Split('/')[1]);
                    int denThang = int.Parse(cboDenThang.Text.Split('/')[0]);
                    int denNam = int.Parse(cboDenThang.Text.Split('/')[1]);

                    int tuKy = tuNam * 100 + tuThang;
                    int denKy = denNam * 100 + denThang;

                    if (tuKy > denKy)
                    {
                        MessageBox.Show(
                            "Khoảng thời gian không hợp lệ. Từ tháng phải nhỏ hơn hoặc bằng Đến tháng.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    cmd.Parameters.AddWithValue("@TuKy", tuKy);
                    cmd.Parameters.AddWithValue("@DenKy", denKy);

                    if (cboChucVu.Text != "-- Tất cả --")
                    {
                        cmd.Parameters.AddWithValue("@ChucVu", cboChucVu.Text);
                    }

                    SqlDataReader rd = cmd.ExecuteReader();

                    int stt = 1;
                    decimal tongQuyLuong = 0;

                    while (rd.Read())
                    {
                        decimal phuCap = Convert.ToDecimal(rd["PhuCap"]);
                        decimal khauTru = Convert.ToDecimal(rd["KhauTru"]);
                        decimal tongLuong = Convert.ToDecimal(rd["TongLuong"]);
                        decimal luongThucNhan = Convert.ToDecimal(rd["LuongThucNhan"]);

                        tongQuyLuong += luongThucNhan;

                        dgvLuong.Rows.Add(
                            stt,
                            rd["MaNV"].ToString(),
                            rd["HoTen"].ToString(),
                            Convert.ToInt32(rd["KyLuong"]).ToString("00") + "/" + rd["Nam"].ToString(),
                            rd["TenCV"].ToString(),
                            tongLuong.ToString("N0"),
                            phuCap.ToString("N0"),
                            khauTru.ToString("N0"),
                            luongThucNhan.ToString("N0")
                        );

                        stt++;
                    }

                    rd.Close();

                    decimal luongTB = 0;

                    if (stt > 1)
                    {
                        luongTB = tongQuyLuong / (stt - 1);
                    }

                    CapNhatTongHop(
                        stt - 1,
                        tongQuyLuong,
                        luongTB
                    );

                    if (stt == 1)
                    {
                        MessageBox.Show(
                            "Không có dữ liệu thống kê. Bạn cần tính lương và lưu kết quả trước.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu báo cáo:\n" + ex.Message, "Lỗi");
            }
        }

        private void CapNhatTongHop(
            int tongNV,
            decimal tongLuong,
            decimal luongTB)
        {
            pnlTongNV.Controls[1].Text =
                tongNV.ToString();

            pnlTongLuong.Controls[1].Text =
                tongLuong.ToString("N0");

            pnlLuongTB.Controls[1].Text =
                luongTB.ToString("N0");
        }

        private void LoadChucVu()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        "SELECT MaCV, TenCV FROM CHUCVU";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    DataRow row = dt.NewRow();

                    row["MaCV"] = "";

                    row["TenCV"] = "-- Tất cả --";

                    dt.Rows.InsertAt(row, 0);

                    cboChucVu.DataSource = dt;

                    cboChucVu.DisplayMember = "TenCV";

                    cboChucVu.ValueMember = "MaCV";

                    cboChucVu.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        Label ThemLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11)
            };

            parent.Controls.Add(lbl);

            return lbl;
        }

        ComboBox TaoComboBox(int x, int y, int w)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 35),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        Button TaoButton(
            string text,
            int x,
            int y,
            int w,
            int h,
            Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
        }

        Panel TaoPanelTongHop(
            string title,
            string value,
            string unit,
            int x,
            int y,
            Color backColor,
            Color valueColor)
        {
            Panel pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(240, 95),
                BackColor = backColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(240, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 5)
            };

            pnl.Controls.Add(lblTitle);

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = valueColor,
                AutoSize = false,
                Size = new Size(240, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 35)
            };

            pnl.Controls.Add(lblValue);

            Label lblUnit = new Label
            {
                Text = unit,
                Font = new Font("Segoe UI", 11),
                AutoSize = false,
                Size = new Size(240, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 65)
            };

            pnl.Controls.Add(lblUnit);

            return pnl;
        }

        private void BtnInBaoCao_Click(object sender, EventArgs e)
        {
            pd.PrintPage -= Pd_PrintPage;

            pd.PrintPage += Pd_PrintPage;

            preview.Document = pd;

            preview.Width = 1200;

            preview.Height = 800;

            preview.ShowDialog();

        }

        // =====================================
        // NỘI DUNG IN
        // =====================================

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont =
            new Font("Arial", 18, FontStyle.Bold);

            Font normalFont =
                new Font("Arial", 10);

            Font boldFont =
                new Font("Arial", 10, FontStyle.Bold);

            int y = 50;

            // =========================
            // TITLE
            // =========================

            e.Graphics.DrawString(
                "BÁO CÁO THỐNG KÊ LƯƠNG NHÂN VIÊN",
                titleFont,
                Brushes.Black,
                220,
                y
            );

            y += 50;

            e.Graphics.DrawString(
                "Từ tháng: " + cboTuThang.Text,
                normalFont,
                Brushes.Black,
                50,
                y
            );

            e.Graphics.DrawString(
                "Đến tháng: " + cboDenThang.Text,
                normalFont,
                Brushes.Black,
                250,
                y
            );

            e.Graphics.DrawString(
                "Chức vụ: " + cboChucVu.Text,
                normalFont,
                Brushes.Black,
                500,
                y
            );

            y += 40;

            // =========================
            // HEADER TABLE
            // =========================

            e.Graphics.DrawRectangle(
                Pens.Black,
                40,
                y,
                760,
                30
            );

            e.Graphics.DrawString(
                "STT",
                boldFont,
                Brushes.Black,
                50,
                y + 7
            );

            e.Graphics.DrawString(
                "Mã NV",
                boldFont,
                Brushes.Black,
                90,
                y + 7
            );

            e.Graphics.DrawString(
                "Họ tên",
                boldFont,
                Brushes.Black,
                170,
                y + 7
            );

            e.Graphics.DrawString(
                "Chức vụ",
                boldFont,
                Brushes.Black,
                320,
                y + 7
            );

            e.Graphics.DrawString(
                "Tổng lương",
                boldFont,
                Brushes.Black,
                450,
                y + 7
            );

            e.Graphics.DrawString(
                "Phụ cấp",
                boldFont,
                Brushes.Black,
                570,
                y + 7
            );

            e.Graphics.DrawString(
                "Thực nhận",
                boldFont,
                Brushes.Black,
                680,
                y + 7
            );

            y += 35;

            decimal tongLuong = 0;

            int stt = 1;

            // =========================
            // DATA
            // =========================

            foreach (DataGridViewRow row in dgvLuong.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["MANV"].Value == null)
                    continue;

                e.Graphics.DrawRectangle(
                    Pens.Gray,
                    40,
                    y,
                    760,
                    28
                );

                e.Graphics.DrawString(
                    stt.ToString(),
                    normalFont,
                    Brushes.Black,
                    50,
                    y + 5
                );

                e.Graphics.DrawString(
                    row.Cells["MANV"].Value.ToString(),
                    normalFont,
                    Brushes.Black,
                    90,
                    y + 5
                );

                e.Graphics.DrawString(
                    row.Cells["HOTEN"].Value.ToString(),
                    normalFont,
                    Brushes.Black,
                    170,
                    y + 5
                );

                e.Graphics.DrawString(
                    row.Cells["CHUCVU"].Value.ToString(),
                    normalFont,
                    Brushes.Black,
                    320,
                    y + 5
                );

                e.Graphics.DrawString(
                    row.Cells["TONGLUONG"].Value.ToString(),
                    normalFont,
                    Brushes.Black,
                    450,
                    y + 5
                );

                e.Graphics.DrawString(
                    row.Cells["PHUCAP"].Value.ToString(),
                    normalFont,
                    Brushes.Black,
                    570,
                    y + 5
                );

                e.Graphics.DrawString(
                    row.Cells["THUCNHAN"].Value.ToString(),
                    normalFont,
                    Brushes.Black,
                    680,
                    y + 5
                );

                decimal luong =
                    decimal.Parse(
                        row.Cells["THUCNHAN"]
                        .Value.ToString()
                        .Replace(",", "")
                    );

                tongLuong += luong;

                stt++;

                y += 30;
            }

            // =========================
            // TỔNG HỢP
            // =========================

            y += 20;

            e.Graphics.DrawString(
                "Tổng số nhân viên: " + (stt - 1),
                boldFont,
                Brushes.Black,
                50,
                y
            );

            y += 25;

            e.Graphics.DrawString(
                "Tổng quỹ lương: "
                + tongLuong.ToString("N0")
                + " VND",
                boldFont,
                Brushes.Black,
                50,
                y
            );

            y += 25;

            decimal luongTB = 0;

            if (stt > 1)
            {
                luongTB = tongLuong / (stt - 1);
            }

            e.Graphics.DrawString(
                "Lương trung bình: "
                + luongTB.ToString("N0")
                + " VND",
                boldFont,
                Brushes.Black,
                50,
                y
            );

            y += 50;

            e.Graphics.DrawString(
                "Ngày in: "
                + DateTime.Now.ToString("dd/MM/yyyy"),
                normalFont,
                Brushes.Black,
                600,
                y
            );
        }


        private void BtnExcel_Click(object sender, EventArgs e)
        {
            if (dgvLuong.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có dữ liệu để xuất Excel!",
                    "Thông báo"
                );

                return;
            }

            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",

                FileName = "BaoCaoThongKeLuongNhanVien.csv"
            };

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (
                    StreamWriter sw =
                    new StreamWriter(
                        save.FileName,
                        false,
                        Encoding.UTF8
                    )
                )
                {
                    sw.WriteLine(
                        "STT,Mã NV,Họ tên,Tháng lương,Chức vụ,Tổng lương,Phụ cấp,Khấu trừ,Lương thực nhận"
                    );

                    foreach (DataGridViewRow row in dgvLuong.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            sw.WriteLine(
                                $"\"{row.Cells["STT"].Value}\"," +
                                $"\"{row.Cells["MANV"].Value}\"," +
                                $"\"{row.Cells["HOTEN"].Value}\"," +
                                $"\"{row.Cells["THANG"].Value}\"," +
                                $"\"{row.Cells["CHUCVU"].Value}\"," +
                                $"\"{row.Cells["TONGLUONG"].Value}\"," +
                                $"\"{row.Cells["PHUCAP"].Value}\"," +
                                $"\"{row.Cells["KHAUTRU"].Value}\"," +
                                $"\"{row.Cells["THUCNHAN"].Value}\""
                            );
                        }
                    }
                }

                MessageBox.Show(
                    "Xuất Excel thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        void CanGiuaPanel()
        {
            khungNoiDung.Location = new Point(
                (ClientSize.Width - khungNoiDung.Width) / 2,
                75
            );
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (khungNoiDung != null)
            {
                CanGiuaPanel();
            }
        }
    }
}


