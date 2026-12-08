using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Services
{
    /// <summary>Mỗi quy tắc tương thích là một class cài đặt interface này (v2 mục 3.5).</summary>
    public interface ICompatibilityRule
    {
        IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch);
    }

    /// <summary>Chạy toàn bộ quy tắc. Thêm quy tắc mới chỉ cần thêm class vào danh sách.</summary>
    public static class CompatibilityEngine
    {
        public static readonly List<ICompatibilityRule> QuyTac = new()
        {
            new R1Socket(), new R2Chipset(), new R3RAM(), new R4Nguon(), new R5Case(),
            new R6TanNhiet(), new R7LuuTru(), new R8HienThi(), new R9CanBang()
        };

        public static List<KetQuaKiemTra> KiemTra(CauHinh ch, HoSoNhuCau hoSo = null)
        {
            var kq = QuyTac.SelectMany(r => r.KiemTra(ch)).ToList();
            if (hoSo != null && hoSo.CanVGARoi && ch.Lay("VGA") == null && !ch.Trong)
                kq.Add(Loi(MucDo.CanhBao, "R9", "Hồ sơ cần VGA rời nhưng cấu hình chưa có VGA."));
            return kq;
        }

        internal static KetQuaKiemTra Loi(MucDo md, string ma, string lyDo) => new() { MucDo = md, MaQuyTac = ma, LyDo = lyDo };

        internal static int ThuTuFormFactor(string ff) => ff switch { "ITX" => 1, "mATX" => 2, "ATX" => 3, _ => 0 };
    }

    public class R1Socket : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var cpu = ch.Lay("CPU"); var main = ch.Lay("MAIN");
            if (cpu != null && main != null && cpu.LayThongSo("Socket") != main.LayThongSo("Socket"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R1", $"Socket CPU ({cpu.LayThongSo("Socket")}) khác socket mainboard ({main.LayThongSo("Socket")}).");
        }
    }

    public class R2Chipset : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var cpu = ch.Lay("CPU"); var main = ch.Lay("MAIN");
            if (cpu == null || main == null || cpu.LayThongSo("Socket") != main.LayThongSo("Socket")) yield break;
            string chipset = main.LayThongSo("Chipset"), doi = cpu.LayThongSo("DoiCPU");
            if (!DuLieuMau.ChipsetDoiCPU.Contains((chipset, doi)))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R2", $"Chipset {chipset} không hỗ trợ CPU đời {doi}.");
            // Bổ sung từ PCManagement: chạy được nhưng phải cập nhật BIOS → cảnh báo vàng
            else if (DuLieuMau.ChipsetCanCapNhatBIOS.Contains((chipset, doi)))
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R2", $"Chipset {chipset} cần cập nhật BIOS mới để chạy CPU đời {doi}.");
        }
    }

    public class R3RAM : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var ram = ch.Lay("RAM"); var main = ch.Lay("MAIN");
            if (ram == null || main == null) yield break;
            if (ram.LayThongSo("LoaiRAM") != main.LayThongSo("LoaiRAM"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R3", $"RAM {ram.LayThongSo("LoaiRAM")} không cắm được mainboard {main.LayThongSo("LoaiRAM")}.");
            if (ram.LayThongSoSo("SoThanh") > main.LayThongSoSo("SoKheRAM"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R3", "Số thanh RAM nhiều hơn số khe RAM của mainboard.");
            if (ram.LayThongSoSo("DungLuongGB") > main.LayThongSoSo("RAMToiDaGB"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R3", "Tổng dung lượng RAM vượt mức tối đa mainboard hỗ trợ.");
        }
    }

    public class R4Nguon : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var psu = ch.Lay("PSU"); if (psu == null) yield break;
            var cpu = ch.Lay("CPU"); var vga = ch.Lay("VGA");
            decimal can = ((cpu?.LayThongSoSo("TDP") ?? 0) + (vga?.LayThongSoSo("TDP") ?? 0) + 100) * DuLieuMau.CaiDat.HeSoDuPhongNguon;
            if (psu.LayThongSoSo("CongSuatW") < can)
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R4", $"Nguồn {psu.LayThongSoSo("CongSuatW")}W nhỏ hơn mức cần {can:0}W.");
            if (vga != null && psu.LayThongSoSo("SoDauPCIe") < vga.LayThongSoSo("SoDauNguonPhu"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R4", "Nguồn không đủ đầu cấp PCIe cho VGA.");
        }
    }

    public class R5Case : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var cs = ch.Lay("CASE"); if (cs == null) yield break;
            var vga = ch.Lay("VGA"); var tan = ch.Lay("TAN"); var main = ch.Lay("MAIN");
            if (vga != null && vga.LayThongSoSo("ChieuDaiMM") > cs.LayThongSoSo("VGAToiDaMM"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R5", $"VGA dài {vga.LayThongSoSo("ChieuDaiMM")}mm, case chỉ chứa {cs.LayThongSoSo("VGAToiDaMM")}mm.");
            if (tan != null && tan.LayThongSoSo("ChieuCaoMM") > cs.LayThongSoSo("TanNhietToiDaMM"))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R5", "Tản nhiệt cao hơn giới hạn của case.");
            if (main != null && CompatibilityEngine.ThuTuFormFactor(main.LayThongSo("FormFactor")) > CompatibilityEngine.ThuTuFormFactor(cs.LayThongSo("FormFactorToiDa")))
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R5", $"Mainboard {main.LayThongSo("FormFactor")} lớn hơn case hỗ trợ ({cs.LayThongSo("FormFactorToiDa")}).");
        }
    }

    public class R6TanNhiet : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var cpu = ch.Lay("CPU"); var tan = ch.Lay("TAN");
            if (cpu == null) yield break;
            if (tan != null && !tan.LayThongSo("Socket").Split(',').Contains(cpu.LayThongSo("Socket")))
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R6", "Tản nhiệt không hỗ trợ socket của CPU.");
            if (tan == null && cpu.LayThongSo("KemTanNhiet") != "1")
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R6", "CPU không kèm tản mà chưa chọn tản nhiệt.");
            // Bổ sung từ PCManagement (R7 bên đó): tản phải chịu được TDP của CPU
            int tdpToiDa = tan?.LayThongSoSo("TDPToiDa") ?? 0;
            if (tan != null && tdpToiDa > 0 && cpu.LayThongSoSo("TDP") > tdpToiDa)
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R6", $"Tản nhiệt chịu tối đa {tdpToiDa}W, CPU có TDP {cpu.LayThongSoSo("TDP")}W – dễ quá nhiệt.");
        }
    }

    /// <summary>
    /// R7 – Khe lưu trữ (lấy từ R8 của PCManagement): ổ M.2 cần mainboard có khe M.2, ổ SATA cần cổng SATA.
    /// Mỗi cấu hình ở đây chỉ chọn 1 ổ nên chỉ cần kiểm tra mainboard còn ít nhất 1 khe/cổng đúng loại. Cảnh báo vàng.
    /// </summary>
    public class R7LuuTru : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var ssd = ch.Lay("SSD"); var main = ch.Lay("MAIN");
            if (ssd == null || main == null) yield break;
            string gt = ssd.LayThongSo("GiaoTiep");
            if (gt == "M2" && main.ThongSo.ContainsKey("SoKheM2") && main.LayThongSoSo("SoKheM2") < 1)
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R7", "Ổ cứng M.2 nhưng mainboard không có khe M.2.");
            if (gt == "SATA" && main.ThongSo.ContainsKey("SoCongSATA") && main.LayThongSoSo("SoCongSATA") < 1)
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R7", "Ổ cứng SATA nhưng mainboard không có cổng SATA.");
        }
    }

    public class R8HienThi : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var cpu = ch.Lay("CPU");
            if (cpu != null && ch.Lay("VGA") == null && cpu.LayThongSo("CoIGPU") != "1")
                yield return CompatibilityEngine.Loi(MucDo.Loi, "R8", "Không có VGA rời và CPU không có đồ họa tích hợp.");
        }
    }

    public class R9CanBang : ICompatibilityRule
    {
        public IEnumerable<KetQuaKiemTra> KiemTra(CauHinh ch)
        {
            var cpu = ch.Lay("CPU"); var vga = ch.Lay("VGA");
            if (cpu != null && vga != null && Math.Abs(cpu.LayThongSoSo("DiemHieuNang") - vga.LayThongSoSo("DiemHieuNang")) > 30)
                yield return CompatibilityEngine.Loi(MucDo.CanhBao, "R9", "Điểm CPU và VGA chênh hơn 30 (dễ nghẽn cổ chai).");
        }
    }
}
