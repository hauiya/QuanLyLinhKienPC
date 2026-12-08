namespace QuanLyLinhKienPC.Models
{
    /// <summary>Mức độ của kết quả kiểm tra tương thích (v2 mục 3.5).</summary>
    public enum MucDo { Loi, CanhBao }

    /// <summary>Kết quả của một quy tắc tương thích: mức độ, mã quy tắc (R1..R9) và lý do.</summary>
    public class KetQuaKiemTra
    {
        public MucDo MucDo { get; set; }
        public string MaQuyTac { get; set; }
        public string LyDo { get; set; }
        public override string ToString() => $"[{MaQuyTac}] {(MucDo == MucDo.Loi ? "Lỗi" : "Cảnh báo")}: {LyDo}";
    }

    /// <summary>
    /// Một cấu hình máy (tạm thời, không lưu CSDL): mỗi nhóm linh kiện chọn tối đa một món.
    /// Mức: Tối thiểu / Khuyến nghị / Cao cấp / Tự ghép.
    /// </summary>
    public class CauHinh
    {
        /// <summary>Thứ tự nhóm tham gia cấu hình (8 nhóm có kiểm tra tương thích, v2 mục 2.2).</summary>
        public static readonly string[] CacNhom = { "CPU", "MAIN", "RAM", "VGA", "SSD", "PSU", "CASE", "TAN" };

        public string Muc { get; set; }
        public decimal NganSach { get; set; }
        public Dictionary<string, LinhKien> LinhKien { get; } = new();

        public LinhKien Lay(string maNhom) => LinhKien.TryGetValue(maNhom, out var lk) ? lk : null;
        public decimal TongTien => LinhKien.Values.Where(x => x != null).Sum(x => x.GiaBan);
        public bool Trong => LinhKien.Values.All(x => x == null);
    }

    /// <summary>Một dòng hiển thị trên bảng cấu hình ở màn hình Tư vấn.</summary>
    public class DongCauHinh
    {
        public string MaNhom { get; set; }
        public string TenNhom { get; set; }
        public LinhKien LinhKien { get; set; }
        public string TenLK => LinhKien?.TenLK ?? "(chưa chọn)";
        public decimal? Gia => LinhKien?.GiaBan;
        /// <summary>true khi linh kiện khác với mức Khuyến nghị → tô màu (v2 mục 3.3).</summary>
        public bool KhacMucKhac { get; set; }
    }
}
