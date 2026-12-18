# Website Quảng bá Du lịch Nha Trang

> **Đồ án Cơ sở Ngành Công nghệ Thông tin** — Cổng thông tin quảng bá các địa điểm du lịch Nha Trang theo phong cách editorial du lịch (`vietnam.travel`) và trang quản trị nội dung (Admin), xây dựng trên **ASP.NET MVC 5**, **Entity Framework 6** và **Microsoft SQL Server**.

---

## 1. Tính năng & Công nghệ nổi bật

- **Backend:** C# (.NET Framework 4.8) — **ASP.NET MVC 5** + **Entity Framework 6**
- **Cơ sở dữ liệu:** **Microsoft SQL Server** chuẩn hóa 3NF gồm 3 bảng cốt lõi (`Users`, `Categories`, `Places`), đầy đủ khóa chính, khóa ngoại (`FK_Places_Categories`), ràng buộc duy nhất (`UQ_Categories_Name`, `UQ_Users_Username`) và Non-Clustered Index (`IX_Places_CategoryId`)
- **Frontend:** HTML5, CSS3 Responsive (`Playfair Display` + `Be Vietnam Pro`), JavaScript — thiết kế editorial trực quan với **đúng 30 địa điểm du lịch Nha Trang nổi tiếng theo danh sách Vinpearl** sử dụng **121 ảnh chụp thực tế** lưu cục bộ tại `src/NhaTrangTravel/Content/images/` (1 ảnh Hero, 30 ảnh thumbnail, 90 ảnh tư liệu đa góc nhìn + Lightbox chuyển ảnh, mục lục nhảy nhanh, thông tin nhanh kính mờ, khối ảnh-chữ đè ảnh, lịch trình gợi ý 3 chặng, sự kiện kính mờ, ẩm thực & kinh nghiệm tham quan)
- **Thuật toán cốt lõi tự cài đặt (`PlaceAlgorithms.cs`):**
  - `LinearSearchByKeyword`: tìm kiếm địa điểm theo từ khóa trên tên và địa chỉ
  - `BinarySearchById`: tìm kiếm nhị phân theo `PlaceId` trên danh sách đã sắp xếp ($O(\log n)$)
  - `MergeSort`: sắp xếp ổn định ($O(n \log n)$) theo mới nhất / tên A–Z / Z–A, đối chứng trực tiếp với `LINQ` và `Array.BinarySearch`
- **Bảo mật & Phân quyền:**
  - Mật khẩu băm bằng **PBKDF2-SHA256** (`10.000` vòng lặp + salt 16 byte trong `PasswordHasher.cs`)
  - Bộ lọc phân quyền **`[AdminAuthorize]`** bảo vệ toàn bộ Controller quản trị
  - Chống tấn công CSRF bằng **`[ValidateAntiForgeryToken]`** trên mọi action `[HttpPost]` nhạy cảm và kiểm tra URL ảnh an toàn chống XSS (`javascript:`)

---

## 2. Giao diện thực tế của Website

### 2.1. Giao diện Du khách (Desktop)

**Trang chủ Editorial — Hero toàn cảnh vịnh Nha Trang, Bento Grid 5 điểm đến biểu tượng & Trải nghiệm:**
![Trang chủ Website Du lịch Nha Trang](docs/screenshots/01_TrangChu_NhaTrangTravel.png)

**Trang Danh sách, Lọc nhanh theo danh mục, Tìm kiếm & Phân trang (30 địa điểm / 5 trang):**
![Trang Danh sách và Tìm kiếm Địa điểm](docs/screenshots/02_DanhSach_TimKiem_NhaTrangTravel.png)

**Trang Chi tiết Bài viết phong cách Tạp chí Du lịch (Hero Cover chữ đè ảnh + Thông tin nhanh kính mờ, Story Overlay Banner chữ đè ảnh giữa bài, Bento Gallery + Lightbox, Lịch trình 3 chặng & Sự kiện kính mờ trên nền ảnh):**
![Trang Chi tiết Địa điểm Du lịch](docs/screenshots/03_ChiTiet_DiaDiem_NhaTrangTravel.png)

