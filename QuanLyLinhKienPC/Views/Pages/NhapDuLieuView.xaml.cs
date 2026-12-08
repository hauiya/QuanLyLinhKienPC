using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Views.Pages
{
    /// <summary>Một dòng của file sau khi ghép (dùng cho bước 3–5).</summary>
    public class DongNhap : ObservableObject
    {
        private bool _chon = true;
        public int Dong { get; set; }
        public string PartNumber { get; set; }
        public string Ten { get; set; }
        public decimal? GiaCu { get; set; }
        public decimal? GiaMoi { get; set; }
        public int? BaoHanh { get; set; }
        public string MaLKKhop { get; set; }
        /// <summary>Mới / Đổi giá / Không đổi / Lỗi.</summary>
        public string Nhom { get; set; }
        public string Loi { get; set; }
        public bool Chon { get => _chon; set => Set(ref _chon, value); }
        public decimal? PhanTram => GiaCu > 0 && GiaMoi != null ? (GiaMoi - GiaCu) / GiaCu * 100 : null;
        public bool VuotNguong => PhanTram is decimal p && Math.Abs(p) > 20;
    }

    /// <summary>
    /// Màn hình Nhập dữ liệu: trình hướng dẫn 5 bước (v2 mục 4).
    /// Đọc được CSV UTF-8; .xlsx cần thư viện ClosedXML như v2 mục 6 (chưa thêm vào bản giao diện).
    /// </summary>
    public partial class NhapDuLieuView : UserControl
    {
        /// <summary>Mẫu ánh xạ cột lưu theo nhà phân phối (bảng NhaPhanPhoi.MauAnhXaCot) — lưu tạm trong bộ nhớ.</summary>
        private static readonly Dictionary<string, string[]> MauAnhXa = new();

        private DataTable _bang;
        private List<DongNhap> _dong = new();
        private int _buoc;

        public NhapDuLieuView()
        {
            InitializeComponent();
            if (DesignerProperties.GetIsInDesignMode(this)) return;

            // Ẩn tiêu đề tab khi chạy: người dùng chỉ đi bằng nút Tiếp tục / Quay lại
            foreach (TabItem t in tabBuoc.Items) t.Visibility = Visibility.Collapsed;
            cboNhaPhanPhoi.ItemsSource = DuLieuMau.NhaPhanPhoi;
            LamMoiLanNhap();
            cboNhaPhanPhoi.SelectedIndex = 0;
            cboNhomXemTruoc.ItemsSource = new[] { "Tất cả", "Mới", "Đổi giá", "Không đổi", "Lỗi" };
            cboNhomXemTruoc.SelectedIndex = 0;

            // Gợi ý file mẫu đi kèm project
            string mau = Path.Combine(AppContext.BaseDirectory, "MauNhap", "bao-gia-npp-mau.csv");
            if (File.Exists(mau)) DocFile(mau);
            DenBuoc(0);
        }

        // ------------------------------------------------------------ điều hướng
        private void DenBuoc(int b)
        {
            _buoc = b;
            tabBuoc.SelectedIndex = b;
            for (int i = 0; i < pnlBuoc.Children.Count; i++)
            {
                var tb = (TextBlock)pnlBuoc.Children[i];
                tb.FontWeight = i == b ? FontWeights.Bold : FontWeights.Normal;
                tb.Foreground = i == b ? (System.Windows.Media.Brush)FindResource("BrPrimary")
                              : i < b ? (System.Windows.Media.Brush)FindResource("BrOk")
                              : (System.Windows.Media.Brush)FindResource("BrMuted");
            }
            btnQuayLai.IsEnabled = b > 0;
            btnTiepTuc.Visibility = b < 4 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void btnTiepTuc_Click(object sender, RoutedEventArgs e)
        {
            switch (_buoc)
            {
                case 0:
                    if (_bang == null) { MessageBox.Show("Chọn file trước."); return; }
                    TuDienAnhXa();
                    break;
                case 1:
                    if (cboCotPartNumber.SelectedItem == null || cboCotGia.SelectedItem == null)
                    { MessageBox.Show("Phải chọn cột Part number và cột Giá."); return; }
                    if (chkLuuAnhXa.IsChecked == true)
                        MauAnhXa[cboNhaPhanPhoi.Text] = new[] { (string)cboCotPartNumber.SelectedItem, cboCotTen.SelectedItem as string, (string)cboCotGia.SelectedItem, cboCotBaoHanh.SelectedItem as string };
                    GhepDuLieu();
                    break;
                case 2:
                    cboNhomXemTruoc.SelectedIndex = 0;
                    dgXemTruoc.ItemsSource = _dong;
                    break;
                case 3:
                    var chon = _dong.Where(d => d.Chon && d.Nhom != "Lỗi" && d.Nhom != "Không đổi").ToList();
                    txtTomTat.Text = $"Sẽ ghi {chon.Count} dòng: {chon.Count(d => d.Nhom == "Mới")} linh kiện mới, " +
                                     $"{chon.Count(d => d.Nhom == "Đổi giá")} linh kiện đổi giá. Dòng lỗi và dòng không đổi giá bị bỏ qua.";
                    txtKetQuaGhi.Text = "";
                    btnGhi.IsEnabled = chon.Count > 0;
                    break;
            }
            DenBuoc(_buoc + 1);
        }

        private void btnQuayLai_Click(object sender, RoutedEventArgs e) { if (_buoc > 0) DenBuoc(_buoc - 1); }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            _bang = null; _dong = new(); txtDuongDan.Clear(); dgXemFile.ItemsSource = null;
            DenBuoc(0);
        }

        // ------------------------------------------------------------ bước 1: đọc file
        private void btnChonFile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Bảng giá (*.csv;*.xlsx)|*.csv;*.xlsx" };
            if (dlg.ShowDialog() == true) DocFile(dlg.FileName);
        }

        private void DocFile(string duongDan)
        {
            if (Path.GetExtension(duongDan).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Đọc .xlsx cần thêm thư viện ClosedXML (v2 mục 6). Bản giao diện này mới đọc CSV UTF-8.",
                                "Chưa hỗ trợ", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var dongFile = File.ReadAllLines(duongDan, Encoding.UTF8).Where(l => l.Trim().Length > 0).ToList();
            if (dongFile.Count < 2) { MessageBox.Show("File không có dữ liệu."); return; }

            _bang = new DataTable();
            foreach (var cot in TachCSV(dongFile[0])) _bang.Columns.Add(cot.Trim());
            foreach (var l in dongFile.Skip(1))
            {
                var o = TachCSV(l);
                var r = _bang.NewRow();
                for (int i = 0; i < _bang.Columns.Count; i++) r[i] = i < o.Count ? o[i].Trim() : "";
                _bang.Rows.Add(r);
            }
            txtDuongDan.Text = duongDan;
            // Hiển thị 20 dòng đầu
            var xem = _bang.Clone();
            foreach (DataRow r in _bang.Rows.Cast<DataRow>().Take(20)) xem.ImportRow(r);
            dgXemFile.ItemsSource = xem.DefaultView;
        }

        /// <summary>Tách một dòng CSV, hỗ trợ ô có dấu ngoặc kép.</summary>
        private static List<string> TachCSV(string dong)
        {
            var kq = new List<string>(); var sb = new StringBuilder(); bool trongNgoac = false;
            for (int i = 0; i < dong.Length; i++)
            {
                char c = dong[i];
                if (c == '"') { if (trongNgoac && i + 1 < dong.Length && dong[i + 1] == '"') { sb.Append('"'); i++; } else trongNgoac = !trongNgoac; }
                else if (c == ',' && !trongNgoac) { kq.Add(sb.ToString()); sb.Clear(); }
                else sb.Append(c);
            }
            kq.Add(sb.ToString());
            return kq;
        }

        // ------------------------------------------------------------ bước 2: ánh xạ cột
        private void TuDienAnhXa()
        {
            var cot = _bang.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
            var coRong = new[] { "" }.Concat(cot).ToList();
            cboCotPartNumber.ItemsSource = cot; cboCotGia.ItemsSource = cot;
            cboCotTen.ItemsSource = coRong; cboCotBaoHanh.ItemsSource = coRong;

            if (MauAnhXa.TryGetValue(cboNhaPhanPhoi.Text, out var m))
            {
                cboCotPartNumber.SelectedItem = m[0]; cboCotTen.SelectedItem = m[1]; cboCotGia.SelectedItem = m[2]; cboCotBaoHanh.SelectedItem = m[3];
                return;
            }
            // Đoán theo tên cột (giả định)
            string Doan(params string[] tu) => cot.FirstOrDefault(c => tu.Any(t => c.Contains(t, StringComparison.OrdinalIgnoreCase)));
            cboCotPartNumber.SelectedItem = Doan("part", "pn", "mã");
            cboCotTen.SelectedItem = Doan("ten", "tên", "name");
            cboCotGia.SelectedItem = Doan("gia", "giá", "price");
            cboCotBaoHanh.SelectedItem = Doan("baohanh", "bảo hành", "warranty");
        }

        // ------------------------------------------------------------ bước 3: ghép
        private void GhepDuLieu()
        {
            string cPN = (string)cboCotPartNumber.SelectedItem, cTen = cboCotTen.SelectedItem as string,
                   cGia = (string)cboCotGia.SelectedItem, cBH = cboCotBaoHanh.SelectedItem as string;
            _dong = new();
            int so = 1;
            foreach (DataRow r in _bang.Rows)
            {
                so++;
                var d = new DongNhap { Dong = so, PartNumber = r[cPN].ToString(), Ten = string.IsNullOrEmpty(cTen) ? "" : r[cTen].ToString() };
                string gia = r[cGia].ToString().Replace(".", "").Replace(",", "");
                if (string.IsNullOrWhiteSpace(d.PartNumber)) d.Loi = "Thiếu part number";
                else if (string.IsNullOrWhiteSpace(gia)) d.Loi = "Thiếu giá";
                else if (!decimal.TryParse(gia, NumberStyles.Number, CultureInfo.InvariantCulture, out var g) || g < 0) d.Loi = "Giá sai định dạng";
                else d.GiaMoi = g;
                if (!string.IsNullOrEmpty(cBH) && int.TryParse(r[cBH].ToString(), out int bh)) d.BaoHanh = bh;
                else if (!string.IsNullOrEmpty(cBH) && d.Loi == null && r[cBH].ToString() != "") d.Loi = "Bảo hành sai định dạng";

                var lk = DuLieuMau.LinhKien.FirstOrDefault(x => string.Equals(x.PartNumber, d.PartNumber, StringComparison.OrdinalIgnoreCase));
                d.MaLKKhop = lk?.MaLK;
                d.GiaCu = lk?.GiaBan;
                d.Nhom = d.Loi != null ? "Lỗi" : lk == null ? "Mới" : lk.GiaBan == d.GiaMoi ? "Không đổi" : "Đổi giá";
                d.Chon = d.Nhom is "Mới" or "Đổi giá";
                _dong.Add(d);
            }
            dgGhep.ItemsSource = _dong;
            txtKetQuaGhep.Text = $"{_dong.Count} dòng: {_dong.Count(d => d.Nhom == "Mới")} mới, {_dong.Count(d => d.Nhom == "Đổi giá")} đổi giá, " +
                                 $"{_dong.Count(d => d.Nhom == "Không đổi")} không đổi, {_dong.Count(d => d.Nhom == "Lỗi")} lỗi.";
        }

        // ------------------------------------------------------------ bước 4: xem trước
        private void cboNhomXemTruoc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgXemTruoc == null) return;
            string n = cboNhomXemTruoc.SelectedItem as string;
            dgXemTruoc.ItemsSource = n == null || n == "Tất cả" ? _dong : _dong.Where(d => d.Nhom == n).ToList();
        }

        // Chọn nhanh ở bước 4: chỉ đổi ô tick của dòng hợp lệ (dòng lỗi / không đổi giá không ghi được)
        private void btnChonDoiGia_Click(object sender, RoutedEventArgs e) { foreach (var d in _dong.Where(d => d.Nhom == "Đổi giá")) d.Chon = true; }
        private void btnChonMoi_Click(object sender, RoutedEventArgs e) { foreach (var d in _dong.Where(d => d.Nhom == "Mới")) d.Chon = true; }
        private void btnBoChonHet_Click(object sender, RoutedEventArgs e) { foreach (var d in _dong) d.Chon = false; }

        private void LamMoiLanNhap()
            => dgLanNhap.ItemsSource = DuLieuMau.LanNhapFile.OrderByDescending(l => l.ThoiGian).ToList();

        // ------------------------------------------------------------ bước 5: ghi
        private async void btnGhi_Click(object sender, RoutedEventArgs e)
        {
            btnGhi.IsEnabled = false; btnQuayLai.IsEnabled = false;
            pbGhi.Visibility = Visibility.Visible; pbGhi.IsIndeterminate = true;
            await Task.Delay(400); // tác vụ nặng chạy async để giao diện không đơ (v2 mục 6)

            // TODO khi nối CSDL: bọc toàn bộ trong một transaction (BeginTransaction / SaveChanges / Commit)
            int moi = 0, doiGia = 0;
            foreach (var d in _dong.Where(d => d.Chon && d.Nhom is "Mới" or "Đổi giá"))
            {
                if (d.Nhom == "Đổi giá")
                {
                    var lk = DuLieuMau.LinhKien.First(x => x.MaLK == d.MaLKKhop);
                    DuLieuMau.LichSuGia.Add(new LichSuGia { MaLK = lk.MaLK, GiaCu = lk.GiaBan, GiaMoi = d.GiaMoi.Value, NgayThayDoi = DateTime.Now, Nguon = "NhapFile" });
                    lk.GiaBan = d.GiaMoi.Value;
                    lk.NgayCapNhatGia = DateTime.Today;
                    if (d.BaoHanh != null) lk.BaoHanhThang = d.BaoHanh.Value;
                    doiGia++;
                }
                else
                {
                    // Linh kiện mới: tạo ở trạng thái ẩn, chưa có nhóm/thông số
                    int so = DuLieuMau.LinhKien.Count + 1;
                    DuLieuMau.LinhKien.Add(new LinhKien
                    {
                        MaLK = $"NEW{so:000}", MaNhom = "", MaHang = "", PartNumber = d.PartNumber, TenLK = d.Ten,
                        GiaBan = d.GiaMoi.Value, BaoHanhThang = d.BaoHanh ?? 0, SoLuongTon = 0, DaAn = true, NgayCapNhatGia = DateTime.Today
                    });
                    moi++;
                }
            }
            // Nhật ký lần nhập (bảng LanNhapFile) + nhớ nhà phân phối mới gõ tay
            string npp = cboNhaPhanPhoi.Text.Trim();
            if (npp != "" && !DuLieuMau.NhaPhanPhoi.Contains(npp)) DuLieuMau.NhaPhanPhoi.Add(npp);
            DuLieuMau.LanNhapFile.Add(new LanNhapFile
            {
                MaLan = $"LN{DuLieuMau.LanNhapFile.Count + 1:0000}", ThoiGian = DateTime.Now, NhaPhanPhoi = npp,
                TenFile = Path.GetFileName(txtDuongDan.Text), NguoiNhap = DuLieuMau.NguoiDungHienTai?.TenDangNhap,
                SoDongMoi = moi, SoDongDoiGia = doiGia, SoDongLoi = _dong.Count(d => d.Nhom == "Lỗi")
            });
            cboNhaPhanPhoi.Items.Refresh();
            LamMoiLanNhap();

            pbGhi.IsIndeterminate = false; pbGhi.Value = 100;
            txtKetQuaGhi.Text = $"Đã ghi xong: cập nhật giá {doiGia} linh kiện, thêm {moi} linh kiện mới (đang ẩn). " +
                                $"Nhật ký lần nhập: {DateTime.Now:dd/MM/yyyy HH:mm}, file {Path.GetFileName(txtDuongDan.Text)}.";
            btnQuayLai.IsEnabled = true;
        }
    }
}
