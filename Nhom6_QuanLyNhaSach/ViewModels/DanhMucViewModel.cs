using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Nhom6_QuanLyNhaSach.Commands;
using Nhom6_QuanLyNhaSach.Models;

namespace Nhom6_QuanLyNhaSach.ViewModels
{
    public class DanhMucViewModel : BaseViewModel
    {
        // --- Tab Loại Sản Phẩm ---
        private ObservableCollection<LoaiSanPham> _danhSachLoaiSanPham;
        public ObservableCollection<LoaiSanPham> DanhSachLoaiSanPham { get => _danhSachLoaiSanPham; set { _danhSachLoaiSanPham = value; OnPropertyChanged(); } }

        private LoaiSanPham _selectedLoaiSanPham;
        public LoaiSanPham SelectedLoaiSanPham
        {
            get => _selectedLoaiSanPham;
            set
            {
                _selectedLoaiSanPham = value;
                OnPropertyChanged();
                if (SelectedLoaiSanPham != null)
                {
                    TenLoai = SelectedLoaiSanPham.TenLoai;
                    MoTaLoai = SelectedLoaiSanPham.MoTa;
                }
                else
                {
                    TenLoai = ""; MoTaLoai = "";
                }
            }
        }

        private string _tenLoai;
        public string TenLoai { get => _tenLoai; set { _tenLoai = value; OnPropertyChanged(); } }

        private string _moTaLoai;
        public string MoTaLoai { get => _moTaLoai; set { _moTaLoai = value; OnPropertyChanged(); } }

        public ICommand AddLoaiCommand { get; set; }
        public ICommand UpdateLoaiCommand { get; set; }
        public ICommand DeleteLoaiCommand { get; set; }

        // --- Tab Nhà Cung Cấp ---
        private ObservableCollection<NhaCungCap> _danhSachNhaCungCap;
        public ObservableCollection<NhaCungCap> DanhSachNhaCungCap { get => _danhSachNhaCungCap; set { _danhSachNhaCungCap = value; OnPropertyChanged(); } }

        private NhaCungCap _selectedNhaCungCap;
        public NhaCungCap SelectedNhaCungCap
        {
            get => _selectedNhaCungCap;
            set
            {
                _selectedNhaCungCap = value;
                OnPropertyChanged();
                if (SelectedNhaCungCap != null)
                {
                    MaNCC = SelectedNhaCungCap.MaNCC;
                    TenNCC = SelectedNhaCungCap.TenNCC;
                    DiaChiNCC = SelectedNhaCungCap.DiaChi;
                    SoDienThoaiNCC = SelectedNhaCungCap.SoDienThoai;
                    EmailNCC = SelectedNhaCungCap.Email;
                }
                else
                {
                    MaNCC = ""; TenNCC = ""; DiaChiNCC = ""; SoDienThoaiNCC = ""; EmailNCC = "";
                }
            }
        }

        private string _maNCC;
        public string MaNCC { get => _maNCC; set { _maNCC = value; OnPropertyChanged(); } }
        private string _tenNCC;
        public string TenNCC { get => _tenNCC; set { _tenNCC = value; OnPropertyChanged(); } }
        private string _diaChiNCC;
        public string DiaChiNCC { get => _diaChiNCC; set { _diaChiNCC = value; OnPropertyChanged(); } }
        private string _soDienThoaiNCC;
        public string SoDienThoaiNCC { get => _soDienThoaiNCC; set { _soDienThoaiNCC = value; OnPropertyChanged(); } }
        private string _emailNCC;
        public string EmailNCC { get => _emailNCC; set { _emailNCC = value; OnPropertyChanged(); } }

        public ICommand AddNCCCommand { get; set; }
        public ICommand UpdateNCCCommand { get; set; }
        public ICommand DeleteNCCCommand { get; set; }

