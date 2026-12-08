using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using QuanLyLinhKienPC.Data;
using QuanLyLinhKienPC.Models;

namespace QuanLyLinhKienPC.Views.Dialogs
{
    /// <summary>Xem trước bản in báo giá (v2 mục 2.5). In qua PrintDialog; chọn "Microsoft Print to PDF" để ra file PDF.</summary>
    public partial class XemTruocBaoGiaWindow : Window
    {
        private readonly FlowDocument _doc;
        private readonly string _soBaoGia;

        public XemTruocBaoGiaWindow() : this(new BaoGia(), 0, 0, 0) { }

        public XemTruocBaoGiaWindow(BaoGia bg, decimal tamTinh, decimal tienCK, decimal tienVAT)
        {
            InitializeComponent();
            _soBaoGia = bg.SoBaoGia;
            _doc = TaoTaiLieu(bg, tamTinh, tienCK, tienVAT);
            viewer.Document = _doc;
        }

        private static FlowDocument TaoTaiLieu(BaoGia bg, decimal tamTinh, decimal tienCK, decimal tienVAT)
        {
            var doc = new FlowDocument { FontFamily = new FontFamily("Segoe UI"), FontSize = 13, PagePadding = new Thickness(48), ColumnWidth = 9999 };
            var ch = DuLieuMau.CaiDat.TenCuaHang;
            doc.Blocks.Add(new Paragraph(new Bold(new Run(ch))) { FontSize = 18, Margin = new Thickness(0) });
            doc.Blocks.Add(new Paragraph(new Run($"{DuLieuMau.CaiDat.DiaChi} · ĐT: {DuLieuMau.CaiDat.SoDienThoai}")) { Foreground = Brushes.Gray });
            doc.Blocks.Add(new Paragraph(new Bold(new Run("BÁO GIÁ LINH KIỆN MÁY TÍNH"))) { FontSize = 20, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 16, 0, 4) });
            doc.Blocks.Add(new Paragraph(new Run($"Số: {bg.SoBaoGia}   ·   Ngày: {bg.NgayBaoGia:dd/MM/yyyy}   ·   Bảo hành đến: {(bg.BaoHanhDen == null ? "—" : bg.BaoHanhDen.Value.ToString("dd/MM/yyyy"))}"))
            { TextAlignment = TextAlignment.Center });
            doc.Blocks.Add(new Paragraph(new Run($"Khách hàng: {bg.KhachHang.HoTen}    SĐT: {bg.KhachHang.SoDienThoai}    Email: {bg.KhachHang.Email}")));

            var bang = new Table { CellSpacing = 0, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(0.5) };
            foreach (var w in new[] { 40, 300, 50, 110, 120, 70 }) bang.Columns.Add(new TableColumn { Width = new GridLength(w) });
            var nhom = new TableRowGroup();
            nhom.Rows.Add(Dong(true, "STT", "Tên sản phẩm", "SL", "Đơn giá", "Thành tiền", "BH (th)"));
            foreach (var c in bg.ChiTiet)
                nhom.Rows.Add(Dong(false, c.STT.ToString(), c.TenLKLuuLai, c.SoLuong.ToString(), c.DonGia.ToString("N0"), c.ThanhTien.ToString("N0"), c.BaoHanhThang.ToString()));
            bang.RowGroups.Add(nhom);
            doc.Blocks.Add(bang);

            var tong = new Paragraph { TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            tong.Inlines.Add(new Run($"Tạm tính: {tamTinh:N0} đ")); tong.Inlines.Add(new LineBreak());
            tong.Inlines.Add(new Run($"Chiết khấu: -{tienCK:N0} đ")); tong.Inlines.Add(new LineBreak());
            tong.Inlines.Add(new Run($"VAT {bg.ThueVAT:0.##}%: +{tienVAT:N0} đ")); tong.Inlines.Add(new LineBreak());
            tong.Inlines.Add(new Bold(new Run($"TỔNG CỘNG: {bg.TongTien:N0} đ")) { FontSize = 16 });
            doc.Blocks.Add(tong);
            if (!string.IsNullOrWhiteSpace(bg.GhiChu))
                doc.Blocks.Add(new Paragraph(new Italic(new Run("Ghi chú: " + bg.GhiChu))));
            return doc;
        }

        private static TableRow Dong(bool tieuDe, params string[] o)
        {
            var r = new TableRow();
            if (tieuDe) r.Background = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));
            for (int i = 0; i < o.Length; i++)
            {
                var p = new Paragraph(new Run(o[i])) { Margin = new Thickness(4), TextAlignment = i >= 2 && !tieuDe ? TextAlignment.Right : TextAlignment.Left };
                if (tieuDe) p.FontWeight = FontWeights.SemiBold;
                r.Cells.Add(new TableCell(p) { BorderBrush = Brushes.Gray, BorderThickness = new Thickness(0.5) });
            }
            return r;
        }

        private void btnIn_Click(object sender, RoutedEventArgs e)
        {
            var pd = new PrintDialog();
            if (pd.ShowDialog() != true) return;
            _doc.PageWidth = pd.PrintableAreaWidth;
            _doc.PageHeight = pd.PrintableAreaHeight;
            pd.PrintDocument(((IDocumentPaginatorSource)_doc).DocumentPaginator, "Báo giá " + _soBaoGia);
        }

        private void btnDong_Click(object sender, RoutedEventArgs e) => Close();
    }
}
