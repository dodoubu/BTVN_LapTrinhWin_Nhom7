namespace QuanLyDongTien
{
    public partial class Form1 : Form
    {
        private readonly List<GiaoDich> _dsGiaoDich = new();

        // Số tờ hiện có trong két của từng mệnh giá (cùng thứ tự với TienTe.MenhGia)
        private readonly int[] _tonKho = new int[TienTe.MenhGia.Length];

        private bool _dangDinhDang;     // cờ chống lặp khi tự định dạng ô Số tiền

        // Số dư = tổng tiền các giao dịch Nộp - tổng tiền các giao dịch Rút
        // (cũng chính là tổng giá trị các tờ tiền còn trong két)
        private long SoDu
        {
            get
            {
                long tong = 0;
                for (int i = 0; i < TienTe.MenhGia.Length; i++)
                    tong += (long)TienTe.MenhGia[i] * _tonKho[i];
                return tong;
            }
        }

        public Form1()
        {
            InitializeComponent();
            cboHinhThuc.SelectedIndex = 0;
            CapNhatSoDu();
        }

        // ====================== Ô SỐ TIỀN: tự định dạng 1,460,000 ======================
        private void txtSoTien_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Chỉ cho gõ chữ số (và phím điều khiển như Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtSoTien_TextChanged(object? sender, EventArgs e)
        {
            if (_dangDinhDang) return;
            _dangDinhDang = true;

            // Đếm số chữ số nằm bên trái con trỏ để đặt lại con trỏ sau khi định dạng
            int soChuSoTruocConTro = txtSoTien.Text.Take(txtSoTien.SelectionStart).Count(char.IsDigit);

            string chuSo = new string(txtSoTien.Text.Where(char.IsDigit).ToArray());
            if (chuSo.Length > 12) chuSo = chuSo.Substring(0, 12);      // tránh tràn số

            string daDinhDang = chuSo.Length == 0 ? "" : TienTe.Format(long.Parse(chuSo));
            txtSoTien.Text = daDinhDang;

            int viTri = 0, dem = 0;
            while (viTri < daDinhDang.Length && dem < soChuSoTruocConTro)
            {
                if (char.IsDigit(daDinhDang[viTri])) dem++;
                viTri++;
            }
            txtSoTien.SelectionStart = viTri;

            _dangDinhDang = false;
        }

        // ====================== NÚT THÊM ======================
        private void btnThem_Click(object? sender, EventArgs e)
        {
            string ma = txtMaGD.Text.Trim();
            string chuoiTien = txtSoTien.Text.Replace(",", "").Trim();

            // --- Kiểm tra dữ liệu nhập ---
            if (ma == "") { BaoLoi("Mã giao dịch không được để trống.", txtMaGD); return; }
            if (chuoiTien == "") { BaoLoi("Số tiền không được để trống.", txtSoTien); return; }

            long soTien = long.Parse(chuoiTien);
            if (soTien <= 0) { BaoLoi("Số tiền phải lớn hơn 0.", txtSoTien); return; }
            if (soTien % 1000 != 0) { BaoLoi("Số tiền phải là bội số của 1,000.", txtSoTien); return; }

            if (_dsGiaoDich.Any(g => string.Equals(g.MaGD, ma, StringComparison.OrdinalIgnoreCase)))
            {
                BaoLoi("Mã giao dịch đã tồn tại.", txtMaGD);
                return;
            }

            bool laNop = cboHinhThuc.SelectedIndex == 0;
            int[] soTo;

            if (laNop)
            {
                // NỘP TIỀN: mở bảng kê để người dùng nhập số tờ từng mệnh giá
                using var f = new FormBangKe(FormBangKe.ChucNang.Nop, soTien);
                if (f.ShowDialog(this) != DialogResult.OK) return;
                soTo = f.SoTo;
            }
            else
            {
                // RÚT TIỀN: kiểm tra số dư, rồi tìm cách rút từ các tờ đang có
                if (soTien > SoDu)
                {
                    MessageBox.Show($"Không đủ tiền. Số dư hiện tại là {TienTe.Format(SoDu)}.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int[]? cach = TimCachRut(soTien);
                if (cach == null)
                {
                    MessageBox.Show("Đủ tiền nhưng số lượng tờ và mệnh giá hiện có " +
                                    "không đáp ứng được số tiền cần rút.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var f = new FormBangKe(FormBangKe.ChucNang.Rut, soTien, cach);
                if (f.ShowDialog(this) != DialogResult.OK) return;
                soTo = f.SoTo;
            }

            // --- Lưu giao dịch: cập nhật két và danh sách ---
            for (int i = 0; i < soTo.Length; i++)
                _tonKho[i] += laNop ? soTo[i] : -soTo[i];

            var gd = new GiaoDich
            {
                STT = _dsGiaoDich.Count + 1,
                MaGD = ma,
                LaNop = laNop,
                SoTien = soTien,
                GhiChu = txtGhiChu.Text.Trim(),
                SoTo = soTo
            };
            _dsGiaoDich.Add(gd);

            int dong = dgvGiaoDich.Rows.Add(gd.STT, gd.MaGD, laNop ? "Nộp tiền" : "Rút tiền",
                                            TienTe.Format(gd.SoTien));
            dgvGiaoDich.CurrentCell = dgvGiaoDich.Rows[dong].Cells[0];

            CapNhatSoDu();

            txtMaGD.Clear();
            txtSoTien.Clear();
            txtGhiChu.Clear();
            txtMaGD.Focus();

            MessageBox.Show("Thêm giao dịch thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BaoLoi(string noiDung, Control oCanNhap)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oCanNhap.Focus();
        }

        private void CapNhatSoDu() => txtSoDu.Text = TienTe.Format(SoDu);

        // ====================== MENU THỐNG KÊ (F1) ======================
        private void mnuBangKe_Click(object? sender, EventArgs e)
        {
            using var f = new FormBangKe(FormBangKe.ChucNang.ThongKe, SoDu, _tonKho);
            f.ShowDialog(this);
        }

        // ====================== TÌM CÁCH RÚT TIỀN ======================
        // Tìm số tờ cần lấy từ mỗi mệnh giá sao cho đúng bằng số tiền rút,
        // ưu tiên tờ mệnh giá lớn trước. Trả về null nếu không có cách nào.
        private int[]? TimCachRut(long soTien)
        {
            int n = TienTe.MenhGia.Length;

            // tongConLai[i] = tổng giá trị các tờ từ mệnh giá thứ i trở xuống
            var tongConLai = new long[n + 1];
            for (int i = n - 1; i >= 0; i--)
                tongConLai[i] = tongConLai[i + 1] + (long)TienTe.MenhGia[i] * _tonKho[i];

            var chon = new int[n];
            var daThatBai = new HashSet<(int, long)>();
            return DuyetRut(0, soTien, chon, tongConLai, daThatBai) ? chon : null;
        }

        private bool DuyetRut(int i, long conLai, int[] chon, long[] tongConLai,
                              HashSet<(int, long)> daThatBai)
        {
            if (conLai == 0)
            {
                for (int k = i; k < chon.Length; k++) chon[k] = 0;
                return true;
            }
            if (i == chon.Length || conLai > tongConLai[i] || daThatBai.Contains((i, conLai)))
                return false;

            int menhGia = TienTe.MenhGia[i];
            long toiDa = Math.Min(_tonKho[i], conLai / menhGia);

            for (long c = toiDa; c >= 0; c--)
            {
                chon[i] = (int)c;
                if (DuyetRut(i + 1, conLai - c * menhGia, chon, tongConLai, daThatBai))
                    return true;
            }

            daThatBai.Add((i, conLai));     // nhớ trạng thái này đã thử và thất bại
            return false;
        }
    }
}
