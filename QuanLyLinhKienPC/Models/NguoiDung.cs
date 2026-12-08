using System.Security.Cryptography;
using System.Text;

namespace QuanLyLinhKienPC.Models
{
    /// <summary>Người dùng phần mềm (v2 mục 2.1 và 5.2, bảng NguoiDung).</summary>
    public class NguoiDung
    {
        public const string QuanLy = "Quản lý";
        public const string NhanVien = "Nhân viên";

        public string MaND { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; set; }
        public string Salt { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool DangHoatDong { get; set; } = true;

        public bool LaQuanLy => VaiTro == QuanLy;

        /// <summary>Băm mật khẩu SHA-256 kèm salt (v2 mục 2.1), trả về chuỗi hex 64 ký tự.</summary>
        public static string BamMatKhau(string matKhau, string salt)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + matKhau));
            return Convert.ToHexString(bytes);
        }

        public static string TaoSalt() => Convert.ToHexString(RandomNumberGenerator.GetBytes(16));

        public void DatMatKhau(string matKhau)
        {
            Salt = TaoSalt();
            MatKhauHash = BamMatKhau(matKhau, Salt);
        }

        public bool KiemTraMatKhau(string matKhau) => BamMatKhau(matKhau, Salt) == MatKhauHash;
    }
}
