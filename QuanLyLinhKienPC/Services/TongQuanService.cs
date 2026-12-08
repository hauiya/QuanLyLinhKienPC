using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Services
{
    /// <summary>Một việc cần chú ý trên màn Tổng quan. Trang = khóa trang cần mở khi bấm (xem MainWindow.HienTrang).</summary>
    public class ViecCanChuY
    {
        /// <summary>"Loi" (đỏ), "CanhBao" (vàng), "ThongTin" (xanh).</summary>
        public string MucDo { get; set; }
        public string NoiDung { get; set; }
        public string Trang { get; set; }
        public string TenNut { get; set; }
    }

    /// <summary>Số liệu cho màn Tổng quan (DashboardDto của PCManagement).</summary>
    public class SoLieuTongQuan
    {
        public int SoLinhKien { get; set; }
        public int SoLinhKienHetHang { get; set; }
        public List<string> LinhKienHetHang { get; set; } = new();
        public int SoLinhKienChoBoSung { get; set; }
        public int SoBaoGiaTuanNay { get; set; }
        public decimal DoanhSoChotThangNay { get; set; }
        public int SoBaoGiaChotThangNay { get; set; }
        public int SoBaoGiaChoPhanHoi { get; set; }
        public int SoHoSoNhuCau { get; set; }
        public int SoLanDoiGia7Ngay { get; set; }
        public DateTime? LanSaoLuuCuoi { get; set; }
        public List<BaoGia> BaoGiaGanDay { get; set; } = new();
        public List<ViecCanChuY> ViecCanChuY { get; set; } = new();
    }

    /// <summary>
    /// Tính số liệu Tổng quan từ dữ liệu trong bộ nhớ (DashboardService của PCManagement).
    /// TODO khi nối CSDL: thay các truy vấn LINQ trên danh sách bằng truy vấn EF Core (CountAsync, SumAsync...).
    /// </summary>
    public static class TongQuanService
    {
        /// <summary>(giả định) Báo giá "Đã gửi" quá số ngày này mà chưa chốt thì nhắc gọi lại khách.
        /// PCManagement nhắc theo "Hiệu lực đến"; bản này đã bỏ ngày hiệu lực (thay bằng "Bảo hành đến") nên tính theo ngày báo giá.</summary>
        public const int SoNgayNhacGoiLai = 3;

        public static SoLieuTongQuan Tinh(NguoiDung nd)
        {
            var homNay = DateTime.Today;
            var dauTuan = homNay.AddDays(-(((int)homNay.DayOfWeek + 6) % 7)); // thứ Hai
            var dauThang = new DateTime(homNay.Year, homNay.Month, 1);
            bool laQuanLy = nd?.LaQuanLy == true;

            var hetHang = DuLieuMau.LinhKien.Where(l => !l.DaAn && l.SoLuongTon <= 0).OrderBy(l => l.TenLK).ToList();
            var chot = DuLieuMau.BaoGia.Where(b => b.TrangThai == BaoGia.KhachChot && b.NgayBaoGia >= dauThang).ToList();
            var sl = new SoLieuTongQuan
            {
                SoLinhKien = DuLieuMau.LinhKien.Count(l => !l.DaAn),
                SoLinhKienHetHang = hetHang.Count,
                LinhKienHetHang = hetHang.Take(5).Select(l => l.TenLK).ToList(),
                // Linh kiện mới nhập từ file: đang ẩn, chưa có nhóm (xem NhapDuLieuView, bước 5)
                SoLinhKienChoBoSung = DuLieuMau.LinhKien.Count(l => l.DaAn && string.IsNullOrEmpty(l.MaNhom)),
                SoBaoGiaTuanNay = DuLieuMau.BaoGia.Count(b => b.NgayBaoGia >= dauTuan),
                DoanhSoChotThangNay = chot.Sum(b => b.TongTien),
                SoBaoGiaChotThangNay = chot.Count,
                SoBaoGiaChoPhanHoi = DuLieuMau.BaoGia.Count(b => b.TrangThai == BaoGia.DaGui && b.NgayBaoGia <= homNay.AddDays(-SoNgayNhacGoiLai)),
                SoHoSoNhuCau = DuLieuMau.HoSo.Count,
                SoLanDoiGia7Ngay = DuLieuMau.LichSuGia.Count(l => l.NgayThayDoi >= homNay.AddDays(-7)),
                LanSaoLuuCuoi = DuLieuMau.CaiDat.LanSaoLuuCuoi,
                BaoGiaGanDay = DuLieuMau.BaoGia.OrderByDescending(b => b.NgayBaoGia).ThenByDescending(b => b.SoBaoGia).Take(5).ToList(),
            };

            // ---- Việc cần chú ý (đỏ trước, rồi vàng, rồi thông tin)
            var viec = sl.ViecCanChuY;
            if (nd != null && nd.KiemTraMatKhau(DuLieuMau.MatKhauMacDinh))
                viec.Add(new ViecCanChuY { MucDo = "Loi", NoiDung = "Tài khoản đang dùng mật khẩu mặc định – hãy đổi mật khẩu.", Trang = "DoiMatKhau", TenNut = "Đổi mật khẩu" });
            if (laQuanLy)
            {
                if (sl.LanSaoLuuCuoi == null)
                    viec.Add(new ViecCanChuY { MucDo = "CanhBao", NoiDung = "Chưa sao lưu dữ liệu lần nào.", Trang = "CaiDat", TenNut = "Sao lưu" });
                else if ((DateTime.Now - sl.LanSaoLuuCuoi.Value).TotalDays > 7)
                    viec.Add(new ViecCanChuY { MucDo = "CanhBao", NoiDung = $"Đã {(int)(DateTime.Now - sl.LanSaoLuuCuoi.Value).TotalDays} ngày chưa sao lưu dữ liệu.", Trang = "CaiDat", TenNut = "Sao lưu" });
                if (sl.SoLinhKienChoBoSung > 0)
                    viec.Add(new ViecCanChuY { MucDo = "CanhBao", NoiDung = $"{sl.SoLinhKienChoBoSung} linh kiện mới nhập từ file đang ẩn, chờ bổ sung nhóm và thông số.", Trang = "DanhMuc", TenNut = "Mở Danh mục" });
            }
            if (sl.SoBaoGiaChoPhanHoi > 0)
                viec.Add(new ViecCanChuY { MucDo = "CanhBao", NoiDung = $"{sl.SoBaoGiaChoPhanHoi} báo giá đã gửi khách hơn {SoNgayNhacGoiLai} ngày chưa chốt – nên liên hệ lại khách.", Trang = "BaoGia", TenNut = "Xem báo giá" });
            if (sl.SoLinhKienHetHang > 0)
                viec.Add(new ViecCanChuY { MucDo = "ThongTin", NoiDung = $"{sl.SoLinhKienHetHang} linh kiện hết hàng: {string.Join(", ", sl.LinhKienHetHang)}{(sl.SoLinhKienHetHang > 5 ? "…" : "")}", Trang = "DanhMuc", TenNut = "Mở Danh mục" });
            return sl;
        }
    }
}
