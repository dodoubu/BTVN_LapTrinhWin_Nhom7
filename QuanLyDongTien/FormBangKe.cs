namespace QuanLyDongTien
{
    public partial class FormBangKe : Form
    {
        // Dialog dùng cho 3 trường hợp
        public enum ChucNang
        {
            Nop,        // người dùng tự nhập số tờ, nút Lưu bật khi tổng cộng = tổng số tiền
            Rut,        // số tờ đã được tính sẵn, không cho sửa, nút Lưu luôn bật
            ThongKe     // chỉ xem số tờ đang có trong két, nút Lưu bị mờ
        }

        private readonly ChucNang _chucNang;
        private readonly long _tongTien;

        // Kết quả: số tờ của từng mệnh giá (cùng thứ tự với TienTe.MenhGia)
        public int[] SoTo { get; private set; } = new int[TienTe.MenhGia.Length];

        public FormBangKe(ChucNang chucNang, long tongTien, int[]? soToCoSan = null)
        {
            InitializeComponent();
            _chucNang = chucNang;
            _tongTien = tongTien;

            Text = chucNang == ChucNang.ThongKe ? "Thống kê các loại tiền" : "Bảng kê các loại tiền";
            txtTongSoTien.Text = TienTe.Format(tongTien);

            for (int i = 0; i < TienTe.MenhGia.Length; i++)
            {
                int menhGia = TienTe.MenhGia[i];
                int soTo = soToCoSan?[i] ?? 0;

                // Nộp: chỉ hiện các mệnh giá nhỏ hơn hoặc bằng số tiền (300,000 thì không hiện 500,000)
                // Rút: chỉ hiện các mệnh giá có tờ được lấy ra
                // Thống kê: hiện tất cả mệnh giá
                bool hien = chucNang switch
                {
                    ChucNang.Nop => menhGia <= tongTien,
                    ChucNang.Rut => soTo > 0,
                    _ => true
                };
                if (!hien) continue;

                int dong = dgvBangKe.Rows.Add($"{TienTe.Format(menhGia)} VND", soTo, "0");
                dgvBangKe.Rows[dong].Tag = i;       // nhớ dòng này ứng với mệnh giá thứ mấy
            }

            // Chỉ khi Nộp tiền mới cho sửa cột Số tờ
            dgvBangKe.ReadOnly = chucNang != ChucNang.Nop;
            CapNhatTong();
        }

        // ====================== TÍNH THÀNH TIỀN VÀ TỔNG CỘNG ======================
        private static int LaySoTo(DataGridViewRow dong, int chiSoCot)
        {
            return int.TryParse(Convert.ToString(dong.Cells[chiSoCot].Value), out int n) && n >= 0 ? n : 0;
        }

        private void CapNhatTong()
        {
            long tong = 0;

            foreach (DataGridViewRow dong in dgvBangKe.Rows)
            {
                int viTri = (int)dong.Tag!;
                long thanhTien = (long)TienTe.MenhGia[viTri] * LaySoTo(dong, colSoTo.Index);
                dong.Cells[colThanhTien.Index].Value = TienTe.Format(thanhTien);
                tong += thanhTien;
            }

            txtTongCong.Text = TienTe.Format(tong);

            // Vượt quá: đỏ - chưa đủ: xanh - vừa đủ: đen
            txtTongCong.ForeColor = tong > _tongTien ? Color.Red
                                  : tong < _tongTien ? Color.Green
                                  : Color.Black;

            // Chỉ bật nút Lưu khi vừa đủ số tiền (và không phải chế độ thống kê)
            btnLuu.Enabled = _chucNang != ChucNang.ThongKe && tong == _tongTien;
        }

        // ====================== SỰ KIỆN LƯỚI ======================
        // Không cho nhập số tờ sai (chữ, số âm)
        private void dgvBangKe_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != colSoTo.Index) return;

            string giaTri = (e.FormattedValue?.ToString() ?? "").Trim();
            if (giaTri == "") return;       // để trống sẽ được coi là 0

            if (!int.TryParse(giaTri, out int n) || n < 0)
            {
                MessageBox.Show("Số tờ phải là số nguyên không âm.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // Nhập xong một ô: tính lại thành tiền và tổng cộng
        private void dgvBangKe_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != colSoTo.Index) return;

            var o = dgvBangKe.Rows[e.RowIndex].Cells[colSoTo.Index];
            if (!int.TryParse(Convert.ToString(o.Value), out int n) || n < 0)
                o.Value = 0;

            CapNhatTong();
        }

        private void dgvBangKe_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        // ====================== NÚT LƯU / CẬP NHẬT ======================
        private void btnLuu_Click(object? sender, EventArgs e)
        {
            var ketQua = new int[TienTe.MenhGia.Length];
            foreach (DataGridViewRow dong in dgvBangKe.Rows)
                ketQua[(int)dong.Tag!] = LaySoTo(dong, colSoTo.Index);

            SoTo = ketQua;
            DialogResult = DialogResult.OK;     // tự đóng form, form chính nhận OK
        }
    }
}
