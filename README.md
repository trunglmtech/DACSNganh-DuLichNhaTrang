# Website Quảng bá Du lịch Nha Trang

Đồ án Cơ sở Ngành Công nghệ Thông tin — Xây dựng cổng thông tin giới thiệu các địa điểm du lịch Nha Trang và trang quản trị nội dung (Admin).

## 1. Công nghệ sử dụng
- **Backend:** C# (.NET Framework 4.8) — **ASP.NET MVC 5** + **Entity Framework 6**
- **Cơ sở dữ liệu:** **Microsoft SQL Server** (3 bảng chuẩn 3NF: `Users`, `Categories`, `Places`)
- **Frontend:** HTML5, CSS3 Responsive, JavaScript
- **Thuật toán cốt lõi:** `LinearSearchByKeyword`, `BinarySearchById`, `MergeSort` trong `PlaceAlgorithms.cs` (đối chứng với `LINQ` / `Array.BinarySearch`)

## 2. Cấu trúc thư mục
```text
DACSNganh/
├── database/                         # Script SQL Server (tạo bảng, index, dữ liệu mẫu)
│   ├── 01_CreateSchema.sql
│   └── 02_SeedData.sql
├── docs/                             # Báo cáo tuần và sơ đồ thiết kế (UML, ERD, DFD, BFD)
│   ├── diagrams/
│   ├── tuan-01/
│   └── tuan-02/
├── src/
│   ├── NhaTrangTravel.sln            # Solution chính
│   ├── NhaTrangTravel/               # Ứng dụng Web ASP.NET MVC 5
│   │   ├── Algorithms/               # 3 thuật toán tìm kiếm & sắp xếp tự cài
│   │   ├── App_Start/                # Cấu hình Route và Filter
│   │   ├── Content/                  # CSS Responsive
│   │   ├── Controllers/              # MVC Controllers
│   │   ├── Data/                     # Entity Framework DbContext
│   │   ├── Models/                   # Entity Models (User, Category, Place)
│   │   ├── Security/                 # Mã hóa mật khẩu PBKDF2-SHA256
│   │   └── Views/                    # Razor Views (.cshtml)
│   └── NhaTrangTravel.Tests/         # Unit Test & đối chứng hiệu năng thuật toán
├── AGENTS.md                         # Quy ước và chuẩn đầu ra (CLOs)
└── README.md
```

## 3. Yêu cầu môi trường
- Windows 10/11
- Visual Studio 2022/2026 (workload **ASP.NET and web development**, .NET Framework 4.8 Targeting Pack)
- Microsoft SQL Server (mặc định dùng instance `.\SQLEXPRESS`)

## 4. Hướng dẫn cài đặt & chạy dự án

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
Mở terminal tại thư mục gốc dự án và chạy lần lượt 2 script (hoặc mở trực tiếp trong SSMS):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i database\01_CreateSchema.sql
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i database\02_SeedData.sql
```

*(Nếu dùng instance SQL Server khác, cập nhật `connectionStrings` trong `src/NhaTrangTravel/Web.config`.)*

### Bước 2: Mở và chạy bằng Visual Studio
1. Mở file `src/NhaTrangTravel.sln` bằng Visual Studio.
2. Restore NuGet packages (Visual Studio tự động thực hiện khi build).
3. Nhấn **F5** hoặc **Ctrl + F5** để chạy website trên IIS Express.

### Hoặc Build & Test bằng dòng lệnh (MSBuild / VSTest)
```powershell
MSBuild.exe src\NhaTrangTravel.sln /t:Restore /p:Configuration=Debug
MSBuild.exe src\NhaTrangTravel.sln /p:Configuration=Debug
vstest.console.exe src\NhaTrangTravel.Tests\bin\Debug\net48\NhaTrangTravel.Tests.dll
```

## 5. Tài khoản quản trị mẫu
- **Tên đăng nhập:** `admin`
- **Mật khẩu:** `Admin@123`
