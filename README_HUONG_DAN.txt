LAB2WEBBANHANG - HƯỚNG DẪN CHẠY (BÀI 3 + BÀI 4)

YÊU CẦU
- .NET 10 SDK
- SQL Server Express (.\SQLEXPRESS). Đổi máy chủ khác tại ConnectionStrings trong appsettings.json.
- Công cụ EF (nếu cần tạo migration): dotnet tool install --global dotnet-ef
- Internet để tải Bootstrap/jQuery từ CDN.
- Nếu Windows báo "An Application Control policy has blocked this file" (0x800711C7):
  Smart App Control đang chặn file DLL tự build.

CHẠY
1. Mở terminal tại thư mục Lab2WebBanHang.
2. Đặt mật khẩu admin mẫu (chỉ làm một lần trên mỗi máy):
   dotnet user-secrets set "Seed:AdminPassword" "<mật khẩu của bạn>"
   Mật khẩu cần tối thiểu 6 ký tự, có chữ hoa, chữ thường và chữ số.
3. dotnet run --launch-profile http
4. Mở http://localhost:5080
Ứng dụng tự chạy migration và tạo vai trò khi khởi động.

TÀI KHOẢN
- Admin: admin@webbanhang.com, mật khẩu là giá trị Seed:AdminPassword (chỉ tạo ở môi trường Development).
- Khách: tự đăng ký, được gán vai trò Customer.
- Nhân viên: Admin đổi vai trò của một tài khoản thành Employee tại Quản trị > Quản lý người dùng.

PHÂN QUYỀN
Chức năng                                   Khách  Customer  Employee  Admin
Xem, lọc, chi tiết sản phẩm                   x       x         x        x
Đăng ký, đăng nhập, quên mật khẩu             x
Quản lý tài khoản                                     x         x        x
Đơn hàng (trang giữ chỗ, làm ở Bài 5)                           x        x
Sản phẩm, thùng rác, danh mục, người dùng                                x

EMAIL (XÁC NHẬN TÀI KHOẢN, ĐẶT LẠI MẬT KHẨU)
Chưa cấu hình SMTP: khi chạy Development, trang "Xác nhận đăng ký" có sẵn link xác nhận;
các email khác (đặt lại mật khẩu, đổi email) được ghi ra cửa sổ console.
Gửi email thật:
   dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
   dotnet user-secrets set "Smtp:Username" "<gmail>"
   dotnet user-secrets set "Smtp:Password" "<App Password>"
   dotnet user-secrets set "Smtp:FromEmail" "<gmail>"

ĐĂNG NHẬP GOOGLE (tùy chọn, nút chỉ hiện khi đã cấu hình)
   dotnet user-secrets set "Authentication:Google:ClientId" "..."
   dotnet user-secrets set "Authentication:Google:ClientSecret" "..."
Redirect URI khai báo trên Google Cloud: http://localhost:5080/signin-google

KỊCH BẢN KIỂM THỬ
1. Đăng ký tài khoản mới, bấm link xác nhận, đăng nhập.
2. Dùng tài khoản đó mở /Admin/Product: bị từ chối.
3. Đăng nhập admin, thêm sản phẩm kèm ảnh đại diện và nhiều ảnh phụ.
4. Tìm theo tên, lọc theo danh mục, chuyển trang (8 sản phẩm/trang).
5. Xóa sản phẩm, vào Thùng rác để khôi phục hoặc xóa vĩnh viễn.
6. Xóa danh mục đang có sản phẩm: bị chặn.
7. Mở form sửa một sản phẩm ở hai tab, lưu tab 1 rồi tab 2: tab 2 báo dữ liệu đã bị thay đổi.
8. Admin khóa tài khoản khách: khách bị đăng xuất và không đăng nhập lại được.
