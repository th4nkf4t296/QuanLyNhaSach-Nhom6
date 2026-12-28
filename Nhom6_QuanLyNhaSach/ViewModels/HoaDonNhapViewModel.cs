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
    public class HoaDonNhapViewModel : BaseViewModel
    {
        private QLNhaSachEntities _context;

        public ObservableCollection<SanPham> DS_Sach { get; set; }
        public ObservableCollection<NhaCungCap> DS_NCC { get; set; }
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
                    DonGia = value.GiaNhap;
                    SoLuong = 1;
                }
                OnPropertyChanged(); 
            } 
        }

        private NhaCungCap _selectedNCC;
        public NhaCungCap SelectedNCC { get => _selectedNCC; set { _selectedNCC = value; OnPropertyChanged(); } }

        private string _maHDN;
        public string MaHDN { get => _maHDN; set { _maHDN = value; OnPropertyChanged(); } }

        private string _ghiChu;
        public string GhiChu { get => _ghiChu; set { _ghiChu = value; OnPropertyChanged(); } }

        private int _soLuong = 1; 
        public int SoLuong { get => _soLuong; set { _soLuong = value; OnPropertyChanged(); } }
        
        private decimal _donGia; 
        public decimal DonGia { get => _donGia; set { _donGia = value; OnPropertyChanged(); } }
        
        private decimal _tongTien; 
        public decimal TongTien { get => _tongTien; set { _tongTien = value; OnPropertyChanged(); } }

        public bool CanThanhToan => GioHang.Count > 0;

        public ICommand ThemVaoGioCommand { get; set; }
        public ICommand XoaKhoiGioCommand { get; set; }
        public ICommand NhapHangCommand { get; set; }
        public ICommand HuyGiaoDichCommand { get; set; }
        public ICommand TaoMaTuDongCommand { get; set; }

        public HoaDonNhapViewModel()
        {
            LoadData();

            TaoMaTuDongCommand = new RelayCommand(o => {
                _context = new QLNhaSachEntities();
                MaHDN = TaoMaHoaDonNhap(DateTime.Now, _context);
            });

            ThemVaoGioCommand = new RelayCommand(o => {
                if (SelectedSach == null || SoLuong <= 0 || DonGia < 0) 
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm, nhập số lượng và giá hợp lệ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var item = GioHang.FirstOrDefault(x => x.MaSanPham == SelectedSach.MaSanPham);
                if (item != null)
                {
                    item.SoLuong += SoLuong;
                    // Cập nhật giá nhập mới nhất nếu có
                    item.DonGia = DonGia;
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
                SelectedNCC = null;
                GhiChu = "";
                SelectedSach = null;
                SoLuong = 1;
                MaHDN = "";
            });

            NhapHangCommand = new RelayCommand(o => {
                if (!CanThanhToan) return;

                if (string.IsNullOrWhiteSpace(MaHDN))
                {
                    MessageBox.Show("Vui lòng nhập hoặc tạo Mã Phiếu Nhập!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (SelectedNCC == null)
                {
                    MessageBox.Show("Vui lòng chọn Nhà cung cấp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    _context = new QLNhaSachEntities();
                    
                    DateTime ngayht = DateTime.Now;

                    HoaDonNhap hdn = new HoaDonNhap
                    {
                        MaHDN = MaHDN,
                        MaNhanVien = UserSession.MaNV,
                        MaNCC = SelectedNCC.MaNCC,
                        NgayNhap = ngayht,
                        TongTien = TongTien,
                        GhiChu = GhiChu ?? "Nhập hàng"
                    };

                    _context.HoaDonNhap.Add(hdn);

                    foreach (var item in GioHang)
                    {
                        ChiTietHoaDonNhap ct = new ChiTietHoaDonNhap
                        {
                            MaHDN = MaHDN,
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGiaNhap = item.DonGia,
                            ThanhTien = item.ThanhTien
                        };
                        _context.ChiTietHoaDonNhap.Add(ct);

                        // Cộng dồn tồn kho và cập nhật giá nhập mới
                        var sp = _context.SanPham.Find(item.MaSanPham);
                        if (sp != null)
                        {
                            sp.SoLuongTon += item.SoLuong;
                            sp.GiaNhap = item.DonGia;
                        }
                    }

                    _context.SaveChanges();
                    MessageBox.Show($"Nhập hàng thành công!\nMã phiếu nhập: {MaHDN}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    HuyGiaoDichCommand.Execute(null);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi nhập hàng: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });
        }

        private void LoadData()
        {
            _context = new QLNhaSachEntities();
            DS_Sach = new ObservableCollection<SanPham>(_context.SanPham.Where(x => x.TrangThai == true).ToList());
            DS_NCC = new ObservableCollection<NhaCungCap>(_context.NhaCungCap.ToList());
            OnPropertyChanged(nameof(DS_Sach));
            OnPropertyChanged(nameof(DS_NCC));
        }

        private void UpdateTongTien()
        {
            TongTien = GioHang.Sum(x => x.ThanhTien);
            OnPropertyChanged(nameof(CanThanhToan));
        }

        private string TaoMaHoaDonNhap(DateTime ngayht, QLNhaSachEntities db)
        {
            var dsHDN = db.HoaDonNhap.Where(t => DbFunctions.TruncateTime(t.NgayNhap) == ngayht.Date).ToList();

            string maHDN = "";
            string dateStr = ngayht.ToString("ddMMyyyy");

            if (dsHDN == null || dsHDN.Count == 0)
            {
                maHDN = "HDN" + dateStr + "001";
            }
            else
            {
                var hdnCuoiCung = dsHDN.OrderByDescending(t => t.MaHDN).FirstOrDefault();
                string maCuoiCung = hdnCuoiCung.MaHDN;
                
                int stt = 1;
                // maHDB length 14: HDN(3) + 8 + 3 = 14
                if (maCuoiCung.Length >= 14)
                {
                    if (int.TryParse(maCuoiCung.Substring(11), out int parsedStt))
                    {
                        stt = parsedStt + 1;
                    }
                }

                if (stt < 10)
                    maHDN = "HDN" + dateStr + "00" + stt;
                else if (stt < 100)
                    maHDN = "HDN" + dateStr + "0" + stt;
                else
                    maHDN = "HDN" + dateStr + stt;
            }
            return maHDN;
        }
    }
}
