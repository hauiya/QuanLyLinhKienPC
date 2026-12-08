namespace QuanLyLinhKienPC.Models
{
    /// <summary>Nhóm linh kiện (v2 mục 5.1, bảng NhomLinhKien).</summary>
    public class NhomLinhKien
    {
        public string MaNhom { get; set; }
        public string TenNhom { get; set; }
        public bool CoKiemTraTuongThich { get; set; }
        public override string ToString() => TenNhom;
    }

    /// <summary>
    /// Linh kiện (v2 mục 2.2 và 5.1, bảng LinhKien).
    /// Thông số kỹ thuật theo nhóm (bảng con CPU, Mainboard, ...) được gom tạm vào từ điển ThongSo
    /// để màn hình hiển thị chung được — (giả định) cách làm rút gọn cho phần giao diện;
    /// khi nối SQL Server sẽ dùng các lớp con sinh ra từ Scaffold-DbContext.
    /// </summary>
    public class LinhKien : ObservableObject
    {
        private decimal _giaBan;
        private int _soLuongTon;
        private bool _daAn;
        private DateTime? _ngayCapNhatGia;

        public string MaLK { get; set; }
        public string MaNhom { get; set; }
        public string MaHang { get; set; }
        public string PartNumber { get; set; }
        public string TenLK { get; set; }
        public string Anh { get; set; }
        public decimal GiaBan { get => _giaBan; set => Set(ref _giaBan, value); }
        public decimal? GiaNhap { get; set; }
        public int BaoHanhThang { get; set; }
        public int SoLuongTon
        {
            get => _soLuongTon;
            set { if (Set(ref _soLuongTon, value)) OnPropertyChanged(nameof(ConHang)); }
        }
        public bool DaAn { get => _daAn; set => Set(ref _daAn, value); }
        public DateTime? NgayCapNhatGia { get => _ngayCapNhatGia; set => Set(ref _ngayCapNhatGia, value); }

        /// <summary>Thông số theo nhóm, ví dụ "Socket" = "AM5". Tên khóa lấy theo cột ở v2 mục 5.1.</summary>
        public Dictionary<string, string> ThongSo { get; set; } = new();

        public bool ConHang => SoLuongTon > 0;

        public string LayThongSo(string khoa) => ThongSo.TryGetValue(khoa, out var v) ? v : null;
        public int LayThongSoSo(string khoa) => int.TryParse(LayThongSo(khoa), out var n) ? n : 0;

        /// <summary>Nhân bản nhanh khi có đời sản phẩm mới (v2 mục 2.2).</summary>
        public LinhKien NhanBan(string maMoi) => new LinhKien
        {
            MaLK = maMoi, MaNhom = MaNhom, MaHang = MaHang, PartNumber = PartNumber + "-COPY",
            TenLK = TenLK + " (bản sao)", Anh = Anh, GiaBan = GiaBan, GiaNhap = GiaNhap,
            BaoHanhThang = BaoHanhThang, SoLuongTon = 0, DaAn = true, NgayCapNhatGia = DateTime.Today,
            ThongSo = new Dictionary<string, string>(ThongSo)
        };

        public override string ToString() => TenLK;
    }

    /// <summary>Lịch sử giá (v2 mục 5.1, phần mở rộng).</summary>
    public class LichSuGia
    {
        public string MaLK { get; set; }
        public decimal? GiaCu { get; set; }
        public decimal GiaMoi { get; set; }
        public DateTime NgayThayDoi { get; set; }
        /// <summary>"Tay" hoặc "NhapFile".</summary>
        public string Nguon { get; set; }
    }

    /// <summary>
    /// Nhật ký một lần nhập file bảng giá (bảng LanNhapFile của PCManagement):
    /// ai nhập, file nào, nhà phân phối nào, bao nhiêu dòng mới / đổi giá / lỗi.
    /// </summary>
    public class LanNhapFile
    {
        public string MaLan { get; set; }
        public DateTime ThoiGian { get; set; }
        public string NhaPhanPhoi { get; set; }
        public string TenFile { get; set; }
        /// <summary>Tên đăng nhập của người nhập.</summary>
        public string NguoiNhap { get; set; }
        public int SoDongMoi { get; set; }
        public int SoDongDoiGia { get; set; }
        public int SoDongLoi { get; set; }
    }
}