![Khối Story Overlay chữ đè ảnh tự nhiên](docs/screenshots/03b_ChiTiet_ThuVienAnh_SuKien.png)

![Sự kiện kính mờ trên nền ảnh và Ẩm thực - Kinh nghiệm](docs/screenshots/03c_ChiTiet_SuKien_KinhMo.png)

### 2.2. Giao diện Responsive trên Điện thoại (`390×844`)

| Trang chủ & Menu Mobile (`#navToggle`) | Trang Danh sách, Bộ lọc & Chip trên Mobile |
| :---: | :---: |
| ![Mobile Responsive Trang chủ](docs/screenshots/09_Mobile_Responsive_TrangChu.png) | ![Mobile Responsive Danh sách](docs/screenshots/10_Mobile_Responsive_DanhSach.png) |

### 2.3. Giao diện Quản trị & Kiểm thử Bảo mật (Admin)

| Quản lý Địa điểm (`/Admin/Places`) | Chặn dữ liệu sai & URL `javascript:` |
| :---: | :---: |
| ![Quản lý Địa điểm Admin](docs/screenshots/05_Admin_QuanLy_DiaDiem.png) | ![Validation và chặn URL không hợp lệ](docs/screenshots/06_Admin_Validation_LoiNhapLieu.png) |
| **Quản lý Danh mục (`/Admin/Categories`)** | **Chặn xóa ràng buộc khóa ngoại (`FK_Places_Categories`)** |
| ![Quản lý Danh mục Admin](docs/screenshots/07_Admin_QuanLy_DanhMuc.png) | ![Chặn xóa danh mục đang có địa điểm](docs/screenshots/08_Admin_ChanXoa_KhoaNgoai.png) |

---

## 3. Kiến trúc & Sơ đồ thiết kế

Toàn bộ sơ đồ thiết kế (`.drawio` và `.png`) được lưu trong thư mục [`docs/diagrams/`](docs/diagrams/):

- **Kiến trúc MVC:** [`KienTruc_MVC_DuLichNhaTrang.png`](docs/diagrams/KienTruc_MVC_DuLichNhaTrang.png)
- **ERD (3 bảng chuẩn 3NF):** [`ERD_DuLichNhaTrang.png`](docs/diagrams/ERD_DuLichNhaTrang.png)
- **Use Case & Class Diagram:** [`UseCase_DuLichNhaTrang.png`](docs/diagrams/UseCase_DuLichNhaTrang.png) &bull; [`ClassDiagram_DuLichNhaTrang.png`](docs/diagrams/ClassDiagram_DuLichNhaTrang.png)
- **Sequence & Phân tích cấu trúc:** [`Sequence_DuKhach_DuLichNhaTrang.png`](docs/diagrams/Sequence_DuKhach_DuLichNhaTrang.png) &bull; [`Sequence_Admin_DuLichNhaTrang.png`](docs/diagrams/Sequence_Admin_DuLichNhaTrang.png) &bull; [`BFD_DuLichNhaTrang.png`](docs/diagrams/BFD_DuLichNhaTrang.png) &bull; [`DFD_Muc0_DuLichNhaTrang.png`](docs/diagrams/DFD_Muc0_DuLichNhaTrang.png)

---

## 4. Cấu trúc thư mục

