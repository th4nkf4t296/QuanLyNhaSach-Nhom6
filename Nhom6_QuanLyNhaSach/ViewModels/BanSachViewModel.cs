using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Helpers;
using Nhom6_QuanLyNhaSach.Models;
using System.Data.Entity;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class ChiTietGioHang : BaseViewModel
    {
        public string MaSanPham { get; set; }
        public string TenSach { get; set; }
        private int _soLuong;
        public int SoLuong 
        { 
            get => _soLuong; 
            set { _soLuong = value; OnPropertyChanged(); OnPropertyChanged(nameof(ThanhTien)); } 
        }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public class BanSachViewModel : BaseViewModel
    {
        private QLNhaSachEntities _context;

        public ObservableCollection<SanPham> DS_Sach { get; set; }
        public ObservableCollection<KhachHang> DS_KhachHang { get; set; }
        public ObservableCollection<ChiTietGioHang> GioHang { get; set; } = new ObservableCollection<ChiTietGioHang>();

        private SanPham _selectedSach;
        public SanPham SelectedSach 
        { 
            get => _selectedSach; 
            set 
            { 
                _selectedSach = value; 
                if (value != null) 
                {
                    DonGia = value.GiaBan;
                    SoLuong = 1;
                }
                OnPropertyChanged(); 
            } 
        }

        private KhachHang _selectedKhachHang;
        public KhachHang SelectedKhachHang { get => _selectedKhachHang; set { _selectedKhachHang = value; OnPropertyChanged(); } }

        private string _tenKhachVangLai;
        public string TenKhachVangLai { get => _tenKhachVangLai; set { _tenKhachVangLai = value; OnPropertyChanged(); } }

        private string _maHDB;
        public string MaHDB { get => _maHDB; set { _maHDB = value; OnPropertyChanged(); } }

        private int _soLuong = 1; 
        public int SoLuong { get => _soLuong; set { _soLuong = value; OnPropertyChanged(); } }
        
        private decimal _donGia; 
        public decimal DonGia { get => _donGia; set { _donGia = value; OnPropertyChanged(); } }
        
        private decimal _tongTien; 
        public decimal TongTien { get => _tongTien; set { _tongTien = value; OnPropertyChanged(); } }

        public bool CanThanhToan => GioHang.Count > 0;

        public ICommand ThemVaoGioCommand { get; set; }
        public ICommand XoaKhoiGioCommand { get; set; }
        public ICommand ThanhToanCommand { get; set; }
        public ICommand HuyGiaoDichCommand { get; set; }
        public ICommand TaoMaTuDongCommand { get; set; }
        public ICommand ClearKhachHangCommand { get; set; }

        public BanSachViewModel()
        {
            LoadData();

            TaoMaTuDongCommand = new RelayCommand(o => {
                _context = new QLNhaSachEntities();
                MaHDB = TaoMaHoaDonBan(DateTime.Now, _context);
            });

            ClearKhachHangCommand = new RelayCommand(o => {
                SelectedKhachHang = null;
            });

            ThemVaoGioCommand = new RelayCommand(o => {
                if (SelectedSach == null || SoLuong <= 0) 
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm và nhập số lượng hợp lệ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (SelectedSach.SoLuongTon < SoLuong)
                {
                    MessageBox.Show($"Sản phẩm này chỉ còn {SelectedSach.SoLuongTon} quyển trong kho!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var item = GioHang.FirstOrDefault(x => x.MaSanPham == SelectedSach.MaSanPham);
                if (item != null)
                {
                    if (item.SoLuong + SoLuong > SelectedSach.SoLuongTon)
                    {
                        MessageBox.Show($"Tổng số lượng trong giỏ vượt quá số lượng tồn ({SelectedSach.SoLuongTon})!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    item.SoLuong += SoLuong;
                }
                else
                {
                    GioHang.Add(new ChiTietGioHang 
                    { 
                        MaSanPham = SelectedSach.MaSanPham,
                        TenSach = SelectedSach.TenSanPham, 
                        SoLuong = SoLuong, 
                        DonGia = DonGia 
                    });
                }

                UpdateTongTien();
            });

            XoaKhoiGioCommand = new RelayCommand(o => {
                if (o is ChiTietGioHang ct)
                {
                    GioHang.Remove(ct);
                    UpdateTongTien();
                }
            });

            HuyGiaoDichCommand = new RelayCommand(o => {
                GioHang.Clear();
                UpdateTongTien();
                SelectedKhachHang = null;
                TenKhachVangLai = "";
                SelectedSach = null;
                SoLuong = 1;
                MaHDB = "";
            });

            ThanhToanCommand = new RelayCommand(o => {
                if (!CanThanhToan) return;

                if (string.IsNullOrWhiteSpace(MaHDB))
                {
                    MessageBox.Show("Vui lòng nhập hoặc tạo Mã Hóa Đơn!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (SelectedKhachHang == null && string.IsNullOrWhiteSpace(TenKhachVangLai))
                {
                    MessageBox.Show("Vui lòng chọn Khách hàng hoặc nhập Tên khách vãng lai!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    _context = new QLNhaSachEntities();
                    
                    DateTime ngayht = DateTime.Now;

                    HoaDonBan hdb = new HoaDonBan
                    {
                        MaHDB = MaHDB,
                        MaNhanVien = UserSession.MaNV,
                        MaKhachHang = SelectedKhachHang?.MaKhachHang,
                        TenKhachVangLai = SelectedKhachHang == null ? TenKhachVangLai : null,
                        NgayBan = ngayht,
                        TongTien = TongTien,
                        TienKhachDua = TongTien,
                        TienTraLai = 0,
                        GhiChu = "Bán hàng"
                    };

                    _context.HoaDonBan.Add(hdb);

                    foreach (var item in GioHang)
                    {
                        ChiTietHoaDonBan ct = new ChiTietHoaDonBan
                        {
                            MaHDB = MaHDB,
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGiaBan = item.DonGia,
                            ThanhTien = item.ThanhTien
                        };
                        _context.ChiTietHoaDonBan.Add(ct);

                        var sp = _context.SanPham.Find(item.MaSanPham);
                        if (sp != null)
                        {
                            sp.SoLuongTon -= item.SoLuong;
                        }
                    }

                    _context.SaveChanges();
                    MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {MaHDB}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    HuyGiaoDichCommand.Execute(null);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });
        }

        private void LoadData()
        {
            _context = new QLNhaSachEntities();
            DS_Sach = new ObservableCollection<SanPham>(_context.SanPham.Where(x => x.TrangThai == true).ToList());
            DS_KhachHang = new ObservableCollection<KhachHang>(_context.KhachHang.ToList());
            OnPropertyChanged(nameof(DS_Sach));
            OnPropertyChanged(nameof(DS_KhachHang));
        }

        private void UpdateTongTien()
        {
            TongTien = GioHang.Sum(x => x.ThanhTien);
            OnPropertyChanged(nameof(CanThanhToan));
        }

        private string TaoMaHoaDonBan(DateTime ngayht, QLNhaSachEntities db)
        {
            var dsHDB = db.HoaDonBan.Where(t => DbFunctions.TruncateTime(t.NgayBan) == ngayht.Date).ToList();

            string maHDB = "";
            string dateStr = ngayht.ToString("ddMMyyyy");

            if (dsHDB == null || dsHDB.Count == 0)
            {
                maHDB = "HDB" + dateStr + "001";
            }
            else
            {
                var hdbCuoiCung = dsHDB.OrderByDescending(t => t.MaHDB).FirstOrDefault();
                string maCuoiCung = hdbCuoiCung.MaHDB;
                
                int stt = 1;
                if (maCuoiCung.Length >= 14)
                {
                    if (int.TryParse(maCuoiCung.Substring(11), out int parsedStt))
                    {
                        stt = parsedStt + 1;
                    }
                }

                if (stt < 10)
                    maHDB = "HDB" + dateStr + "00" + stt;
                else if (stt < 100)
                    maHDB = "HDB" + dateStr + "0" + stt;
                else
                    maHDB = "HDB" + dateStr + stt;
            }
            return maHDB;
        }
    }
}