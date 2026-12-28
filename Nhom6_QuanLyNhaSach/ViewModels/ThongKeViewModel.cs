using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Models;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class DoanhThuNgay
    {
        public string Ngay { get; set; }
        public int SoHoaDon { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class HoaDonBanDTO
    {
        public string MaHDB { get; set; }
        public string NhanVien { get; set; }
        public string KhachHang { get; set; }
        public DateTime NgayBan { get; set; }
        public decimal TongTien { get; set; }
    }

    public class ThongKeViewModel : BaseViewModel
    {
        private QLNhaSachEntities _context;

        private DateTime _tuNgay = DateTime.Now.AddDays(-30);
        public DateTime TuNgay { get => _tuNgay; set { _tuNgay = value; OnPropertyChanged(); } }

        private DateTime _denNgay = DateTime.Now;
        public DateTime DenNgay { get => _denNgay; set { _denNgay = value; OnPropertyChanged(); } }

        private decimal _tongDoanhThuKy;
        public decimal TongDoanhThuKy { get => _tongDoanhThuKy; set { _tongDoanhThuKy = value; OnPropertyChanged(); } }

        private int _tongSoHoaDon;
        public int TongSoHoaDon { get => _tongSoHoaDon; set { _tongSoHoaDon = value; OnPropertyChanged(); } }

        public ObservableCollection<DoanhThuNgay> DS_DoanhThuNgay { get; set; }
        public ObservableCollection<HoaDonBanDTO> DS_HoaDon { get; set; }

        public ICommand ThongKeCommand { get; set; }

        public ThongKeViewModel()
        {
            ThongKeCommand = new RelayCommand(o => LoadThongKe());
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            _context = new QLNhaSachEntities();
            
            DateTime startDate = TuNgay.Date;
            DateTime endDate = DenNgay.Date.AddDays(1).AddTicks(-1); // End of DenNgay

            var query = _context.HoaDonBan.Where(x => x.NgayBan >= startDate && x.NgayBan <= endDate).ToList();

            // Danh sách hóa đơn chi tiết
            var listHD = query.Select(x => new HoaDonBanDTO
            {
                MaHDB = x.MaHDB,
                NhanVien = x.NhanVien?.HoTen ?? x.MaNhanVien,
                KhachHang = x.KhachHang?.TenKhachHang ?? x.TenKhachVangLai,
                NgayBan = x.NgayBan,
                TongTien = x.TongTien
            }).OrderByDescending(x => x.NgayBan).ToList();

            DS_HoaDon = new ObservableCollection<HoaDonBanDTO>(listHD);
            OnPropertyChanged(nameof(DS_HoaDon));

            // Tổng hợp
            TongSoHoaDon = listHD.Count;
            TongDoanhThuKy = listHD.Sum(x => x.TongTien);

            // Gom nhóm theo ngày
            var groupByDate = query.GroupBy(x => x.NgayBan.Date)
                                   .Select(g => new DoanhThuNgay
                                   {
                                       Ngay = g.Key.ToString("dd/MM/yyyy"),
                                       SoHoaDon = g.Count(),
                                       TongDoanhThu = g.Sum(x => x.TongTien)
                                   }).OrderByDescending(x => x.Ngay).ToList();

            DS_DoanhThuNgay = new ObservableCollection<DoanhThuNgay>(groupByDate);
            OnPropertyChanged(nameof(DS_DoanhThuNgay));
        }
    }
}
