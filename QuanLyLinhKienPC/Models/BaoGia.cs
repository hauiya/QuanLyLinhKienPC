namespace QuanLyLinhKienPC.Models
{
    /// <summary>Khách hàng (v2 mục 5.2, bảng KhachHang).</summary>
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
    }

    /// <summary>Báo giá (v2 mục 2.5 và 5.2, bảng BaoGia).</summary>
    public class BaoGia
    {
        public const string Nhap = "Nháp";
        public const string DaGui = "Đã gửi";
        public const string KhachChot = "Khách chốt";
        public const string HetHan = "Hết hạn";
        public static readonly string[] CacTrangThai = { Nhap, DaGui, KhachChot, HetHan };

        public string MaBG { get; set; }
        /// <summary>Tự sinh theo mẫu BG-yyyyMMdd-xxx.</summary>
        public string SoBaoGia { get; set; }
        public KhachHang KhachHang { get; set; } = new();
        public string MaND { get; set; }
        public string MaHoSo { get; set; }
        public string MucCauHinh { get; set; }
        public DateTime NgayBaoGia { get; set; } = DateTime.Today;
        /// <summary>
        /// "Bảo hành đến" do nhân viên tự nhập, để trống được (theo yêu cầu nhóm ngày 08/12).
        /// v2 mục 2.5 ghi "hiệu lực đến ngày (mặc định 7 ngày)"; trường này thay cho nó.
        /// </summary>
        public DateTime? BaoHanhDen { get; set; }
        /// <summary>Số tiền chiết khấu đã quy đổi ra VNĐ.</summary>
        public decimal ChietKhau { get; set; }
        public decimal ThueVAT { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = Nhap;
        public string GhiChu { get; set; }
        public List<ChiTietBaoGia> ChiTiet { get; set; } = new();

        // Thuộc tính phụ để hiển thị trên lưới lịch sử
        public string TenKhach => KhachHang?.HoTen;
        public string SoDienThoaiKhach => KhachHang?.SoDienThoai;

        public static string SinhSoBaoGia(DateTime ngay, int soThuTuTrongNgay)
            => $"BG-{ngay:yyyyMMdd}-{soThuTuTrongNgay:000}";
    }

    /// <summary>Dòng báo giá: lưu lại tên và đơn giá tại thời điểm báo giá (v2 mục 2.5).</summary>
    public class ChiTietBaoGia : ObservableObject
    {
        private int _soLuong = 1;

        public int STT { get; set; }
        public string MaLK { get; set; }
        public string MaNhom { get; set; }
        public string TenLKLuuLai { get; set; }
        public decimal DonGia { get; set; }
        public int BaoHanhThang { get; set; }

        public int SoLuong
        {
            get => _soLuong;
            set
            {
                if (value < 1) value = 1;
                if (Set(ref _soLuong, value)) OnPropertyChanged(nameof(ThanhTien));
            }
        }

        public decimal ThanhTien => DonGia * SoLuong;
    }
}
