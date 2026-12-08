namespace QuanLyLinhKienPC.Models
{
    /// <summary>Hồ sơ nhu cầu (v2 mục 3.1, bảng HoSoNhuCau + PhanBoNganSach).</summary>
    public class HoSoNhuCau
    {
        public string MaHoSo { get; set; }
        public string TenHoSo { get; set; }
        /// <summary>Các phần mềm tiêu biểu để nhân viên chọn đúng hồ sơ (v2 mục 2.3).</summary>
        public string MoTa { get; set; }
        public bool CanVGARoi { get; set; }
        public int RAMToiThieuGB { get; set; }
        public int SSDToiThieuGB { get; set; }
        public int DiemCPUToiThieu { get; set; }
        public int DiemVGAToiThieu { get; set; }
        /// <summary>VRAM tối thiểu của VGA (GB). Hồ sơ gốc để 0; tăng lên khi khách chọn phần mềm cần nhiều VRAM.</summary>
        public int VRAMToiThieuGB { get; set; }

        /// <summary>Tỷ trọng ngân sách theo nhóm (%), bảng 3.1a. Khóa = MaNhom.</summary>
        public Dictionary<string, decimal> TyTrong { get; set; } = new();

        public decimal TongTyLe => TyTrong.Values.Sum();
        public override string ToString() => TenHoSo;

        /// <summary>
        /// Gộp yêu cầu của hồ sơ với các phần mềm khách chọn: mỗi tiêu chí lấy mức cao nhất
        /// (giống BoTinhYeuCau.Gop của PCManagement). Trả về bản sao, không sửa hồ sơ gốc.
        /// Không chọn phần mềm nào → trả về chính hồ sơ này (kết quả tư vấn giữ nguyên như cũ).
        /// </summary>
        public HoSoNhuCau GopPhanMem(IEnumerable<PhanMem> phanMems)
        {
            var ds = phanMems?.ToList() ?? new List<PhanMem>();
            if (ds.Count == 0) return this;
            return new HoSoNhuCau
            {
                MaHoSo = MaHoSo,
                TenHoSo = $"{TenHoSo} + {string.Join(", ", ds.Select(p => p.TenPM))}",
                MoTa = MoTa,
                CanVGARoi = CanVGARoi || ds.Any(p => p.CanVGARoi),
                RAMToiThieuGB = ds.Select(p => p.RAMToiThieuGB).Append(RAMToiThieuGB).Max(),
                SSDToiThieuGB = ds.Select(p => p.SSDToiThieuGB).Append(SSDToiThieuGB).Max(),
                DiemCPUToiThieu = ds.Select(p => p.DiemCPUToiThieu).Append(DiemCPUToiThieu).Max(),
                DiemVGAToiThieu = ds.Select(p => p.DiemVGAToiThieu).Append(DiemVGAToiThieu).Max(),
                VRAMToiThieuGB = ds.Select(p => p.VRAMToiThieuGB).Append(VRAMToiThieuGB).Max(),
                TyTrong = new Dictionary<string, decimal>(TyTrong)
            };
        }
    }

    /// <summary>
    /// Phần mềm cụ thể khách dùng (Photoshop, AutoCAD, Premiere, Blender…) và yêu cầu tối thiểu
    /// (lấy từ PCManagement, bảng PhanMem). Chọn ở màn hình Tư vấn để nâng yêu cầu của hồ sơ.
    /// </summary>
    public class PhanMem : ObservableObject
    {
        private bool _daChon;
        public string MaPM { get; set; }
        public string TenPM { get; set; }
        public bool CanVGARoi { get; set; }
        public int RAMToiThieuGB { get; set; }
        public int SSDToiThieuGB { get; set; }
        public int DiemCPUToiThieu { get; set; }
        public int DiemVGAToiThieu { get; set; }
        public int VRAMToiThieuGB { get; set; }
        /// <summary>Chỉ dùng trên giao diện Tư vấn (ô tick), không lưu.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public bool DaChon { get => _daChon; set => Set(ref _daChon, value); }
        public override string ToString() => TenPM;
    }

    /// <summary>Một dòng tỷ trọng để hiển thị/sửa trên DataGrid ở màn hình Cài đặt.</summary>
    public class PhanBoNganSach : ObservableObject
    {
        private decimal _tyLe;
        public string MaNhom { get; set; }
        public string TenNhom { get; set; }
        public decimal TyLe { get => _tyLe; set => Set(ref _tyLe, value); }
    }
}
