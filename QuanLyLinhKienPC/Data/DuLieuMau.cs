using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Data
{
    /// <summary>
    /// Dữ liệu mẫu nằm trong bộ nhớ để chạy thử giao diện khi CHƯA nối SQL Server.
    /// - Danh sách nhóm, hồ sơ nhu cầu, tỷ trọng, yêu cầu tối thiểu: lấy từ mô tả v2 (mục 2.2, bảng 3.1a, 3.1b).
    /// - Tên linh kiện, giá, số lượng tồn, thông số, tài khoản, báo giá cũ: (giả định) chỉ để demo.
    /// Khi nối CSDL, thay các danh sách này bằng truy vấn EF Core (Scaffold-DbContext) như v2 mục 6.
    /// </summary>
    public static class DuLieuMau
    {
        public static NguoiDung NguoiDungHienTai { get; set; }

        public static List<NhomLinhKien> Nhom { get; } = new()
        {
            new NhomLinhKien { MaNhom = "CPU",  TenNhom = "CPU",          CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "MAIN", TenNhom = "Mainboard",    CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "RAM",  TenNhom = "RAM",          CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "VGA",  TenNhom = "VGA",          CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "SSD",  TenNhom = "Ổ cứng/SSD",   CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "PSU",  TenNhom = "Nguồn (PSU)",  CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "CASE", TenNhom = "Case",         CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "TAN",  TenNhom = "Tản nhiệt",    CoKiemTraTuongThich = true },
            new NhomLinhKien { MaNhom = "MH",   TenNhom = "Màn hình",     CoKiemTraTuongThich = false },
            new NhomLinhKien { MaNhom = "PK",   TenNhom = "Phụ kiện",     CoKiemTraTuongThich = false },
        };

        public static string TenNhom(string maNhom) => Nhom.FirstOrDefault(n => n.MaNhom == maNhom)?.TenNhom ?? maNhom;

        public static List<LinhKien> LinhKien { get; } = new()
        {
            // ---- CPU: Socket, DoiCPU, SoNhan, TDP, CoIGPU, KemTanNhiet, DiemHieuNang
            L("CPU01", "CPU", "Intel", "BX8071512100", "Intel Core i3-12100", 2_600_000, 36, 12, "Socket=LGA1700;DoiCPU=Alder Lake;SoNhan=4;TDP=60;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=30"),
            L("CPU02", "CPU", "Intel", "BX8071512400", "Intel Core i5-12400", 3_500_000, 36, 15, "Socket=LGA1700;DoiCPU=Alder Lake;SoNhan=6;TDP=65;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=45"),
            L("CPU03", "CPU", "Intel", "BX8071513400F", "Intel Core i5-13400F", 4_600_000, 36, 10, "Socket=LGA1700;DoiCPU=Raptor Lake;SoNhan=10;TDP=65;CoIGPU=0;KemTanNhiet=1;DiemHieuNang=55"),
            L("CPU04", "CPU", "Intel", "BX8071514700K", "Intel Core i7-14700K", 9_900_000, 36, 0, "Socket=LGA1700;DoiCPU=Raptor Lake Refresh;SoNhan=20;TDP=125;CoIGPU=1;KemTanNhiet=0;DiemHieuNang=90"),
            L("CPU05", "CPU", "AMD", "100-100001015BOX", "AMD Ryzen 5 7600", 5_200_000, 36, 9, "Socket=AM5;DoiCPU=Ryzen 7000;SoNhan=6;TDP=65;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=60"),
            // (bổ sung 08/12 để các mức đề xuất khác nhau rõ hơn)
            L("CPU07", "CPU", "Intel", "BX8071514400", "Intel Core i5-14400", 5_000_000, 36, 10, "Socket=LGA1700;DoiCPU=Raptor Lake Refresh;SoNhan=10;TDP=65;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=62"),
            L("CPU08", "CPU", "Intel", "BX8071514700", "Intel Core i7-14700", 8_900_000, 36, 5, "Socket=LGA1700;DoiCPU=Raptor Lake Refresh;SoNhan=20;TDP=65;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=84"),
            L("CPU09", "CPU", "AMD", "100-100001236BOX", "AMD Ryzen 5 8600G", 5_500_000, 36, 8, "Socket=AM5;DoiCPU=Ryzen 8000G;SoNhan=6;TDP=65;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=58"),
            L("CPU10", "CPU", "AMD", "100-100000592BOX", "AMD Ryzen 7 7700", 7_600_000, 36, 6, "Socket=AM5;DoiCPU=Ryzen 7000;SoNhan=8;TDP=65;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=76"),
            L("CPU11", "CPU", "Intel", "BX8071513100", "Intel Core i3-13100", 3_000_000, 36, 10, "Socket=LGA1700;DoiCPU=Raptor Lake;SoNhan=4;TDP=60;CoIGPU=1;KemTanNhiet=1;DiemHieuNang=36"),
            L("CPU06", "CPU", "AMD", "100-100000910WOF", "AMD Ryzen 7 7800X3D", 10_500_000, 36, 4, "Socket=AM5;DoiCPU=Ryzen 7000;SoNhan=8;TDP=120;CoIGPU=1;KemTanNhiet=0;DiemHieuNang=85"),
            // ---- Mainboard: Socket, Chipset, FormFactor, LoaiRAM, SoKheRAM, RAMToiDaGB, SoKheM2, SoCongSATA
            L("MB01", "MAIN", "ASUS", "PRIME-H610M-K-D4", "ASUS PRIME H610M-K D4", 1_900_000, 36, 8, "Socket=LGA1700;Chipset=H610;FormFactor=mATX;LoaiRAM=DDR4;SoKheRAM=2;RAMToiDaGB=64;SoKheM2=1;SoCongSATA=4"),
            L("MB02", "MAIN", "MSI", "PRO-B760M-A-DDR4", "MSI PRO B760M-A DDR4", 3_100_000, 36, 6, "Socket=LGA1700;Chipset=B760;FormFactor=mATX;LoaiRAM=DDR4;SoKheRAM=4;RAMToiDaGB=128;SoKheM2=2;SoCongSATA=4"),
            L("MB03", "MAIN", "MSI", "PRO-Z790-P-WIFI", "MSI PRO Z790-P WIFI", 5_600_000, 36, 3, "Socket=LGA1700;Chipset=Z790;FormFactor=ATX;LoaiRAM=DDR5;SoKheRAM=4;RAMToiDaGB=192;SoKheM2=4;SoCongSATA=6"),
            L("MB04", "MAIN", "GIGABYTE", "B650M-DS3H", "GIGABYTE B650M DS3H", 3_400_000, 36, 7, "Socket=AM5;Chipset=B650;FormFactor=mATX;LoaiRAM=DDR5;SoKheRAM=4;RAMToiDaGB=192;SoKheM2=2;SoCongSATA=4"),
            L("MB05", "MAIN", "ASUS", "TUF-B650-PLUS", "ASUS TUF GAMING B650-PLUS", 5_200_000, 36, 4, "Socket=AM5;Chipset=B650;FormFactor=ATX;LoaiRAM=DDR5;SoKheRAM=4;RAMToiDaGB=192;SoKheM2=2;SoCongSATA=4"),
            // ---- RAM: LoaiRAM, DungLuongGB (cả kit), SoThanh, BusMHz
            L("RAM01", "RAM", "Kingston", "KF432C16BB/8", "Kingston Fury Beast 8GB DDR4 3200", 500_000, 36, 30, "LoaiRAM=DDR4;DungLuongGB=8;SoThanh=1;BusMHz=3200"),
            L("RAM02", "RAM", "Kingston", "KF432C16BBK2/16", "Kingston Fury Beast 16GB (2x8) DDR4 3200", 950_000, 36, 20, "LoaiRAM=DDR4;DungLuongGB=16;SoThanh=2;BusMHz=3200"),
            L("RAM03", "RAM", "Kingston", "KF432C16BBK2/32", "Kingston Fury Beast 32GB (2x16) DDR4 3200", 1_800_000, 36, 12, "LoaiRAM=DDR4;DungLuongGB=32;SoThanh=2;BusMHz=3200"),
            L("RAM04", "RAM", "Corsair", "CMK16GX5M2B5600C36", "Corsair Vengeance 16GB (2x8) DDR5 5600", 1_400_000, 36, 15, "LoaiRAM=DDR5;DungLuongGB=16;SoThanh=2;BusMHz=5600"),
            L("RAM05", "RAM", "Corsair", "CMK32GX5M2B5600C36", "Corsair Vengeance 32GB (2x16) DDR5 5600", 2_600_000, 36, 10, "LoaiRAM=DDR5;DungLuongGB=32;SoThanh=2;BusMHz=5600"),
            L("RAM06", "RAM", "G.Skill", "F5-6000J3040G32GX2", "G.Skill Trident Z5 64GB (2x32) DDR5 6000", 5_200_000, 36, 3, "LoaiRAM=DDR5;DungLuongGB=64;SoThanh=2;BusMHz=6000"),
            // ---- VGA: VRAMGB, ChieuDaiMM, TDP, SoDauNguonPhu, DiemHieuNang
            L("VGA01", "VGA", "GIGABYTE", "GV-N1656OC-4GD", "GIGABYTE GTX 1650 D6 OC 4GB", 3_600_000, 36, 6, "VRAMGB=4;ChieuDaiMM=170;TDP=75;SoDauNguonPhu=0;DiemHieuNang=30"),
            L("VGA02", "VGA", "ASUS", "DUAL-RTX4060-O8G", "ASUS DUAL RTX 4060 OC 8GB", 7_900_000, 36, 8, "VRAMGB=8;ChieuDaiMM=227;TDP=115;SoDauNguonPhu=1;DiemHieuNang=60"),
            L("VGA03", "VGA", "MSI", "RTX4060Ti-VENTUS-2X-8G", "MSI RTX 4060 Ti VENTUS 2X 8GB", 10_400_000, 36, 5, "VRAMGB=8;ChieuDaiMM=199;TDP=160;SoDauNguonPhu=1;DiemHieuNang=70"),
            L("VGA04", "VGA", "GIGABYTE", "GV-N407SWF3OC-12GD", "GIGABYTE RTX 4070 SUPER WINDFORCE 12GB", 16_500_000, 36, 4, "VRAMGB=12;ChieuDaiMM=261;TDP=220;SoDauNguonPhu=1;DiemHieuNang=85"),
            L("VGA07", "VGA", "ASUS", "DUAL-RX7600-O8G", "ASUS DUAL RX 7600 OC 8GB", 6_800_000, 36, 6, "VRAMGB=8;ChieuDaiMM=243;TDP=165;SoDauNguonPhu=1;DiemHieuNang=52"),
            L("VGA08", "VGA", "MSI", "RTX4070-VENTUS-2X-12G", "MSI RTX 4070 VENTUS 2X 12GB", 14_200_000, 36, 4, "VRAMGB=12;ChieuDaiMM=242;TDP=200;SoDauNguonPhu=1;DiemHieuNang=78"),
            L("VGA09", "VGA", "GIGABYTE", "GV-N407TSWF3OC-16GD", "GIGABYTE RTX 4070 Ti SUPER WINDFORCE 16GB", 21_500_000, 36, 3, "VRAMGB=16;ChieuDaiMM=261;TDP=285;SoDauNguonPhu=1;DiemHieuNang=92"),
            L("VGA05", "VGA", "ASUS", "TUF-RTX4080S-16G", "ASUS TUF RTX 4080 SUPER 16GB", 29_900_000, 36, 2, "VRAMGB=16;ChieuDaiMM=348;TDP=320;SoDauNguonPhu=1;DiemHieuNang=100"),
            L("VGA06", "VGA", "MSI", "RTX3060-VENTUS-12G", "MSI RTX 3060 VENTUS 2X 12GB (ngừng kinh doanh)", 6_900_000, 36, 1, "VRAMGB=12;ChieuDaiMM=235;TDP=170;SoDauNguonPhu=1;DiemHieuNang=50", daAn: true),
            // ---- Ổ cứng/SSD: GiaoTiep (M2/SATA), DungLuongGB
            L("SSD01", "SSD", "Lexar", "LNS100-256RB", "Lexar NS100 256GB SATA", 600_000, 36, 20, "GiaoTiep=SATA;DungLuongGB=256"),
            L("SSD02", "SSD", "Kingston", "SNV2S/500G", "Kingston NV2 500GB NVMe", 900_000, 36, 25, "GiaoTiep=M2;DungLuongGB=500"),
            L("SSD03", "SSD", "Lexar", "LNM620X512G", "Lexar NM620 512GB NVMe", 950_000, 36, 18, "GiaoTiep=M2;DungLuongGB=512"),
            L("SSD04", "SSD", "Samsung", "MZ-V8V1T0BW", "Samsung 980 1TB NVMe", 1_900_000, 60, 12, "GiaoTiep=M2;DungLuongGB=1000"),
            L("SSD05", "SSD", "WD", "WDS200T2X0E", "WD Black SN850X 2TB NVMe", 4_200_000, 60, 5, "GiaoTiep=M2;DungLuongGB=2000"),
            // ---- Nguồn: CongSuatW, SoDauPCIe, ChuanHieuSuat
            L("PSU01", "PSU", "Xigmatek", "EN45976", "Xigmatek X-Power III 450W", 750_000, 36, 15, "CongSuatW=450;SoDauPCIe=0;ChuanHieuSuat=80 Plus"),
            L("PSU02", "PSU", "Corsair", "CP-9020210", "Corsair CV550 550W", 1_250_000, 36, 12, "CongSuatW=550;SoDauPCIe=1;ChuanHieuSuat=80 Plus Bronze"),
            L("PSU03", "PSU", "MSI", "MAG-A650BN", "MSI MAG A650BN 650W", 1_500_000, 60, 10, "CongSuatW=650;SoDauPCIe=2;ChuanHieuSuat=80 Plus Bronze"),
            L("PSU06", "PSU", "MSI", "MAG-A750GL", "MSI MAG A750GL 750W", 2_200_000, 84, 8, "CongSuatW=750;SoDauPCIe=2;ChuanHieuSuat=80 Plus Gold"),
            L("PSU04", "PSU", "Corsair", "CP-9020263", "Corsair RM850e 850W", 2_900_000, 84, 6, "CongSuatW=850;SoDauPCIe=3;ChuanHieuSuat=80 Plus Gold"),
            L("PSU05", "PSU", "Corsair", "CP-9020264", "Corsair RM1000e 1000W", 3_900_000, 84, 3, "CongSuatW=1000;SoDauPCIe=4;ChuanHieuSuat=80 Plus Gold"),
            // ---- Case: FormFactorToiDa, VGAToiDaMM, TanNhietToiDaMM
            L("CASE01", "CASE", "Xigmatek", "EN46713", "Xigmatek Gaming X mATX", 650_000, 12, 14, "FormFactorToiDa=mATX;VGAToiDaMM=300;TanNhietToiDaMM=155"),
            L("CASE04", "CASE", "Xigmatek", "EN47592", "Xigmatek Gaming Z ATX", 950_000, 12, 10, "FormFactorToiDa=ATX;VGAToiDaMM=330;TanNhietToiDaMM=160"),
            L("CASE02", "CASE", "Montech", "AIR-903-MAX", "Montech AIR 903 MAX", 1_800_000, 12, 6, "FormFactorToiDa=ATX;VGAToiDaMM=400;TanNhietToiDaMM=180"),
            L("CASE03", "CASE", "NZXT", "CC-H51FB-01", "NZXT H5 Flow", 2_200_000, 24, 5, "FormFactorToiDa=ATX;VGAToiDaMM=365;TanNhietToiDaMM=165"),
            // ---- Tản nhiệt: Loai, ChieuCaoMM, Socket (danh sách socket hỗ trợ = bảng TanNhiet_Socket), TDPToiDa (W, giả định)
            L("TAN01", "TAN", "Deepcool", "R-AK400-BKNNMN-G-1", "Deepcool AK400", 750_000, 12, 20, "Loai=Khí;ChieuCaoMM=155;Socket=LGA1700,AM5;TDPToiDa=220"),
            L("TAN02", "TAN", "Thermalright", "PA120-SE", "Thermalright Peerless Assassin 120 SE", 950_000, 12, 10, "Loai=Khí;ChieuCaoMM=155;Socket=LGA1700,AM5;TDPToiDa=245"),
            L("TAN03", "TAN", "Deepcool", "R-LS720-BKAMNT-G-1", "Deepcool LS720 AIO 360", 3_100_000, 36, 3, "Loai=Nước;ChieuCaoMM=55;Socket=LGA1700,AM5;TDPToiDa=300"),
            // ---- Màn hình, phụ kiện: chỉ thông tin chung (v2 mục 2.2)
            L("MH01", "MH", "LG", "24MR400-B", "Màn hình LG 24MR400 24\" IPS 100Hz", 2_300_000, 24, 10, ""),
            L("MH02", "MH", "ASUS", "VG249Q3A", "Màn hình ASUS TUF VG249Q3A 24\" 180Hz", 3_200_000, 36, 6, ""),
            L("PK01", "PK", "Logitech", "920-002582", "Bàn phím Logitech K120", 150_000, 12, 40, ""),
            L("PK02", "PK", "Logitech", "910-005802", "Chuột Logitech G102 Lightsync", 400_000, 24, 35, ""),
        };

        /// <summary>Bảng Chipset_DoiCPU dùng cho quy tắc R2 (giả định dữ liệu).</summary>
        public static List<(string Chipset, string DoiCPU)> ChipsetDoiCPU { get; } = new()
        {
            ("B650", "Ryzen 8000G"), ("H610", "Raptor Lake Refresh"),
            ("H610", "Alder Lake"), ("H610", "Raptor Lake"),
            ("B760", "Alder Lake"), ("B760", "Raptor Lake"), ("B760", "Raptor Lake Refresh"),
            ("Z790", "Alder Lake"), ("Z790", "Raptor Lake"), ("Z790", "Raptor Lake Refresh"),
            ("B650", "Ryzen 7000"),
        };

        /// <summary>
        /// Cặp chipset – đời CPU chạy được nhưng phải cập nhật BIOS trước (cột CanCapNhatBIOS của PCManagement).
        /// R2 báo cảnh báo vàng thay vì lỗi đỏ. (giả định dữ liệu)
        /// </summary>
        public static List<(string Chipset, string DoiCPU)> ChipsetCanCapNhatBIOS { get; } = new()
        {
            ("B650", "Ryzen 8000G"),
        };

        /// <summary>
        /// Phần mềm khách hay dùng và yêu cầu tối thiểu (bảng PhanMem của PCManagement).
        /// Điểm CPU/VGA quy về thang 0–100 của dữ liệu mẫu này (giả định).
        /// </summary>
        public static List<PhanMem> PhanMem { get; } = new()
        {
            new PhanMem { MaPM = "PHOTOSHOP", TenPM = "Adobe Photoshop", RAMToiThieuGB = 16, DiemCPUToiThieu = 45 },
            new PhanMem { MaPM = "AUTOCAD", TenPM = "AutoCAD", RAMToiThieuGB = 16, DiemCPUToiThieu = 50 },
            new PhanMem { MaPM = "PREMIERE", TenPM = "Adobe Premiere Pro", CanVGARoi = true, RAMToiThieuGB = 32, DiemCPUToiThieu = 60, DiemVGAToiThieu = 50, VRAMToiThieuGB = 8 },
            new PhanMem { MaPM = "BLENDER", TenPM = "Blender", CanVGARoi = true, RAMToiThieuGB = 32, DiemCPUToiThieu = 60, DiemVGAToiThieu = 60, VRAMToiThieuGB = 8 },
        };

        /// <summary>Nhà phân phối (bảng NhaPhanPhoi). Gõ tên mới ở màn hình Nhập dữ liệu thì tự thêm vào đây.</summary>
        public static List<string> NhaPhanPhoi { get; } = new() { "Nhà phân phối A (giả định)", "Nhà phân phối B (giả định)" };

        /// <summary>Nhật ký các lần nhập file bảng giá (bảng LanNhapFile).</summary>
        public static List<LanNhapFile> LanNhapFile { get; } = new()
        {
            new LanNhapFile { MaLan = "LN0001", ThoiGian = DateTime.Today.AddDays(-10).AddHours(9), NhaPhanPhoi = "Nhà phân phối A (giả định)",
                              TenFile = "bang-gia-thang-truoc.csv", NguoiNhap = "quanly", SoDongMoi = 0, SoDongDoiGia = 1, SoDongLoi = 0 },
        };

        /// <summary>
        /// Hồ sơ nhu cầu: tỷ trọng (bảng 3.1a) và yêu cầu tối thiểu (bảng 3.1b) chép từ v2.
        /// Cột "Case + Tản" của v2 gộp 2 nhóm nên lưu chung vào khóa CASE.
        /// 1 TB tính là 1000 GB như cách hãng ghi dung lượng (giả định).
        /// </summary>
        public static List<HoSoNhuCau> HoSo { get; } = new()
        {
            H("HS01", "Văn phòng", "Word, Excel, trình duyệt web (giả định)", false, 8, 256, 20, 0, 35, 20, 15, 0, 15, 8, 7),
            H("HS02", "Lập trình", "Visual Studio, VS Code, Docker (giả định)", false, 16, 512, 45, 0, 35, 15, 18, 10, 12, 5, 5),
            H("HS03", "Game AAA", "Game đồ họa nặng (giả định)", true, 16, 512, 50, 60, 20, 12, 8, 40, 8, 7, 5),
            H("HS04", "Game FPS/eSports", "Valorant, CS2, Liên Minh Huyền Thoại (giả định)", true, 16, 512, 60, 45, 35, 12, 10, 25, 7, 6, 5),
            H("HS05", "Đồ họa – Dựng phim", "Photoshop, AutoCAD, Premiere", true, 32, 1000, 60, 50, 30, 12, 15, 25, 8, 6, 4),
            H("HS06", "AI/Render", "Blender, render 3D (giả định)", true, 32, 1000, 55, 75, 22, 10, 12, 40, 7, 6, 3),
        };

        /// <summary>Tài khoản mẫu (giả định). Mật khẩu đều là 123456, lưu dạng băm SHA-256 + salt.</summary>
        public static List<NguoiDung> NguoiDung { get; } = new()
        {
            ND("ND01", "quanly", "Nguyễn Văn Quản", Models.NguoiDung.QuanLy, true),
            ND("ND02", "nhanvien", "Trần Thị Tư Vấn", Models.NguoiDung.NhanVien, true),
            ND("ND03", "nv_cu", "Lê Văn Nghỉ", Models.NguoiDung.NhanVien, false),
        };

        public static List<LichSuGia> LichSuGia { get; } = new()
        {
            new LichSuGia { MaLK = "VGA02", GiaCu = 8_290_000, GiaMoi = 7_900_000, NgayThayDoi = DateTime.Today.AddDays(-20), Nguon = "Tay" },
            new LichSuGia { MaLK = "CPU05", GiaCu = 5_490_000, GiaMoi = 5_200_000, NgayThayDoi = DateTime.Today.AddDays(-10), Nguon = "NhapFile" },
        };

        public static List<BaoGia> BaoGia { get; } = TaoBaoGiaMau();

        /// <summary>Thông số tính toán và thông tin cửa hàng (bảng CaiDat, v2 mục 2.7).</summary>
        public static class CaiDat
        {
            public static string TenCuaHang { get; set; } = "Cửa hàng linh kiện PC Nhóm 3 (giả định)";
            public static string DiaChi { get; set; } = "(giả định) 475A Điện Biên Phủ, TP.HCM";
            public static string SoDienThoai { get; set; } = "0900000000";
            public static string Logo { get; set; }
            /// <summary>v2 không ghi giá trị mặc định của VAT: 10% là (giả định).</summary>
            public static decimal ThueVAT { get; set; } = 10;
            /// <summary>Trần phương án Nâng cấp = Khuyến nghị × (1 + tỷ lệ), 20–30% (đổi từ "tỷ lệ Cao cấp" của v2).</summary>
            public static decimal TyLeCaoCap { get; set; } = 30;
            public static decimal HeSoDuPhongNguon { get; set; } = 1.3m;
            /// <summary>Thời điểm sao lưu gần nhất (Tổng quan nhắc khi chưa sao lưu hoặc quá 7 ngày).</summary>
            public static DateTime? LanSaoLuuCuoi { get; set; }
        }

        /// <summary>Mật khẩu của tài khoản mẫu. Tổng quan nhắc đổi khi người dùng vẫn dùng mật khẩu này.</summary>
        public const string MatKhauMacDinh = "123456";

        // ------------------------------------------------------------------ helpers
        private static LinhKien L(string ma, string nhom, string hang, string pn, string ten, decimal gia, int bh, int ton, string thongSo, bool daAn = false)
        {
            var lk = new LinhKien
            {
                MaLK = ma, MaNhom = nhom, MaHang = hang, PartNumber = pn, TenLK = ten,
                GiaBan = gia, GiaNhap = Math.Round(gia * 0.92m / 1000) * 1000, BaoHanhThang = bh,
                SoLuongTon = ton, DaAn = daAn, NgayCapNhatGia = DateTime.Today.AddDays(-3)
            };
            foreach (var cap in thongSo.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var p = cap.Split('=', 2);
                lk.ThongSo[p[0]] = p[1];
            }
            return lk;
        }

        private static HoSoNhuCau H(string ma, string ten, string moTa, bool vga, int ram, int ssd, int dCpu, int dVga,
                                    decimal cpu, decimal main, decimal r, decimal v, decimal s, decimal psu, decimal caseTan)
            => new HoSoNhuCau
            {
                MaHoSo = ma, TenHoSo = ten, MoTa = moTa, CanVGARoi = vga, RAMToiThieuGB = ram, SSDToiThieuGB = ssd,
                DiemCPUToiThieu = dCpu, DiemVGAToiThieu = dVga,
                TyTrong = new() { ["CPU"] = cpu, ["MAIN"] = main, ["RAM"] = r, ["VGA"] = v, ["SSD"] = s, ["PSU"] = psu, ["CASE"] = caseTan }
            };

        private static NguoiDung ND(string ma, string tk, string hoTen, string vaiTro, bool hoatDong)
        {
            var nd = new NguoiDung { MaND = ma, TenDangNhap = tk, HoTen = hoTen, VaiTro = vaiTro, DangHoatDong = hoatDong };
            nd.DatMatKhau(MatKhauMacDinh);
            return nd;
        }

        private static List<BaoGia> TaoBaoGiaMau()
        {
            var bg = new BaoGia
            {
                MaBG = "BG0001", SoBaoGia = Models.BaoGia.SinhSoBaoGia(DateTime.Today.AddDays(-2), 1),
                KhachHang = new KhachHang { HoTen = "Phạm Minh Khách", SoDienThoai = "0912345678", Email = "khach@gmail.com" },
                MaND = "ND02", MaHoSo = "HS03", MucCauHinh = "Khuyến nghị",
                NgayBaoGia = DateTime.Today.AddDays(-2), BaoHanhDen = DateTime.Today.AddYears(3),
                ThueVAT = 10, TrangThai = Models.BaoGia.DaGui, GhiChu = "(giả định) dữ liệu mẫu"
            };
            bg.ChiTiet.Add(new ChiTietBaoGia { STT = 1, MaLK = "CPU05", MaNhom = "CPU", TenLKLuuLai = "AMD Ryzen 5 7600", DonGia = 5_490_000, BaoHanhThang = 36 });
            bg.ChiTiet.Add(new ChiTietBaoGia { STT = 2, MaLK = "VGA02", MaNhom = "VGA", TenLKLuuLai = "ASUS DUAL RTX 4060 OC 8GB", DonGia = 8_290_000, BaoHanhThang = 36 });
            bg.TongTien = bg.ChiTiet.Sum(c => c.ThanhTien) * 1.1m;
            return new List<BaoGia> { bg };
        }
    }
}
