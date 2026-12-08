using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Services;
using QuanLyLinhKienPC.Views.Dialogs;

namespace QuanLyLinhKienPC.Views.Pages
{
    /// <summary>
    /// Màn hình Báo giá (v2 mục 2.5, 7): thông tin khách, bảng dòng sửa được số lượng,
    /// chiết khấu (% hoặc tiền) + VAT, xem trước bản in, xuất PDF/Excel, tab lịch sử báo giá.
    /// </summary>
    public partial class BaoGiaView : UserControl
    {
        private readonly ObservableCollection<ChiTietBaoGia> _dong = new();
        private BaoGia _dangSua;          // null = báo giá mới chưa lưu
        private string _maHoSo, _mucCauHinh;
        private decimal _tamTinh, _tienCK, _tienVAT, _tongCong;

        public BaoGiaView()
        {
            InitializeComponent();
            if (DesignerProperties.GetIsInDesignMode(this)) return;

            cboTrangThai.ItemsSource = BaoGia.CacTrangThai;
            cboLocTrangThai.ItemsSource = new[] { TatCaTrangThai }.Concat(BaoGia.CacTrangThai).ToList();
            cboLocTrangThai.SelectedIndex = 0;
            dgChiTiet.ItemsSource = _dong;
            LamMoiLichSu();
            TaoMoi();
        }

        // ============================================================ LẬP BÁO GIÁ
        private void TaoMoi()
        {
            _dangSua = null; _maHoSo = null; _mucCauHinh = null;
            txtHoTenKH.Clear(); txtSDT.Clear(); txtEmail.Clear(); txtGhiChu.Clear();
            dpNgayBaoGia.SelectedDate = DateTime.Today;
            dpBaoHanhDen.SelectedDate = null; // để trống cho nhân viên tự nhập
            txtLoiKhach.Visibility = Visibility.Collapsed;
            txtSDT.ClearValue(Control.BorderBrushProperty); txtEmail.ClearValue(Control.BorderBrushProperty);
            txtSoBaoGia.Text = SinhSoMoi(DateTime.Today);
            cboTrangThai.SelectedItem = BaoGia.Nhap;
            txtChietKhau.Text = "0"; rbCKPhanTram.IsChecked = true;
            txtVAT.Text = DuLieuMau.CaiDat.ThueVAT.ToString("0.##");
            _dong.Clear();
            txtNguonCauHinh.Text = "Chưa có cấu hình. Tạo từ màn hình Tư vấn hoặc thêm sản phẩm.";
            TinhTong();
        }

        /// <summary>Số báo giá theo mẫu BG-yyyyMMdd-xxx; xxx = số thứ tự trong ngày.</summary>
        private static string SinhSoMoi(DateTime ngay)
            => BaoGia.SinhSoBaoGia(ngay, DuLieuMau.BaoGia.Count(b => b.NgayBaoGia.Date == ngay.Date) + 1);

        /// <summary>Được MainWindow gọi khi bấm "Tạo báo giá" ở màn hình Tư vấn.</summary>
        public void NapCauHinh(CauHinh ch, HoSoNhuCau hoSo)
        {
            tabBaoGia.SelectedItem = tabLap;
            TaoMoi();
            _maHoSo = hoSo?.MaHoSo;
            _mucCauHinh = ch.Muc;
            foreach (var nhom in CauHinh.CacNhom)
                if (ch.Lay(nhom) is LinhKien lk) ThemDong(lk);
            txtNguonCauHinh.Text = $"Cấu hình: {ch.Muc} · Hồ sơ: {hoSo?.TenHoSo ?? "—"}";
            txtHoTenKH.Focus();
        }

        private void ThemDong(LinhKien lk)
        {
            var co = _dong.FirstOrDefault(d => d.MaLK == lk.MaLK);
            if (co != null) { co.SoLuong++; TinhTong(); return; }
            // Lưu tên và đơn giá tại thời điểm báo giá
            var d = new ChiTietBaoGia
            {
                STT = _dong.Count + 1, MaLK = lk.MaLK, MaNhom = lk.MaNhom, TenLKLuuLai = lk.TenLK,
                DonGia = lk.GiaBan, BaoHanhThang = lk.BaoHanhThang, SoLuong = 1
            };
            d.PropertyChanged += (s, e) => TinhTong();
            _dong.Add(d);
            TinhTong();
        }

