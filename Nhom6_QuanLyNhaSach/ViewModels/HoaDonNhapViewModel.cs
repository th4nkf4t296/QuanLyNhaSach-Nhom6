using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Helpers;
using Nhom6_QuanLyNhaSach.Models;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class HoaDonNhapViewModel : BaseViewModel
    {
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
                if (value != null) { DonGia = value.GiaNhap; SoLuong = 1; }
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

            TaoMaTuDongCommand = new RelayCommand(_ =>
            {
                using (var db = new QLNhaSachEntities())
                    MaHDN = TaoMaHoaDonNhap(DateTime.Now, db);
            });

            ThemVaoGioCommand = new RelayCommand(_ =>
            {
                if (SelectedSach == null || SoLuong <= 0 || DonGia < 0)
                {
                    MessageBox.Show("Vui lòng chọn sách, nhập số lượng > 0 và giá nhập hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (DonGia == 0)
                {
                    var ok = MessageBox.Show("Đơn giá nhập đang là 0₫. Xác nhận tiếp tục thêm (hàng tặng/mẫu)?",
                        "Cảnh báo đơn giá 0₫", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (ok != MessageBoxResult.Yes) return;
                }
                var existing = GioHang.FirstOrDefault(x => x.MaSanPham == SelectedSach.MaSanPham);
                if (existing != null) { existing.SoLuong += SoLuong; existing.DonGia = DonGia; }
                else GioHang.Add(new ChiTietGioHang { MaSanPham = SelectedSach.MaSanPham, TenSach = SelectedSach.TenSanPham, SoLuong = SoLuong, DonGia = DonGia });
                UpdateTongTien();
            });

            XoaKhoiGioCommand = new RelayCommand(o =>
            {
                if (o is ChiTietGioHang ct) { GioHang.Remove(ct); UpdateTongTien(); }
            });

            HuyGiaoDichCommand = new RelayCommand(_ =>
            {
                if (GioHang.Count > 0)
                {
                    var ok = MessageBox.Show("Hủy phiếu nhập đang có sách sẽ mất toàn bộ danh sách. Tiếp tục?",
                        "Xác nhận hủy", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (ok != MessageBoxResult.Yes) return;
                }
                ResetForm();
            });

            NhapHangCommand = new RelayCommand(_ => ExecuteNhapHang());
        }

        private void ExecuteNhapHang()
        {
            if (!CanThanhToan) return;
            string ma = (MaHDN ?? "").Trim();
            if (string.IsNullOrEmpty(ma) || SelectedNCC == null)
            {
                MessageBox.Show("Vui lòng tạo Mã Phiếu Nhập và chọn Nhà cung cấp!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new QLNhaSachEntities())
                using (var tx = db.Database.BeginTransaction())
                {
                    if (db.HoaDonNhap.Any(h => h.MaHDN == ma))
                    {
                        MessageBox.Show($"Mã phiếu nhập '{ma}' đã tồn tại!", "Trùng mã phiếu", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    db.HoaDonNhap.Add(new HoaDonNhap
                    {
                        MaHDN = ma,
                        MaNhanVien = UserSession.MaNV,
                        MaNCC = SelectedNCC.MaNCC,
                        NgayNhap = DateTime.Now,
                        TongTien = TongTien,
                        GhiChu = string.IsNullOrWhiteSpace(GhiChu) ? "Nhập hàng" : GhiChu.Trim()
                    });

                    foreach (var item in GioHang)
                    {
                        db.ChiTietHoaDonNhap.Add(new ChiTietHoaDonNhap
                        {
                            MaHDN = ma,
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGiaNhap = item.DonGia,
                            ThanhTien = item.ThanhTien
                        });
                        var sp = db.SanPham.Find(item.MaSanPham);
                        if (sp != null)
                        {
                            sp.SoLuongTon += item.SoLuong;
                            if (item.DonGia > 0) sp.GiaNhap = item.DonGia;
                        }
                    }

                    db.SaveChanges();
                    tx.Commit();
                    MessageBox.Show($"Nhập kho thành công!\nMã phiếu: {ma}\nTổng tiền: {TongTien:N0}₫", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    ResetForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập kho: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetForm()
        {
            GioHang.Clear();
            UpdateTongTien();
            SelectedNCC = null;
            GhiChu = "";
            SelectedSach = null;
            SoLuong = 1;
            MaHDN = "";
        }

        private void LoadData()
        {
            using (var db = new QLNhaSachEntities())
            {
                DS_Sach = new ObservableCollection<SanPham>(db.SanPham.Where(x => x.TrangThai == true).ToList());
                DS_NCC = new ObservableCollection<NhaCungCap>(db.NhaCungCap.ToList());
            }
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
            string dateStr = ngayht.ToString("ddMMyyyy");
            var last = db.HoaDonNhap
                .Where(t => DbFunctions.TruncateTime(t.NgayNhap) == ngayht.Date)
                .OrderByDescending(t => t.MaHDN)
                .Select(t => t.MaHDN)
                .FirstOrDefault();

            int stt = 1;
            if (!string.IsNullOrEmpty(last) && last.Length >= 14 && int.TryParse(last.Substring(11), out int parsed))
                stt = parsed + 1;
            return $"HDN{dateStr}{stt:000}";
        }
    }
}
