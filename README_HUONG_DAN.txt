LAB2WEBBANHANG - BAI 2: ASP.NET CORE MVC CO BAN

PHAM VI THEO TAI LIEU BAN GUI
- Khoi tao ASP.NET Core MVC tren .NET 10.
- Program.cs, middleware pipeline va routing.
- Model Product, Category va ProductFormViewModel voi Data Annotations.
- Repository Pattern va Dependency Injection.
- CRUD san pham: them, xem danh sach, xem chi tiet, sua, xoa.
- Upload anh dai dien bang IFormFile.
- Kiem tra duoi JPG/JPEG/PNG/WEBP, dung luong toi da 2 MB va chu ky file.
- Dinh dang gia tien VND.
- Form validation phia client va server.
- Giao dien danh sach, form them/sua va trang chi tiet theo cac hinh minh hoa.

YEU CAU MOI TRUONG
- Windows 10/11
- .NET 10 SDK
- VS Code hoac Visual Studio 2026
- Ket noi Internet de tai cac thu vien Bootstrap/jQuery tu CDN.

CHAY BANG VS CODE
1. Giai nen Lab2WebBanHang.zip.
2. Mo VS Code -> File -> Open Folder -> chon thu muc Lab2WebBanHang.
3. Mo Terminal -> New Terminal.
4. Kiem tra SDK:
   dotnet --version
   Ket qua can la 10.0.x.
5. Cai/restore package:
   dotnet restore
6. Build:
   dotnet build
7. Chay:
   dotnet run --launch-profile http
8. Mo trinh duyet:
   http://localhost:5080

CHAY BANG VISUAL STUDIO
1. Mo file Lab2WebBanHang.csproj.
2. Cho restore va build.
3. Chon profile http, nhan Ctrl+F5 hoac F5.
4. Neu Visual Studio khong tu mo trinh duyet, vao http://localhost:5080.

KIEM THU THEO HINH 2.2, 2.3, 2.5
1. Mo /Product.
   Danh sach ban dau gom Laptop Dell Inspiron, iPhone 16, Tai nghe Bluetooth.
2. Bam '+ Them san pham'.
3. De trong Ten san pham -> bam Luu.
   Ket qua mong doi: 'Vui long nhap ten san pham'.
4. Nhap:
   Ten san pham: Bàn phím cơ AKKO
   Giá: 1250000
   Mô tả: Bàn phím cơ, đèn nền RGB
   Danh mục: Laptop (hoac danh muc phu hop trong dropdown)
   Anh: chon JPG/JPEG/PNG/WEBP neu co.
5. Bam Luu.
   Ket qua: danh sach co them Bàn phím cơ AKKO va thong bao them thanh cong.
6. Bam Xem.
   Ket qua: trang chi tiet hien ten, gia, mo ta va anh da upload.
7. Thu Sua va Xoa de kiem tra CRUD.
8. Mo menu Danh muc de them/sua/xoa danh muc. Thu xoa danh muc dang co san pham: he thong phai tu choi.
9. Thu chon nhieu anh phu; trang chi tiet se hien thi carousel.
10. Xem Output/Terminal de thay log request va canh bao neu request vuot 500 ms.
8. Thu upload file .txt hoac anh lon hon 2 MB.
   Ket qua: hien thong bao loi, khong luu file.

LUU Y DUNG THEO BAI THUC HANH
- Repository dang la Mock Data Singleton, du lieu nam trong RAM.
- Khi tat va mo lai ung dung, san pham vua them/sua/xoa se tro ve du lieu mau.
- Day la hanh vi tai lieu quy dinh o muc 2.3.6; chua phai bai co SQL Server.
- Anh upload duoc luu tai wwwroot/images.
- MapStaticAssets() phuc vu file tinh co san luc build; UseStaticFiles() phuc vu ca anh upload phat sinh khi chay.
- Neu may bao khong tim thay SDK 10.0, can cai .NET 10 SDK truoc.
- Neu loi HTTPS certificate, chay: dotnet dev-certs https --trust
