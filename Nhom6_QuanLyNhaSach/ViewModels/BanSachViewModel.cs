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
                if (value != null) { DonGia = value.GiaBan; SoLuong = 1; }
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

            TaoMaTuDongCommand = new RelayCommand(_ =>
            {
                using (var db = new QLNhaSachEntities())
                    MaHDB = TaoMaHoaDonBan(DateTime.Now, db);
            });

            ClearKhachHangCommand = new RelayCommand(_ => SelectedKhachHang = null);

            ThemVaoGioCommand = new RelayCommand(_ =>
            {
                if (SelectedSach == null || SoLuong <= 0 || DonGia <= 0)
                {
                    MessageBox.Show("Vui lòng chọn sách, nhập số lượng > 0 và đơn giá hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var existing = GioHang.FirstOrDefault(x => x.MaSanPham == SelectedSach.MaSanPham);
                int totalQty = SoLuong + (existing?.SoLuong ?? 0);
                if (totalQty > SelectedSach.SoLuongTon)
                {
                    MessageBox.Show($"Tổng số lượng ({totalQty}) vượt quá tồn kho hiện tại ({SelectedSach.SoLuongTon})!", "Cảnh báo tồn kho", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (existing != null)
                    existing.SoLuong = totalQty;
                else
                    GioHang.Add(new ChiTietGioHang { MaSanPham = SelectedSach.MaSanPham, TenSach = SelectedSach.TenSanPham, SoLuong = SoLuong, DonGia = DonGia });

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
                    var ok = MessageBox.Show("Hủy giỏ hàng hiện tại sẽ xóa toàn bộ sách đã chọn. Tiếp tục?",
                        "Xác nhận hủy", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (ok != MessageBoxResult.Yes) return;
                }
                ResetForm();
            });

            ThanhToanCommand = new RelayCommand(_ => ExecuteThanhToan());
        }

        private void ExecuteThanhToan()
        {
            if (!CanThanhToan) return;
            string ma = (MaHDB ?? "").Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng nhập hoặc tạo Mã Hóa Đơn!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (SelectedKhachHang == null && string.IsNullOrWhiteSpace(TenKhachVangLai))
            {
                MessageBox.Show("Vui lòng chọn Khách hàng hoặc nhập Tên khách vãng lai!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new QLNhaSachEntities())
                using (var tx = db.Database.BeginTransaction())
                {
                    if (db.HoaDonBan.Any(h => h.MaHDB == ma))
                    {
                        MessageBox.Show($"Mã hóa đơn '{ma}' đã tồn tại! Hãy bấm tạo mã tự động.", "Trùng mã hóa đơn", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    db.HoaDonBan.Add(new HoaDonBan
                    {
                        MaHDB = ma,
                        MaNhanVien = UserSession.MaNV,
                        MaKhachHang = SelectedKhachHang?.MaKhachHang,
                        TenKhachVangLai = SelectedKhachHang == null ? TenKhachVangLai.Trim() : null,
                        NgayBan = DateTime.Now,
                        TongTien = TongTien,
                        TienKhachDua = TongTien,
                        TienTraLai = 0,
                        GhiChu = "Bán hàng"
                    });

                    string lowStockNotes = "";
                    foreach (var item in GioHang)
                    {
                        var sp = db.SanPham.Find(item.MaSanPham);
                        if (sp == null || sp.SoLuongTon < item.SoLuong)
                        {
                            tx.Rollback();
                            MessageBox.Show($"Không đủ tồn kho cho '{item.TenSach}' (chỉ còn {sp?.SoLuongTon ?? 0} quyển).", "Giao dịch bị hủy", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        sp.SoLuongTon -= item.SoLuong;
                        if (sp.SoLuongTon <= 5) lowStockNotes += $"\n• {sp.TenSanPham}: còn {sp.SoLuongTon} quyển";

                        db.ChiTietHoaDonBan.Add(new ChiTietHoaDonBan
                        {
                            MaHDB = ma,
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGiaBan = item.DonGia,
                            ThanhTien = item.ThanhTien
                        });
                    }

                    db.SaveChanges();
                    tx.Commit();

                    string msg = $"Thanh toán thành công!\nMã hóa đơn: {ma}\nTổng tiền: {TongTien:N0}₫";
                    if (!string.IsNullOrEmpty(lowStockNotes))
                        msg += "\n\nCảnh báo sách sắp hết hàng:" + lowStockNotes;
                    MessageBox.Show(msg, "Thành công", MessageBoxButton.OK, string.IsNullOrEmpty(lowStockNotes) ? MessageBoxImage.Information : MessageBoxImage.Warning);

                    ResetForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetForm()
        {
            GioHang.Clear();
            UpdateTongTien();
            SelectedKhachHang = null;
            TenKhachVangLai = "";
            SelectedSach = null;
            SoLuong = 1;
            MaHDB = "";
        }

        private void LoadData()
        {
            using (var db = new QLNhaSachEntities())
            {
                DS_Sach = new ObservableCollection<SanPham>(db.SanPham.Where(x => x.TrangThai == true).ToList());
                DS_KhachHang = new ObservableCollection<KhachHang>(db.KhachHang.ToList());
            }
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
            string dateStr = ngayht.ToString("ddMMyyyy");
            var last = db.HoaDonBan
                .Where(t => DbFunctions.TruncateTime(t.NgayBan) == ngayht.Date)
                .OrderByDescending(t => t.MaHDB)
                .Select(t => t.MaHDB)
                .FirstOrDefault();

            int stt = 1;
            if (!string.IsNullOrEmpty(last) && last.Length >= 14 && int.TryParse(last.Substring(11), out int parsed))
                stt = parsed + 1;
            return $"HDB{dateStr}{stt:000}";
        }
    }
}
