# Phần Mềm Quản Lý Nhà Sách (C# WPF + EF6 + Crystal Reports)

Đồ án học phần **Công nghệ .NET (Nhóm 6)** — HUIT.

## Nâng cấp v2 (Chuẩn kỹ sư & Ràng buộc chặt)
- Dọn sạch cảnh báo biên dịch (`0 Error(s), 0 Warning(s)`) và loại bỏ rò rỉ `DbContext` bằng `using`.
- Bọc thanh toán bán hàng và nhập kho trong **`Database.BeginTransaction()`**, kiểm tra tồn kho trực tiếp tại DB chống âm kho.
- **Cảnh báo & xác nhận:** cảnh báo bán lỗ (`GiaBan < GiaNhap`), tồn kho thấp `<= 5`, đơn giá nhập `0₫`, mật khẩu mặc định `"123456"`, xác nhận trước khi xóa/hủy giỏ.
- Kiểm tra Regex SĐT, username (3–30 ký tự không khoảng trắng), độ tuổi nhân viên (16–75), năm xuất bản hợp lệ.
- Làm mới giao diện sang bảng màu **Midnight Slate (`#0F172A`) + Sky Accent (`#38BDF8`)**.