using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Services
{
    /// <summary>
    /// Bộ đề xuất theo v2 mục 3.2–3.3, có chỉnh theo góp ý nhóm ngày 08/12:
    /// - Nâng cấp RAM/SSD nhiều bậc (không chỉ 1 bậc) khi còn tiền dư.
    /// - Có thể yêu cầu phương án phải "mạnh hơn" một cấu hình khác (để 3 mức khác nhau thật sự).
    /// Thành viên 4 có thể thay bằng RecommendationService đầy đủ + unit test.
    /// </summary>
    public static class DeXuatService
    {
        /// <summary>Linh kiện được phép đề xuất: còn hàng và không bị ẩn (v2 mục 2.2).</summary>
        public static IEnumerable<LinhKien> DungDuoc(string maNhom)
            => DuLieuMau.LinhKien.Where(x => x.MaNhom == maNhom && !x.DaAn && x.SoLuongTon > 0);

        /// <summary>Điểm tổ hợp = tỷ trọng CPU × điểm CPU + tỷ trọng VGA × điểm VGA (v2 bước 5).</summary>
        public static decimal Diem(HoSoNhuCau hs, CauHinh ch)
            => (hs.TyTrong.TryGetValue("CPU", out var a) ? a : 0) * (ch.Lay("CPU")?.LayThongSoSo("DiemHieuNang") ?? 0)
             + (hs.TyTrong.TryGetValue("VGA", out var b) ? b : 0) * (ch.Lay("VGA")?.LayThongSoSo("DiemHieuNang") ?? 0);

        /// <summary>Hai cấu hình có cùng toàn bộ linh kiện hay không.</summary>
        public static bool GiongNhau(CauHinh a, CauHinh b)
            => a != null && b != null && CauHinh.CacNhom.All(n => a.Lay(n)?.MaLK == b.Lay(n)?.MaLK);

        /// <summary>
        /// (giả định) a "mạnh hơn" b khi khác linh kiện và: điểm cao hơn, hoặc bằng điểm nhưng RAM/SSD lớn hơn.
        /// </summary>
        public static bool ManhHon(HoSoNhuCau hs, CauHinh a, CauHinh b)
        {
            if (b == null) return true;
            if (GiongNhau(a, b)) return false;
            decimal da = Diem(hs, a), db = Diem(hs, b);
            if (da != db) return da > db;
            int ram(CauHinh c) => c.Lay("RAM")?.LayThongSoSo("DungLuongGB") ?? 0;
            int ssd(CauHinh c) => c.Lay("SSD")?.LayThongSoSo("DungLuongGB") ?? 0;
            return ram(a) > ram(b) || (ram(a) == ram(b) && ssd(a) > ssd(b));
        }

        /// <summary>
        /// DeXuat(hoSo, nganSach). toiThieu = true: tổ hợp rẻ nhất đạt yêu cầu, không giới hạn ngân sách.
        /// phaiManhHon (nếu có): chỉ nhận tổ hợp mạnh hơn cấu hình này.
        /// boQuaHanMuc: (giả định) bỏ giới hạn 120% hạn mức từng nhóm, chỉ giữ giới hạn tổng ngân sách;
        /// dùng khi cách chia theo tỷ trọng không ra tổ hợp nào dù tổng ngân sách vẫn đủ.
        /// </summary>
        public static CauHinh DeXuat(HoSoNhuCau hoSo, decimal nganSach, bool toiThieu = false, CauHinh phaiManhHon = null, bool boQuaHanMuc = false)
        {
            decimal Tran(string nhom) => boQuaHanMuc ? nganSach : HanMuc(nhom) * 1.2m;
            int soUngVien = boQuaHanMuc ? 8 : 5;
            decimal HanMuc(string nhom) => nganSach * (hoSo.TyTrong.TryGetValue(nhom, out var t) ? t : 0) / 100m;

            // B2. Ứng viên chủ đạo: tối đa 5 CPU, 5 VGA
            var cpus = DungDuoc("CPU").Where(c => c.LayThongSoSo("DiemHieuNang") >= hoSo.DiemCPUToiThieu);
            if (!hoSo.CanVGARoi) cpus = cpus.Where(c => c.LayThongSo("CoIGPU") == "1");
            cpus = toiThieu ? cpus.OrderBy(c => c.GiaBan)
                            : cpus.Where(c => c.GiaBan <= Tran("CPU")).OrderByDescending(c => c.LayThongSoSo("DiemHieuNang")).ThenBy(c => c.GiaBan);

            var vgas = new List<LinhKien> { null };
            if (hoSo.CanVGARoi)
            {
                var ds = DungDuoc("VGA").Where(v => v.LayThongSoSo("DiemHieuNang") >= hoSo.DiemVGAToiThieu
                                                    && v.LayThongSoSo("VRAMGB") >= hoSo.VRAMToiThieuGB); // VRAM: theo phần mềm khách chọn
                vgas = (toiThieu ? ds.OrderBy(v => v.GiaBan)
                                 : ds.Where(v => v.GiaBan <= Tran("VGA")).OrderByDescending(v => v.LayThongSoSo("DiemHieuNang")).ThenBy(v => v.GiaBan))
                       .Take(soUngVien).ToList();
            }

            CauHinh tot = null; decimal diemTot = -1;
            foreach (var cpu in cpus.Take(soUngVien))
                foreach (var vga in vgas)
                {
                    // B3. Ghép phần còn lại: món rẻ nhất vừa tương thích vừa đạt yêu cầu tối thiểu
                    var ch = new CauHinh { NganSach = nganSach };
                    ch.LinhKien["CPU"] = cpu;
                    if (vga != null) ch.LinhKien["VGA"] = vga;
                    if (!Ghep(ch, "MAIN", hoSo) || !Ghep(ch, "RAM", hoSo) || !Ghep(ch, "SSD", hoSo)) continue;
                    if (cpu.LayThongSo("KemTanNhiet") != "1" && !Ghep(ch, "TAN", hoSo)) continue;
                    if (!Ghep(ch, "PSU", hoSo) || !Ghep(ch, "CASE", hoSo)) continue;

                    if (!toiThieu)
                    {
                        // B4. Loại tổ hợp vượt ngân sách; tiền dư dùng nâng RAM rồi SSD, nâng nhiều bậc đến khi hết tiền
                        if (ch.TongTien > nganSach) continue;
                        NangCap(ch, "RAM");
                        NangCap(ch, "SSD");
                    }
                    if (phaiManhHon != null && !ManhHon(hoSo, ch, phaiManhHon)) continue;

                    // B5. Chấm điểm; bằng điểm thì ưu tiên RAM/SSD lớn hơn, rồi rẻ hơn
                    decimal diem = Diem(hoSo, ch);
                    bool hon;
                    if (tot == null) hon = true;
                    else if (toiThieu) hon = ch.TongTien < tot.TongTien;                 // Tối thiểu: rẻ nhất
                    else if (diem != diemTot) hon = diem > diemTot;                       // điểm cao hơn
                    else if (ManhHon(hoSo, ch, tot) != ManhHon(hoSo, tot, ch)) hon = ManhHon(hoSo, ch, tot); // RAM/SSD lớn hơn
                    else hon = ch.TongTien < tot.TongTien;                               // rẻ hơn
                    if (hon) { tot = ch; diemTot = diem; }
                }
            return tot; // null = không có tổ hợp hợp lệ
        }

        /// <summary>
        /// Tìm phương án rẻ nhất mạnh hơn `goc`, thử ngân sách tăng dần từ `nganSachTu`.
        /// Dùng để báo "cần thêm bao nhiêu tiền" cho mức chưa đủ ngân sách.
        /// </summary>
        public static CauHinh TimPhuongAnManhHon(HoSoNhuCau hoSo, CauHinh goc, decimal nganSachTu)
        {
            foreach (var heSo in new[] { 1m, 1.1m, 1.2m, 1.35m, 1.5m, 1.75m, 2m, 2.5m, 3m })
            {
                var ch = DeXuat(hoSo, nganSachTu * heSo, phaiManhHon: goc)
                         ?? DeXuat(hoSo, nganSachTu * heSo, phaiManhHon: goc, boQuaHanMuc: true);
                if (ch != null) return ch;
            }
            return null;
        }

        /// <summary>Danh sách thay thế: chỉ món tương thích với phần còn lại, xếp theo giá (v2 mục 2.3).</summary>
        public static List<LinhKien> DanhSachThayThe(CauHinh ch, string maNhom)
        {
            var kq = new List<LinhKien>();
            foreach (var lk in DungDuoc(maNhom).OrderBy(x => x.GiaBan))
            {
                var thu = Sao(ch); thu.LinhKien[maNhom] = lk;
                if (!CompatibilityEngine.KiemTra(thu).Any(k => k.MucDo == MucDo.Loi)) kq.Add(lk);
            }
            return kq;
        }

        private static bool DatToiThieu(LinhKien lk, HoSoNhuCau hs) => lk.MaNhom switch
        {
            "RAM" => lk.LayThongSoSo("DungLuongGB") >= hs.RAMToiThieuGB,
            "SSD" => lk.LayThongSoSo("DungLuongGB") >= hs.SSDToiThieuGB,
            "VGA" => lk.LayThongSoSo("VRAMGB") >= hs.VRAMToiThieuGB,
            _ => true
        };

        private static bool Ghep(CauHinh ch, string nhom, HoSoNhuCau hs)
        {
            foreach (var lk in DungDuoc(nhom).Where(x => DatToiThieu(x, hs)).OrderBy(x => x.GiaBan))
            {
                ch.LinhKien[nhom] = lk;
                if (!CompatibilityEngine.KiemTra(ch).Any(k => k.MucDo == MucDo.Loi)) return true;
            }
            ch.LinhKien.Remove(nhom);
            return false;
        }

        /// <summary>Nâng lên dung lượng cao hơn kế tiếp, lặp lại tới khi không nâng được nữa.</summary>
        private static void NangCap(CauHinh ch, string nhom)
        {
            bool daNang;
            do
            {
                daNang = false;
                var hienTai = ch.Lay(nhom);
                var keTiep = DungDuoc(nhom)
                    .Where(x => x.LayThongSoSo("DungLuongGB") > hienTai.LayThongSoSo("DungLuongGB"))
                    .OrderBy(x => x.LayThongSoSo("DungLuongGB")).ThenBy(x => x.GiaBan);
                foreach (var lk in keTiep)
                {
                    ch.LinhKien[nhom] = lk;
                    if (ch.TongTien <= ch.NganSach && !CompatibilityEngine.KiemTra(ch).Any(k => k.MucDo == MucDo.Loi)) { daNang = true; break; }
                }
                if (!daNang) ch.LinhKien[nhom] = hienTai;
            } while (daNang);
        }

        /// <summary>
        /// (giả định) Dùng tiền còn dư để nâng từng món lên loại tốt hơn, miễn tổng ≤ ch.NganSach và vẫn tương thích.
        /// Thứ tự ưu tiên: CPU/VGA (nhóm có tỷ trọng cao trước) → RAM → SSD → Mainboard → Tản → Nguồn → Case.
        /// "Tốt hơn": CPU/VGA điểm hiệu năng cao hơn; RAM/SSD dung lượng lớn hơn; các nhóm còn lại giá cao hơn.
        /// </summary>
        public static void DungHetNganSach(CauHinh ch, HoSoNhuCau hs)
        {
            var thuTu = new[] { "CPU", "VGA" }.OrderByDescending(n => hs.TyTrong.TryGetValue(n, out var t) ? t : 0)
                        .Concat(new[] { "RAM", "SSD", "MAIN", "TAN", "PSU", "CASE" }).ToList();
            decimal ChiSo(LinhKien lk) => lk.MaNhom switch
            {
                "CPU" or "VGA" => lk.LayThongSoSo("DiemHieuNang") * 1_000_000_000m + lk.GiaBan,
                "RAM" or "SSD" => lk.LayThongSoSo("DungLuongGB") * 1_000_000_000m + lk.GiaBan,
                _ => lk.GiaBan
            };
            int SoCanhBao(CauHinh c) => CompatibilityEngine.KiemTra(c, hs).Count(k => k.MucDo == MucDo.CanhBao);

            bool doi;
            int vong = 0;
            do
            {
                doi = false;
                foreach (var nhom in thuTu)
                {
                    var hienTai = ch.Lay(nhom);
                    if (hienTai == null) continue;                      // không thêm nhóm mới (VD: VGA cho hồ sơ Văn phòng)
                    int canhBaoCu = SoCanhBao(ch);
                    // Ứng viên tốt hơn, thử từ tốt nhất xuống
                    foreach (var lk in DungDuoc(nhom).Where(x => DatToiThieu(x, hs) && ChiSo(x) > ChiSo(hienTai))
                                                     .OrderByDescending(ChiSo))
                    {
                        ch.LinhKien[nhom] = lk;
                        if (ch.TongTien <= ch.NganSach
                            && !CompatibilityEngine.KiemTra(ch, hs).Any(k => k.MucDo == MucDo.Loi)
                            && SoCanhBao(ch) <= canhBaoCu)
                        { doi = true; break; }
                        ch.LinhKien[nhom] = hienTai;
                    }
                }
            } while (doi && ++vong < 10);
        }

        public static CauHinh Sao(CauHinh ch)
        {
            var s = new CauHinh { Muc = ch.Muc, NganSach = ch.NganSach };
            foreach (var kv in ch.LinhKien) s.LinhKien[kv.Key] = kv.Value;
            return s;
        }
    }
}