        private void btnThemSP_Click(object sender, RoutedEventArgs e)
        {
            // Báo giá có thể thêm màn hình và phụ kiện như sản phẩm bán kèm (v2 mục 2.2, 2.5)
            var ds = DeXuatService.DungDuoc("MH").Concat(DeXuatService.DungDuoc("PK")).OrderBy(x => x.MaNhom).ThenBy(x => x.GiaBan).ToList();
            var dlg = new ChonLinhKienWindow("Thêm màn hình / phụ kiện", ds, choPhepBoChon: false) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true && dlg.LinhKienDuocChon != null) ThemDong(dlg.LinhKienDuocChon);
        }

        private void btnXoaDong_Click(object sender, RoutedEventArgs e)
        {
            if (dgChiTiet.SelectedItem is not ChiTietBaoGia d) return;
            _dong.Remove(d);
            for (int i = 0; i < _dong.Count; i++) _dong[i].STT = i + 1;
            dgChiTiet.Items.Refresh();
            TinhTong();
        }

        private void dgChiTiet_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
            => Dispatcher.BeginInvoke(new Action(TinhTong));

        private void GiaTriTinh_Changed(object sender, RoutedEventArgs e) => TinhTong();

        // ---- Số điện thoại chỉ nhận chữ số, email phải @gmail.com
        private void ChiNhapSo_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e) => KiemTraNhap.ChiChoSo(e);
        private void ChiDanSo_Pasting(object sender, DataObjectPastingEventArgs e) => KiemTraNhap.ChiChoDanSo(e);

        private void txtSDT_LostFocus(object sender, RoutedEventArgs e)
            => DanhDau(txtSDT, txtSDT.Text.Length == 0 || KiemTraNhap.LaSoDienThoai(txtSDT.Text), KiemTraNhap.LoiSoDienThoai);

        private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
            => DanhDau(txtEmail, txtEmail.Text.Trim().Length == 0 || KiemTraNhap.LaGmail(txtEmail.Text.Trim()), KiemTraNhap.LoiEmail);

        /// <summary>Viền đỏ + dòng báo lỗi ngay dưới khung thông tin khách.</summary>
        private void DanhDau(TextBox o, bool hopLe, string loi)
        {
            if (hopLe) o.ClearValue(Control.BorderBrushProperty);
            else o.BorderBrush = (System.Windows.Media.Brush)FindResource("BrErr");
            var cacLoi = new List<string>();
            if (txtSDT.Text.Length > 0 && !KiemTraNhap.LaSoDienThoai(txtSDT.Text)) cacLoi.Add(KiemTraNhap.LoiSoDienThoai);
            if (txtEmail.Text.Trim().Length > 0 && !KiemTraNhap.LaGmail(txtEmail.Text.Trim())) cacLoi.Add(KiemTraNhap.LoiEmail);
            txtLoiKhach.Text = string.Join("  ", cacLoi);
            txtLoiKhach.Visibility = cacLoi.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private static decimal DocSo(string s)
            => decimal.TryParse((s ?? "").Replace(".", "").Replace(",", ".").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0;

        /// <summary>Tạm tính → trừ chiết khấu → cộng VAT trên phần còn lại (giả định thứ tự tính).</summary>
        private void TinhTong()
        {
            if (txtTongCong == null) return; // đang khởi tạo giao diện
            _tamTinh = _dong.Sum(d => d.ThanhTien);
            decimal ck = DocSo(txtChietKhau.Text);
            _tienCK = rbCKPhanTram.IsChecked == true ? Math.Round(_tamTinh * Math.Min(ck, 100) / 100) : Math.Min(ck, _tamTinh);
            decimal vat = DocSo(txtVAT.Text);
            _tienVAT = Math.Round((_tamTinh - _tienCK) * vat / 100);
            _tongCong = _tamTinh - _tienCK + _tienVAT;

            txtTamTinh.Text = $"{_tamTinh:N0} đ";
            txtTienCK.Text = $"- {_tienCK:N0} đ";
            txtTienVAT.Text = $"+ {_tienVAT:N0} đ";
            txtTongCong.Text = $"{_tongCong:N0} đ";
        }

        /// <summary>Gom dữ liệu trên form thành đối tượng BaoGia (chưa lưu).</summary>
        private BaoGia DocForm(BaoGia bg)
        {
            TinhTong();
            bg.SoBaoGia = txtSoBaoGia.Text;
            bg.KhachHang = new KhachHang { HoTen = txtHoTenKH.Text.Trim(), SoDienThoai = txtSDT.Text.Trim(), Email = txtEmail.Text.Trim() };
            bg.NgayBaoGia = dpNgayBaoGia.SelectedDate ?? DateTime.Today;
            bg.BaoHanhDen = dpBaoHanhDen.SelectedDate;
            bg.TrangThai = cboTrangThai.SelectedItem as string ?? BaoGia.Nhap;
            bg.GhiChu = txtGhiChu.Text.Trim();
            bg.ChietKhau = _tienCK;
            bg.ThueVAT = DocSo(txtVAT.Text);
            bg.TongTien = _tongCong;
            bg.MaHoSo = _maHoSo ?? bg.MaHoSo;
            bg.MucCauHinh = _mucCauHinh ?? bg.MucCauHinh;
            bg.MaND ??= DuLieuMau.NguoiDungHienTai?.MaND;
            bg.ChiTiet = _dong.Select(d => new ChiTietBaoGia
            {
                STT = d.STT, MaLK = d.MaLK, MaNhom = d.MaNhom, TenLKLuuLai = d.TenLKLuuLai,
                DonGia = d.DonGia, BaoHanhThang = d.BaoHanhThang, SoLuong = d.SoLuong
            }).ToList();
            return bg;
        }

        private bool KiemTraForm()
        {
            string loi = null;
            if (txtHoTenKH.Text.Trim().Length == 0) loi = "Nhập họ tên khách hàng.";
            else if (!KiemTraNhap.LaSoDienThoai(txtSDT.Text)) { loi = KiemTraNhap.LoiSoDienThoai; txtSDT_LostFocus(null, null); txtSDT.Focus(); }
            else if (txtEmail.Text.Trim().Length > 0 && !KiemTraNhap.LaGmail(txtEmail.Text.Trim())) { loi = KiemTraNhap.LoiEmail; txtEmail_LostFocus(null, null); txtEmail.Focus(); }
            else if (_dong.Count == 0) loi = "Báo giá chưa có sản phẩm nào.";
            else if (dpBaoHanhDen.SelectedDate is DateTime bh && bh < (dpNgayBaoGia.SelectedDate ?? DateTime.Today))
                loi = "Ngày \"Bảo hành đến\" phải sau ngày báo giá.";
            if (loi != null) MessageBox.Show(loi, "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
            return loi == null;
        }

        private void btnTaoMoi_Click(object sender, RoutedEventArgs e) => TaoMoi();

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (!KiemTraForm()) return;
            bool moi = _dangSua == null;
            var bg = DocForm(_dangSua ?? new BaoGia { MaBG = $"BG{DuLieuMau.BaoGia.Count + 1:0000}" });
            if (moi) DuLieuMau.BaoGia.Add(bg);
            _dangSua = bg;
            LamMoiLichSu();
            MessageBox.Show($"Đã lưu báo giá {bg.SoBaoGia}.", "Báo giá", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnXemTruoc_Click(object sender, RoutedEventArgs e)
        {
            if (!KiemTraForm()) return;
            var bg = DocForm(new BaoGia());
            new XemTruocBaoGiaWindow(bg, _tamTinh, _tienCK, _tienVAT) { Owner = Window.GetWindow(this) }.ShowDialog();
        }

        private void btnXuatPDF_Click(object sender, RoutedEventArgs e)
        {
            // v2 dự kiến dùng QuestPDF. Bản giao diện này dùng máy in ảo "Microsoft Print to PDF" có sẵn trên Windows (giả định cách làm tạm).
            MessageBox.Show("Cửa sổ xem trước sẽ mở. Bấm \"In / Lưu PDF...\" và chọn máy in \"Microsoft Print to PDF\".",
                            "Xuất PDF", MessageBoxButton.OK, MessageBoxImage.Information);
            btnXemTruoc_Click(sender, e);
        }

        private void btnXuatExcel_Click(object sender, RoutedEventArgs e)
        {
            if (!KiemTraForm()) return;
            // v2 dự kiến dùng ClosedXML (.xlsx). Tạm xuất CSV UTF-8, Excel mở được trực tiếp (giả định cách làm tạm).
            var dlg = new SaveFileDialog { Filter = "CSV mở bằng Excel (*.csv)|*.csv", FileName = txtSoBaoGia.Text + ".csv" };
            if (dlg.ShowDialog() != true) return;
            var bg = DocForm(new BaoGia());
            var sb = new StringBuilder();
            sb.AppendLine($"Báo giá,{bg.SoBaoGia}");
            sb.AppendLine($"Khách hàng,\"{bg.KhachHang.HoTen}\",SĐT,{bg.KhachHang.SoDienThoai}");
            sb.AppendLine($"Ngày,{bg.NgayBaoGia:dd/MM/yyyy},Bảo hành đến,{bg.BaoHanhDen:dd/MM/yyyy}");
            sb.AppendLine("STT,Tên sản phẩm,Số lượng,Đơn giá,Thành tiền,Bảo hành (tháng)");
            foreach (var c in bg.ChiTiet)
                sb.AppendLine($"{c.STT},\"{c.TenLKLuuLai.Replace("\"", "\"\"")}\",{c.SoLuong},{c.DonGia:0},{c.ThanhTien:0},{c.BaoHanhThang}");
            sb.AppendLine($",,,Tạm tính,{_tamTinh:0}");
            sb.AppendLine($",,,Chiết khấu,{_tienCK:0}");
            sb.AppendLine($",,,VAT {bg.ThueVAT:0.##}%,{_tienVAT:0}");
            sb.AppendLine($",,,Tổng cộng,{_tongCong:0}");
            File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show("Đã xuất " + dlg.FileName, "Xuất Excel");
        }

        // ============================================================ LỊCH SỬ
        private void LamMoiLichSu()
        {
            // Trạng thái "Hết hạn" giờ do nhân viên tự chọn (không còn ngày hiệu lực để tự chuyển)
            string khach = txtTimKhach.Text.Trim(), sdt = txtTimSDT.Text.Trim();
            var ngay = dpTimNgay.SelectedDate;
            string trangThai = cboLocTrangThai.SelectedItem as string;
            var ds = DuLieuMau.BaoGia
                .Where(b => khach == "" || (b.TenKhach ?? "").Contains(khach, StringComparison.OrdinalIgnoreCase))
                .Where(b => sdt == "" || (b.SoDienThoaiKhach ?? "").Contains(sdt))
                .Where(b => ngay == null || b.NgayBaoGia.Date == ngay.Value.Date)
                .Where(b => trangThai == null || trangThai == TatCaTrangThai || b.TrangThai == trangThai)
                .OrderByDescending(b => b.NgayBaoGia).ThenByDescending(b => b.SoBaoGia)
                .ToList();
            dgLichSu.ItemsSource = ds;
            // Thống kê nhanh theo bộ lọc (giống dòng ThongKe ở Lịch sử báo giá của PCManagement)
            var chot = ds.Where(b => b.TrangThai == BaoGia.KhachChot).ToList();
            txtThongKeLichSu.Text = $"{ds.Count} báo giá, tổng {ds.Sum(b => b.TongTien):N0} đ  ·  " +
                                    string.Join(", ", BaoGia.CacTrangThai.Select(t => $"{t}: {ds.Count(b => b.TrangThai == t)}")) +
                                    $"  ·  Khách chốt: {chot.Sum(b => b.TongTien):N0} đ";
        }

        private const string TatCaTrangThai = "Tất cả";

        // ------------------------------------------------------------ gọi từ màn Tổng quan
        /// <summary>Chuyển sang tab Lập báo giá (giữ nguyên báo giá đang nhập dở, nếu có).</summary>
        public void MoTabLap() => tabBaoGia.SelectedItem = tabLap;

        /// <summary>Chuyển sang tab Lịch sử và tải lại danh sách.</summary>
        public void MoTabLichSu()
        {
            LamMoiLichSu();
            tabBaoGia.SelectedItem = tabLichSu;
        }

        /// <summary>Mở lại một báo giá cũ để xem/sửa (nhấp đúp ở "Báo giá gần đây").</summary>
        public void MoBaoGia(BaoGia bg)
        {
            if (bg != null) NapBaoGia(bg, nhanBan: false);
        }

        private void btnTimLichSu_Click(object sender, RoutedEventArgs e) => LamMoiLichSu();

        private void btnXoaTim_Click(object sender, RoutedEventArgs e)
        {
            txtTimKhach.Clear(); txtTimSDT.Clear(); dpTimNgay.SelectedDate = null; cboLocTrangThai.SelectedIndex = 0;
            LamMoiLichSu();
        }

        private void NapBaoGia(BaoGia bg, bool nhanBan)
        {
            TaoMoi();
            _dangSua = nhanBan ? null : bg;
            _maHoSo = bg.MaHoSo; _mucCauHinh = bg.MucCauHinh;
            txtHoTenKH.Text = bg.KhachHang?.HoTen; txtSDT.Text = bg.KhachHang?.SoDienThoai; txtEmail.Text = bg.KhachHang?.Email;
            txtGhiChu.Text = bg.GhiChu;
            if (!nhanBan)
            {
                txtSoBaoGia.Text = bg.SoBaoGia;
                dpNgayBaoGia.SelectedDate = bg.NgayBaoGia;
                dpBaoHanhDen.SelectedDate = bg.BaoHanhDen;
                cboTrangThai.SelectedItem = bg.TrangThai;
            }
            txtVAT.Text = bg.ThueVAT.ToString("0.##");
            rbCKSoTien.IsChecked = true;
            txtChietKhau.Text = bg.ChietKhau.ToString("0");
            foreach (var c in bg.ChiTiet)
            {
                // Giữ nguyên tên và đơn giá đã lưu, không lấy giá mới của linh kiện
                var d = new ChiTietBaoGia { STT = c.STT, MaLK = c.MaLK, MaNhom = c.MaNhom, TenLKLuuLai = c.TenLKLuuLai, DonGia = c.DonGia, BaoHanhThang = c.BaoHanhThang, SoLuong = c.SoLuong };
                d.PropertyChanged += (s, e) => TinhTong();
                _dong.Add(d);
            }
            txtNguonCauHinh.Text = nhanBan ? $"Nhân bản từ {bg.SoBaoGia}" : $"Đang sửa {bg.SoBaoGia}";
            TinhTong();
            tabBaoGia.SelectedItem = tabLap;
        }

        private void btnMoLai_Click(object sender, RoutedEventArgs e)
        {
            if (dgLichSu.SelectedItem is BaoGia bg) NapBaoGia(bg, nhanBan: false);
            else MessageBox.Show("Chọn một báo giá trong danh sách.");
        }

        private void dgLichSu_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e) => btnMoLai_Click(sender, e);

        private void btnXoaBG_Click(object sender, RoutedEventArgs e)
        {
            if (dgLichSu.SelectedItem is not BaoGia bg) { MessageBox.Show("Chọn một báo giá trong danh sách."); return; }
            // (giả định) Báo giá "Khách chốt" thay cho đơn hàng (v2 mục 2.5) nên giữ lại, không cho xóa.
            if (bg.TrangThai == BaoGia.KhachChot)
            {
                Views.XacNhan.KhongXoaDuoc(this, $"Báo giá {bg.SoBaoGia} đã được khách chốt nên được giữ lại để đối chiếu.");
                return;
            }
            string canhBao = bg.TrangThai == BaoGia.DaGui ? "\nBáo giá này ĐÃ GỬI cho khách." : "";
            if (!Views.XacNhan.Xoa(this, $"Xóa báo giá {bg.SoBaoGia} của khách {bg.TenKhach}?{canhBao}")) return;
            DuLieuMau.BaoGia.Remove(bg); // ChiTietBaoGia nằm trong bg nên bị xóa theo (giống ON DELETE CASCADE)
            if (_dangSua == bg) TaoMoi();
            LamMoiLichSu();
        }

        private void btnNhanBanBG_Click(object sender, RoutedEventArgs e)
        {
            if (dgLichSu.SelectedItem is BaoGia bg) NapBaoGia(bg, nhanBan: true);
            else MessageBox.Show("Chọn một báo giá trong danh sách.");
        }
    }
}
