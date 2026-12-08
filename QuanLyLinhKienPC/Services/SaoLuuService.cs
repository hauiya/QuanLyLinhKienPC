using System.IO;
using System.IO.Compression;
using System.Text.Encodings.Web;
using System.Text.Json;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Services
{
    /// <summary>Thông tin cửa hàng + thông số tính toán (lớp tĩnh DuLieuMau.CaiDat) dạng lưu được ra JSON.</summary>
    public class CaiDatSaoLuu
    {
        public string TenCuaHang { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string Logo { get; set; }
        public decimal ThueVAT { get; set; }
        public decimal TyLeCaoCap { get; set; }
        public decimal HeSoDuPhongNguon { get; set; }
    }

    /// <summary>Toàn bộ dữ liệu nghiệp vụ trong một file sao lưu.</summary>
    public class BanSaoLuu
    {
        public int PhienBan { get; set; } = 1;
        public DateTime ThoiGian { get; set; }
        public string NguoiSaoLuu { get; set; }
        public List<LinhKien> LinhKien { get; set; } = new();
        public List<LichSuGia> LichSuGia { get; set; } = new();
        public List<BaoGia> BaoGia { get; set; } = new();
        public List<HoSoNhuCau> HoSo { get; set; } = new();
        public List<PhanMem> PhanMem { get; set; } = new();
        public List<NguoiDung> NguoiDung { get; set; } = new();
        public List<string> NhaPhanPhoi { get; set; } = new();
        public List<LanNhapFile> LanNhapFile { get; set; } = new();
        public CaiDatSaoLuu CaiDat { get; set; } = new();

        public int SoBanGhi => LinhKien.Count + LichSuGia.Count + BaoGia.Count + HoSo.Count + PhanMem.Count
                               + NguoiDung.Count + NhaPhanPhoi.Count + LanNhapFile.Count;
    }

    /// <summary>
    /// Sao lưu / khôi phục ra file .zip (cách của PCManagement): trong zip có data.json (mọi bảng dạng JSON)
    /// và thư mục Images. Không dùng BACKUP DATABASE … .bak vì tài khoản dịch vụ SQL Server thường không ghi được
    /// vào thư mục người dùng (lỗi OS 5) và file .bak không chuyển được giữa LocalDB / Express / bản đầy đủ.
    /// (giả định) Bản demo lưu dữ liệu trong bộ nhớ nên sao lưu các danh sách của DuLieuMau.
    /// TODO khi nối CSDL: đọc/ghi các bảng bằng EF Core trong một transaction.
    /// </summary>
    public static class SaoLuuService
    {
        private const string TenFileDuLieu = "data.json";
        private const string ThuMucAnh = "Images";

        private static readonly JsonSerializerOptions Json = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // giữ nguyên chữ tiếng Việt trong file cho dễ đọc
        };

        /// <summary>Thư mục tự sao lưu trước khi khôi phục: %AppData%\QuanLyLinhKienPC\SaoLuuTuDong.</summary>
        public static string ThuMucTuDong => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QuanLyLinhKienPC", "SaoLuuTuDong");

        public static string TenFileGoiY() => $"QuanLyLinhKienPC_SaoLuu_{DateTime.Now:yyyyMMdd_HHmm}.zip";

        /// <summary>Ghi toàn bộ dữ liệu ra file zip. Trả về số bản ghi và số ảnh đã lưu.</summary>
        public static (int SoBanGhi, int SoAnh) SaoLuu(string duongDanZip, bool ghiNhanLanSaoLuu = true)
        {
            var ban = new BanSaoLuu
            {
                ThoiGian = DateTime.Now,
                NguoiSaoLuu = DuLieuMau.NguoiDungHienTai?.TenDangNhap,
                LinhKien = DuLieuMau.LinhKien.ToList(),
                LichSuGia = DuLieuMau.LichSuGia.ToList(),
                BaoGia = DuLieuMau.BaoGia.ToList(),
                HoSo = DuLieuMau.HoSo.ToList(),
                PhanMem = DuLieuMau.PhanMem.ToList(),
                NguoiDung = DuLieuMau.NguoiDung.ToList(),
                NhaPhanPhoi = DuLieuMau.NhaPhanPhoi.ToList(),
                LanNhapFile = DuLieuMau.LanNhapFile.ToList(),
                CaiDat = new CaiDatSaoLuu
                {
                    TenCuaHang = DuLieuMau.CaiDat.TenCuaHang, DiaChi = DuLieuMau.CaiDat.DiaChi,
                    SoDienThoai = DuLieuMau.CaiDat.SoDienThoai, Logo = DuLieuMau.CaiDat.Logo,
                    ThueVAT = DuLieuMau.CaiDat.ThueVAT, TyLeCaoCap = DuLieuMau.CaiDat.TyLeCaoCap,
                    HeSoDuPhongNguon = DuLieuMau.CaiDat.HeSoDuPhongNguon
                }
            };

            // Ghi ra file tạm rồi mới đổi tên: lỗi giữa chừng không làm hỏng bản sao lưu cũ cùng tên
            string tam = duongDanZip + ".tmp";
            if (File.Exists(tam)) File.Delete(tam);
            int soAnh = 0;
            using (var zip = ZipFile.Open(tam, ZipArchiveMode.Create))
            {
                var entry = zip.CreateEntry(TenFileDuLieu);
                using (var s = entry.Open()) JsonSerializer.Serialize(s, ban, Json);

                string anh = Path.Combine(AppContext.BaseDirectory, ThuMucAnh);
                if (Directory.Exists(anh))
                    foreach (var f in Directory.GetFiles(anh))
                    {
                        zip.CreateEntryFromFile(f, $"{ThuMucAnh}/{Path.GetFileName(f)}");
                        soAnh++;
                    }
            }
            File.Move(tam, duongDanZip, overwrite: true);
            if (ghiNhanLanSaoLuu) DuLieuMau.CaiDat.LanSaoLuuCuoi = ban.ThoiGian;
            return (ban.SoBanGhi, soAnh);
        }

        /// <summary>Đọc file sao lưu và kiểm tra hợp lệ, chưa thay dữ liệu.</summary>
        public static BanSaoLuu Doc(string duongDanZip)
        {
            ZipArchive zip;
            try { zip = ZipFile.OpenRead(duongDanZip); }
            catch (InvalidDataException) { throw new InvalidDataException("File không phải file .zip hợp lệ."); }
            using var _ = zip;
            var entry = zip.GetEntry(TenFileDuLieu)
                        ?? throw new InvalidDataException($"File không phải bản sao lưu của phần mềm (thiếu {TenFileDuLieu}).");
            using var s = entry.Open();
            BanSaoLuu ban;
            try { ban = JsonSerializer.Deserialize<BanSaoLuu>(s, Json); }
            catch (JsonException) { throw new InvalidDataException("Nội dung file sao lưu bị hỏng."); }
            if (ban == null) throw new InvalidDataException("File sao lưu rỗng.");
            if (ban.LinhKien.Count == 0 || ban.NguoiDung.Count == 0)
                throw new InvalidDataException("File sao lưu không có linh kiện hoặc tài khoản nào.");
            if (!ban.NguoiDung.Any(n => n.LaQuanLy && n.DangHoatDong))
                throw new InvalidDataException("File sao lưu không có tài khoản Quản lý nào đang hoạt động, khôi phục xong sẽ không ai vào được Cài đặt.");
            return ban;
        }

        /// <summary>
        /// Thay toàn bộ dữ liệu bằng nội dung file zip. Trước đó tự sao lưu dữ liệu hiện tại vào ThuMucTuDong.
        /// Trả về đường dẫn bản tự sao lưu.
        /// </summary>
        public static string KhoiPhuc(string duongDanZip)
        {
            var ban = Doc(duongDanZip); // lỗi thì dừng ở đây, dữ liệu hiện tại chưa bị đụng tới

            Directory.CreateDirectory(ThuMucTuDong);
            string tuDong = Path.Combine(ThuMucTuDong, $"TruocKhiKhoiPhuc_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            SaoLuu(tuDong, ghiNhanLanSaoLuu: false);

            Thay(DuLieuMau.LinhKien, ban.LinhKien);
            Thay(DuLieuMau.LichSuGia, ban.LichSuGia);
            Thay(DuLieuMau.BaoGia, ban.BaoGia);
            Thay(DuLieuMau.HoSo, ban.HoSo);
            Thay(DuLieuMau.PhanMem, ban.PhanMem);
            Thay(DuLieuMau.NguoiDung, ban.NguoiDung);
            Thay(DuLieuMau.NhaPhanPhoi, ban.NhaPhanPhoi);
            Thay(DuLieuMau.LanNhapFile, ban.LanNhapFile);
            var c = ban.CaiDat ?? new CaiDatSaoLuu();
            DuLieuMau.CaiDat.TenCuaHang = c.TenCuaHang; DuLieuMau.CaiDat.DiaChi = c.DiaChi;
            DuLieuMau.CaiDat.SoDienThoai = c.SoDienThoai; DuLieuMau.CaiDat.Logo = c.Logo;
            if (c.ThueVAT >= 0) DuLieuMau.CaiDat.ThueVAT = c.ThueVAT;
            if (c.TyLeCaoCap is >= 20 and <= 30) DuLieuMau.CaiDat.TyLeCaoCap = c.TyLeCaoCap;
            if (c.HeSoDuPhongNguon > 0) DuLieuMau.CaiDat.HeSoDuPhongNguon = c.HeSoDuPhongNguon;
            DuLieuMau.CaiDat.LanSaoLuuCuoi = ban.ThoiGian;

            // Ảnh: chép đè vào thư mục Images cạnh file chạy
            using (var zip = ZipFile.OpenRead(duongDanZip))
            {
                string anh = Path.Combine(AppContext.BaseDirectory, ThuMucAnh);
                foreach (var e in zip.Entries.Where(e => e.FullName.StartsWith(ThuMucAnh + "/") && e.Name != ""))
                {
                    Directory.CreateDirectory(anh);
                    e.ExtractToFile(Path.Combine(anh, Path.GetFileName(e.Name)), overwrite: true);
                }
            }
            return tuDong;
        }

        private static void Thay<T>(List<T> dich, List<T> nguon)
        {
            dich.Clear();
            if (nguon != null) dich.AddRange(nguon);
        }
    }
}