```text
DACSNganh/
├── database/                         # Script SQL Server (tạo bảng, index, 30 địa điểm theo Vinpearl)
│   ├── 01_CreateSchema.sql
│   └── 02_SeedData.sql
├── docs/
│   ├── BienBan_KiemThu_QuanTri_Va_BaoMat.md  # Biên bản kiểm thử Unit Test & E2E (TC01–TC14)
│   ├── ChuanBi_BaoCao_Thay_15_12.md          # Đề cương demo & vấn đáp GVHD
│   ├── diagrams/                             # Sơ đồ UML, ERD, DFD, BFD, MVC (.drawio & .png)
│   ├── screenshots/                          # Ảnh chụp thực tế Desktop, Mobile & Admin
│   ├── tuan-01/                              # Tài liệu lý thuyết, độ phức tạp & thuật toán
│   ├── tuan-02/                              # Tài liệu mô hình PTTKHTTT
│   └── tuan-03-05/                           # Báo cáo tiến độ cài đặt
├── src/
│   ├── NhaTrangTravel.sln            # Solution chính
│   ├── NhaTrangTravel/               # Ứng dụng Web ASP.NET MVC 5
│   │   ├── Algorithms/               # PlaceAlgorithms.cs (LinearSearch, BinarySearch, MergeSort)
│   │   ├── App_Start/                # Cấu hình Route và Filter
│   │   ├── Content/                  # site.css & 121 ảnh thực tế (hero, 30 places/*.jpg, 90 gallery/*/*.jpg)
│   │   ├── Controllers/              # Home, Places, Account, AdminPlaces, AdminCategories
│   │   ├── Data/                     # NhaTrangTravelDbContext (Entity Framework 6)
│   │   ├── Models/                   # User, Category, Place, LoginViewModel, PlaceListViewModel, PlaceDetailViewModel
│   │   ├── Scripts/                  # site.js (menu mobile & header scroll)
│   │   ├── Security/                 # PasswordHasher (PBKDF2) & AdminAuthorizeAttribute
│   │   └── Views/                    # Razor Views (.cshtml)
│   └── NhaTrangTravel.Tests/         # 10 Unit Test (Thuật toán, PBKDF2, Phân quyền, CSRF, Validation)
├── AGENTS.md                         # Quy ước dự án và chuẩn đầu ra (CLOs)
└── README.md
```

---

## 5. Yêu cầu môi trường

- Windows 10/11
- Visual Studio 2022/2026 (workload **ASP.NET and web development**, **.NET Framework 4.8 Targeting Pack**)
- Microsoft SQL Server (mặc định dùng instance `.\SQLEXPRESS`)

---

## 6. Hướng dẫn cài đặt & chạy dự án

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
Mở PowerShell tại thư mục gốc dự án và chạy lần lượt 2 script (hoặc chạy trực tiếp trong SSMS):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i database\01_CreateSchema.sql
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i database\02_SeedData.sql
```

*(Nếu dùng instance SQL Server khác, cập nhật `connectionStrings` trong `src/NhaTrangTravel/Web.config`.)*

### Bước 2: Mở và chạy bằng Visual Studio
1. Mở file `src/NhaTrangTravel.sln` bằng Visual Studio.
2. Restore NuGet packages (Visual Studio tự động thực hiện khi build).
3. Nhấn **F5** hoặc **Ctrl + F5** để chạy website trên IIS Express.

### Hoặc Build & Chạy Kiểm thử bằng dòng lệnh (MSBuild / VSTest)
```powershell
MSBuild.exe src\NhaTrangTravel.sln /t:Restore /p:Configuration=Debug
MSBuild.exe src\NhaTrangTravel.sln /p:Configuration=Debug
vstest.console.exe src\NhaTrangTravel.Tests\bin\Debug\net48\NhaTrangTravel.Tests.dll
```

---

## 7. Kết quả kiểm thử

- **Unit Test (`NhaTrangTravel.Tests`):** **`10/10 Passed`** (Thuật toán `PlaceAlgorithms`, `PasswordHasher` PBKDF2, `[AdminAuthorize]`, `[ValidateAntiForgeryToken]`, `Validator` Model).
- **Kiểm thử E2E & Responsive (`TC01`–`TC14`):** **`14/14 Pass`** trên Desktop (`1280×800`) và Mobile (`390×844`). Xem chi tiết tại [`docs/BienBan_KiemThu_QuanTri_Va_BaoMat.md`](docs/BienBan_KiemThu_QuanTri_Va_BaoMat.md).

---

## 8. Tài khoản quản trị mẫu

- **Tên đăng nhập:** `admin`
- **Mật khẩu:** `Admin@123`
