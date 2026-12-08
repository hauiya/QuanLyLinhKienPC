using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;
using QuanLyLinhKienPC.Views.Dialogs;

namespace QuanLyLinhKienPC.Views.Pages
{
    /// <summary>
    /// Màn hình Danh mục linh kiện (v2 mục 2.2, 7): cây nhóm, lưới thẻ/bảng, bộ lọc,
    /// tìm kiếm theo tên hoặc mã, thêm/sửa/ẩn/nhân bản (chỉ Quản lý).
    /// </summary>
    public partial class DanhMucView : UserControl
    {
        private const string TatCa = "(Tất cả)";
        private ICollectionView _view;
        private string _nhomDangChon = "";
        private readonly bool _quanLy;

        public DanhMucView()
        {
            InitializeComponent();
            if (DesignerProperties.GetIsInDesignMode(this)) return;

            _quanLy = DuLieuMau.NguoiDungHienTai?.LaQuanLy ?? true;
            // Nhân viên: không thấy giá nhập, không thêm/sửa/ẩn (v2 mục 2.1)
            if (!_quanLy)
            {
                colGiaNhap.Visibility = Visibility.Collapsed;
                pnlNutQuanLy.Visibility = Visibility.Collapsed;
                chkHienAn.Visibility = Visibility.Collapsed;
            }

            // Dùng chung một CollectionView cho cả dạng thẻ và dạng bảng → lọc 1 lần, 2 nơi cùng đổi
            _view = CollectionViewSource.GetDefaultView(DuLieuMau.LinhKien);
            _view.Filter = Loc;
            lstThe.ItemsSource = _view;
            dgLinhKien.ItemsSource = _view;

            NapComboLoc();
            CapNhatSoLuong();
        }

        // ------------------------------------------------------------ lọc
        private void NapComboLoc()
        {
            var nguon = DuLieuMau.LinhKien.Where(x => _nhomDangChon == "" || x.MaNhom == _nhomDangChon).ToList();
            cboHang.ItemsSource = new[] { TatCa }.Concat(nguon.Select(x => x.MaHang).Distinct().OrderBy(x => x)).ToList();
            cboSocket.ItemsSource = new[] { TatCa }.Concat(nguon.Select(x => x.LayThongSo("Socket")).Where(x => x != null).Distinct()).ToList();
            cboLoaiRAM.ItemsSource = new[] { TatCa, "DDR4", "DDR5" };
            cboGiaoTiep.ItemsSource = new[] { TatCa, "M2", "SATA" };
            cboDungLuong.ItemsSource = new[] { TatCa }.Concat(nguon.Select(x => x.LayThongSo("DungLuongGB")).Where(x => x != null)
                                               .Distinct().OrderBy(x => int.Parse(x))).ToList();
            foreach (var c in new[] { cboHang, cboSocket, cboLoaiRAM, cboGiaoTiep, cboDungLuong }) c.SelectedIndex = 0;

            pnlLocSocket.Visibility = _nhomDangChon is "CPU" or "MAIN" ? Visibility.Visible : Visibility.Collapsed;
            pnlLocRAM.Visibility = _nhomDangChon == "RAM" ? Visibility.Visible : Visibility.Collapsed;
            pnlLocOCung.Visibility = _nhomDangChon == "SSD" ? Visibility.Visible : Visibility.Collapsed;
            pnlLocDungLuong.Visibility = _nhomDangChon is "RAM" or "SSD" ? Visibility.Visible : Visibility.Collapsed;
        }

        private static decimal? DocTien(string s)
            => decimal.TryParse((s ?? "").Replace(".", "").Replace(",", "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : null;

        private static bool Khop(ComboBox cbo, string giaTri)
            => cbo.SelectedItem is not string chon || chon == TatCa || chon == giaTri;

        private bool Loc(object o)
        {
            var lk = (LinhKien)o;
            if (lk.DaAn && chkHienAn.IsChecked != true) return false;
            if (_nhomDangChon != "" && lk.MaNhom != _nhomDangChon) return false;

            string tu = txtTimKiem.Text.Trim();
            if (tu.Length > 0 && !(lk.TenLK.Contains(tu, StringComparison.OrdinalIgnoreCase)
                                || lk.MaLK.Contains(tu, StringComparison.OrdinalIgnoreCase)
                                || (lk.PartNumber ?? "").Contains(tu, StringComparison.OrdinalIgnoreCase)))
                return false;

            if (!Khop(cboHang, lk.MaHang)) return false;
            var giaTu = DocTien(txtGiaTu.Text); var giaDen = DocTien(txtGiaDen.Text);
            if (giaTu != null && lk.GiaBan < giaTu) return false;
            if (giaDen != null && lk.GiaBan > giaDen) return false;
            if (chkConHang.IsChecked == true && !lk.ConHang) return false;

            if (pnlLocSocket.Visibility == Visibility.Visible && !Khop(cboSocket, lk.LayThongSo("Socket"))) return false;
            if (pnlLocRAM.Visibility == Visibility.Visible && !Khop(cboLoaiRAM, lk.LayThongSo("LoaiRAM"))) return false;
            if (pnlLocOCung.Visibility == Visibility.Visible && !Khop(cboGiaoTiep, lk.LayThongSo("GiaoTiep"))) return false;
            if (pnlLocDungLuong.Visibility == Visibility.Visible && !Khop(cboDungLuong, lk.LayThongSo("DungLuongGB"))) return false;
            return true;
        }

        private void LamMoi()
        {
            _view?.Refresh();
            CapNhatSoLuong();
        }

        private void CapNhatSoLuong()
            => txtSoLuong.Text = $"{_view?.Cast<object>().Count() ?? 0} linh kiện";

        private void tvNhom_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (_view == null) return;
            _nhomDangChon = (e.NewValue as TreeViewItem)?.Tag as string ?? "";
            NapComboLoc();
            LamMoi();
        }

        private void btnTim_Click(object sender, RoutedEventArgs e) => LamMoi();
        private void txtTimKiem_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter) LamMoi();
        }
        private void btnLoc_Click(object sender, RoutedEventArgs e) => LamMoi();