        public DanhMucViewModel()
        {
            LoadData();

            // Lệnh cho Loại Sản Phẩm
            AddLoaiCommand = new RelayCommand(o => {
                if (string.IsNullOrWhiteSpace(TenLoai)) { MessageBox.Show("Tên loại không được để trống!"); return; }
                using (var context = new QLNhaSachEntities())
                {
                    var newLoai = new LoaiSanPham { TenLoai = TenLoai, MoTa = MoTaLoai };
                    context.LoaiSanPham.Add(newLoai);
                    context.SaveChanges();
                    LoadData();
                    MessageBox.Show("Thêm thành công!");
                }
            });

            UpdateLoaiCommand = new RelayCommand(o => {
                if (SelectedLoaiSanPham == null) { MessageBox.Show("Vui lòng chọn loại sản phẩm cần sửa!"); return; }
                if (string.IsNullOrWhiteSpace(TenLoai)) { MessageBox.Show("Tên loại không được để trống!"); return; }
                using (var context = new QLNhaSachEntities())
                {
                    var loai = context.LoaiSanPham.Find(SelectedLoaiSanPham.MaLoai);
                    if (loai != null)
                    {
                        loai.TenLoai = TenLoai;
                        loai.MoTa = MoTaLoai;
                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show("Sửa thành công!");
                    }
                }
            });

            DeleteLoaiCommand = new RelayCommand(o => {
                if (SelectedLoaiSanPham == null) { MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa!"); return; }
                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    using (var context = new QLNhaSachEntities())
                    {
                        var loai = context.LoaiSanPham.Find(SelectedLoaiSanPham.MaLoai);
                        if (loai != null)
                        {
                            if (context.SanPham.Any(x => x.MaLoai == loai.MaLoai))
                            {
                                MessageBox.Show("Không thể xóa do đã có sản phẩm thuộc loại này!");
                                return;
                            }
                            context.LoaiSanPham.Remove(loai);
                            context.SaveChanges();
                            LoadData();
                        }
                    }
                }
            });

            // Lệnh cho Nhà Cung Cấp
            AddNCCCommand = new RelayCommand(o => {
                if (string.IsNullOrWhiteSpace(MaNCC) || string.IsNullOrWhiteSpace(TenNCC)) { MessageBox.Show("Mã và Tên NCC không được trống!"); return; }
                using (var context = new QLNhaSachEntities())
                {
                    if (context.NhaCungCap.Any(x => x.MaNCC == MaNCC)) { MessageBox.Show("Mã NCC đã tồn tại!"); return; }
                    var newNcc = new NhaCungCap { MaNCC = MaNCC, TenNCC = TenNCC, DiaChi = DiaChiNCC, SoDienThoai = SoDienThoaiNCC, Email = EmailNCC };
                    context.NhaCungCap.Add(newNcc);
                    context.SaveChanges();
                    LoadData();
                    MessageBox.Show("Thêm thành công!");
                }
            });

            UpdateNCCCommand = new RelayCommand(o => {
                if (SelectedNhaCungCap == null) { MessageBox.Show("Vui lòng chọn Nhà cung cấp cần sửa!"); return; }
                if (string.IsNullOrWhiteSpace(TenNCC)) { MessageBox.Show("Tên NCC không được trống!"); return; }
                using (var context = new QLNhaSachEntities())
                {
                    var ncc = context.NhaCungCap.Find(SelectedNhaCungCap.MaNCC);
                    if (ncc != null)
                    {
                        ncc.TenNCC = TenNCC;
                        ncc.DiaChi = DiaChiNCC;
                        ncc.SoDienThoai = SoDienThoaiNCC;
                        ncc.Email = EmailNCC;
                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show("Sửa thành công!");
                    }
                }
            });

            DeleteNCCCommand = new RelayCommand(o => {
                if (SelectedNhaCungCap == null) { MessageBox.Show("Vui lòng chọn Nhà cung cấp cần xóa!"); return; }
                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    using (var context = new QLNhaSachEntities())
                    {
                        var ncc = context.NhaCungCap.Find(SelectedNhaCungCap.MaNCC);
                        if (ncc != null)
                        {
                            if (context.SanPham.Any(x => x.MaNCC == ncc.MaNCC))
                            {
                                MessageBox.Show("Không thể xóa do đã có sản phẩm thuộc NCC này!");
                                return;
                            }
                            context.NhaCungCap.Remove(ncc);
                            context.SaveChanges();
                            LoadData();
                        }
                    }
                }
            });
        }

        private void LoadData()
        {
            using (var context = new QLNhaSachEntities())
            {
                DanhSachLoaiSanPham = new ObservableCollection<LoaiSanPham>(context.LoaiSanPham.ToList());
                DanhSachNhaCungCap = new ObservableCollection<NhaCungCap>(context.NhaCungCap.ToList());
            }
        }
    }
}