namespace QuanLyLinhKienPC.Services
{
    /// <summary>Kết quả tư vấn: 2 phương án (yêu cầu nhóm 08/12, thay cho 3 mức của v2 mục 3.3).</summary>
    public class KetQuaTuVan
    {
        /// <summary>Cấu hình rẻ nhất đạt yêu cầu tối thiểu: chỉ dùng nội bộ để biết ngân sách có đủ không.</summary>
        public CauHinh ReNhat { get; set; }
        public CauHinh KhuyenNghi { get; set; }
        public CauHinh NangCap { get; set; }
        /// <summary>Ngân sách nhỏ hơn giá cấu hình rẻ nhất.</summary>
        public bool ThieuNganSach { get; set; }
    }

    public static class TuVanService
    {

        /// <summary>
        /// (giả định, theo góp ý nhóm 08/12)
        /// - Khuyến nghị: DeXuat(hồ sơ, ngân sách) của v2, rồi dùng tiền dư nâng cấp từng món cho sát ngân sách.
        ///   Tổng tiền ≤ ngân sách (được bằng, không vượt).
        /// - Nâng cấp: cấu hình tốt nhất với ngân sách = Khuyến nghị × 1,3, rồi cũng nâng cho sát mức đó
        ///   → đắt hơn Khuyến nghị khoảng 20–30% (nếu kho còn linh kiện tốt hơn).
        /// - Ngân sách thấp hơn cấu hình rẻ nhất: Khuyến nghị = cấu hình rẻ nhất (để báo cần thêm bao nhiêu).
        /// </summary>
        public static KetQuaTuVan Tinh(HoSoNhuCau hs, decimal nganSach)
        {
            var kq = new KetQuaTuVan { ReNhat = DeXuatService.DeXuat(hs, nganSach, toiThieu: true) };
            if (kq.ReNhat == null) return kq;                    // kho không đủ linh kiện

            if (kq.ReNhat.TongTien > nganSach)
            {
                kq.ThieuNganSach = true;
                kq.KhuyenNghi = kq.ReNhat;
            }
            else
            {
                kq.KhuyenNghi = DeXuatService.DeXuat(hs, nganSach)
                                ?? DeXuatService.DeXuat(hs, nganSach, boQuaHanMuc: true)
                                ?? DeXuatService.Sao(kq.ReNhat);
                kq.KhuyenNghi.NganSach = nganSach;
                DeXuatService.DungHetNganSach(kq.KhuyenNghi, hs);
            }
            kq.KhuyenNghi.Muc = "Khuyến nghị";

            // Nâng cấp (trần = Khuyến nghị × (1 + tỷ lệ Nâng cấp)). Hai cách, lấy cách có điểm cao hơn:
            //  A. Giữ cấu hình Khuyến nghị, nâng từng món bằng phần tiền thêm.
            //  B. Chạy lại DeXuat với ngân sách mới (có thể đổi nền tảng), nhưng CPU/VGA không được yếu hơn
            //     Khuyến nghị và không thêm cảnh báo.
            var kn = kq.KhuyenNghi;
            decimal tran = kn.TongTien * (1 + DuLieuMau.CaiDat.TyLeCaoCap / 100m);   // mặc định +30%, chỉnh ở Cài đặt (20–30%)
            int canhBaoKN = CompatibilityEngine.KiemTra(kn, hs).Count;
            int diemCPU(CauHinh c) => c.Lay("CPU")?.LayThongSoSo("DiemHieuNang") ?? 0;
            int diemVGA(CauHinh c) => c.Lay("VGA")?.LayThongSoSo("DiemHieuNang") ?? 0;

            var a = DeXuatService.Sao(kn); a.NganSach = tran;
            DeXuatService.DungHetNganSach(a, hs);

            var b = DeXuatService.DeXuat(hs, tran, phaiManhHon: kn)
                    ?? DeXuatService.DeXuat(hs, tran, phaiManhHon: kn, boQuaHanMuc: true);
            if (b != null)
            {
                b.NganSach = tran;
                DeXuatService.DungHetNganSach(b, hs);
                bool khongKemHon = diemCPU(b) >= diemCPU(kn) && diemVGA(b) >= diemVGA(kn)
                                   && CompatibilityEngine.KiemTra(b, hs).Count <= canhBaoKN;
                if (!khongKemHon) b = null;
            }

            var tot = b != null && DeXuatService.Diem(hs, b) > DeXuatService.Diem(hs, a) ? b : a;
            if (DeXuatService.ManhHon(hs, tot, kn))
            {
                tot.Muc = "Nâng cấp";
                kq.NangCap = tot;
            }
            return kq;
        }
    }
}
