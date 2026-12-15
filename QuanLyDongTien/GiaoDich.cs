using System.Globalization;

namespace QuanLyDongTien
{
    /// <summary>Các mệnh giá tiền (từ lớn đến nhỏ) và hàm định dạng số tiền 1,460,000.</summary>
    public static class TienTe
    {
        public static readonly int[] MenhGia =
            { 500000, 200000, 100000, 50000, 20000, 10000, 5000, 2000, 1000 };

        public static string Format(long soTien) =>
            soTien.ToString("N0", CultureInfo.InvariantCulture);
    }

    /// <summary>Một giao dịch nộp hoặc rút tiền.</summary>
    public class GiaoDich
    {
        public int STT { get; set; }
        public string MaGD { get; set; } = "";
        public bool LaNop { get; set; }
        public long SoTien { get; set; }
        public string GhiChu { get; set; } = "";

        // Số tờ của từng mệnh giá (cùng thứ tự với TienTe.MenhGia)
        public int[] SoTo { get; set; } = new int[TienTe.MenhGia.Length];
    }
}