        private void btnXoaLoc_Click(object sender, RoutedEventArgs e)
        {
            txtTimKiem.Clear(); txtGiaTu.Clear(); txtGiaDen.Clear();
            chkConHang.IsChecked = false; chkHienAn.IsChecked = false;
            NapComboLoc();
            LamMoi();
        }

        private void CheDoXem_Changed(object sender, RoutedEventArgs e)
        {
            if (lstThe == null || dgLinhKien == null) return;
            bool the = rbDangThe.IsChecked == true;
            lstThe.Visibility = the ? Visibility.Visible : Visibility.Collapsed;
            dgLinhKien.Visibility = the ? Visibility.Collapsed : Visibility.Visible;
        }

        // ------------------------------------------------------------ thao tác
        private LinhKien DangChon => (rbDangThe.IsChecked == true ? lstThe.SelectedItem : dgLinhKien.SelectedItem) as LinhKien;

        private void MoChiTiet(LinhKien lk, CheDoChiTiet cheDo)
        {
            var dlg = new ChiTietLinhKienWindow(lk, cheDo) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
            {
                if (cheDo == CheDoChiTiet.Them) DuLieuMau.LinhKien.Add(dlg.KetQua);
                NapComboLoc();
                LamMoi();
            }
        }

        private void lstThe_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (lstThe.SelectedItem is LinhKien lk) MoChiTiet(lk, _quanLy ? CheDoChiTiet.Sua : CheDoChiTiet.Xem);
        }

        private void dgLinhKien_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgLinhKien.SelectedItem is LinhKien lk) MoChiTiet(lk, _quanLy ? CheDoChiTiet.Sua : CheDoChiTiet.Xem);
        }

        private void btnThem_Click(object sender, RoutedEventArgs e) => MoChiTiet(null, CheDoChiTiet.Them);

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            if (DangChon is LinhKien lk) MoChiTiet(lk, CheDoChiTiet.Sua);
            else MessageBox.Show("Chọn một linh kiện trước.");
        }

        private void btnAnHien_Click(object sender, RoutedEventArgs e)
        {
            if (DangChon is not LinhKien lk) { MessageBox.Show("Chọn một linh kiện trước."); return; }
            // Ẩn thay vì xóa vì báo giá cũ còn tham chiếu (v2 mục 2.2)
            lk.DaAn = !lk.DaAn;
            LamMoi();
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (DangChon is not LinhKien lk) { MessageBox.Show("Chọn một linh kiện trước."); return; }
            // v2 mục 2.2: ẩn thay vì xóa vì báo giá cũ tham chiếu tới linh kiện.
            // (giả định) Vì vậy chỉ cho xóa hẳn linh kiện CHƯA có trong báo giá nào (ví dụ nhập nhầm, bản sao thừa).
            var soBG = DuLieuMau.BaoGia.Where(b => b.ChiTiet.Any(c => c.MaLK == lk.MaLK)).Select(b => b.SoBaoGia).ToList();
            if (soBG.Count > 0)
            {
                Views.XacNhan.KhongXoaDuoc(this, $"Linh kiện {lk.MaLK} đang nằm trong {soBG.Count} báo giá ({string.Join(", ", soBG.Take(3))}...).\n" +
                                                 "Hãy dùng nút \"Ẩn / Hiện\" để ngừng bán mà vẫn giữ báo giá cũ.");
                return;
            }
            if (!Views.XacNhan.Xoa(this, $"Xóa hẳn linh kiện {lk.MaLK} - {lk.TenLK}?\nLịch sử giá của linh kiện này cũng bị xóa.")) return;
            DuLieuMau.LinhKien.Remove(lk);
            DuLieuMau.LichSuGia.RemoveAll(x => x.MaLK == lk.MaLK);
            NapComboLoc();
            LamMoi();
        }

        private void btnNhanBan_Click(object sender, RoutedEventArgs e)
        {
            if (DangChon is not LinhKien lk) { MessageBox.Show("Chọn một linh kiện trước."); return; }
            int i = 1; string ma;
            do ma = $"{lk.MaLK}-{i++}"; while (DuLieuMau.LinhKien.Any(x => x.MaLK == ma));
            var moi = lk.NhanBan(ma);
            // Mở form ở chế độ Thêm-sẵn-dữ-liệu: cho sửa tên/giá rồi mới lưu
            var dlg = new ChiTietLinhKienWindow(moi, CheDoChiTiet.Sua) { Owner = Window.GetWindow(this), Title = "Nhân bản linh kiện" };
            if (dlg.ShowDialog() == true)
            {
                DuLieuMau.LinhKien.Add(moi);
                chkHienAn.IsChecked = true; // bản sao đang ẩn → bật hiện để người dùng thấy
                NapComboLoc();
                LamMoi();
            }
        }
    }
}
