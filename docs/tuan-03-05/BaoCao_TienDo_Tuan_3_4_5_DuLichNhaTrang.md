# BÁO CÁO TIẾN ĐỘ ĐỒ ÁN CƠ SỞ NGÀNH
## TUẦN 3: DỰNG NỀN TẢNG — TUẦN 4: CHỨC NĂNG DU KHÁCH — TUẦN 5: QUẢN TRỊ & BẢO MẬT

---

### THÔNG TIN CHUNG
- **Tên đề tài:** Xây dựng Website Quảng bá Du lịch Nha Trang
- **Sinh viên thực hiện:** Lê Minh Trung
- **Giai đoạn báo cáo:** Tuần 3, Tuần 4 và Tuần 5 (trên tổng kế hoạch 8 tuần)
- **Ngày báo cáo:** 09/12/2026
- **Kho lưu trữ GitHub:** `https://github.com/trunglmtech/DACSNganh-DuLichNhaTrang` (nhánh `main`)
- **Công nghệ sử dụng:** Microsoft SQL Server, ASP.NET MVC 5 (.NET Framework 4.8), Entity Framework 6, HTML5/CSS3 Responsive, JavaScript, Git/GitHub.

---

## PHẦN I. TỔNG HỢP TIẾN ĐỘ 8 TUẦN & LỊCH SỬ GIT

### 1.1. Bảng theo dõi tiến độ 8 tuần

| Tuần | Giai đoạn | Nội dung công việc chính | Trạng thái |
| :-: | :--- | :--- | :---: |
| Tuần 1 | Khảo sát & Yêu cầu | Chốt đề tài, mục tiêu, tác nhân, 3 thuật toán tự cài và phân tích độ phức tạp | Hoàn thành |
| Tuần 2 | Phân tích & Thiết kế | Vẽ Use Case, BFD, DFD mức 0, Class Diagram, Sequence Diagram, ERD 3NF | Hoàn thành |
| Tuần 3 | Dựng nền tảng | Tạo Solution MVC 5, script CSDL SQL Server (`NhaTrangTravel_DACS`), Models, `PasswordHasher`, `PlaceAlgorithms`, cấu hình UTF-8 | **Hoàn thành** |
| Tuần 4 | Chức năng chính 1 | Xây dựng luồng Du khách (`HomeController`, `PlacesController`): Danh sách, lọc danh mục, tìm kiếm, sắp xếp, phân trang, chi tiết | **Hoàn thành** |
| Tuần 5 | Chức năng chính 2 | Xây dựng luồng Quản trị (`AccountController`, `AdminPlacesController`, `AdminCategoriesController`): Đăng nhập, phân quyền, CRUD, bảo mật & kiểm tra FK | **Hoàn thành** |
| Tuần 6 | Hoàn thiện giao diện | Bổ sung ảnh địa điểm cục bộ (`Content/images/`), tối ưu UI/UX Responsive trên di động, kiểm tra nhập liệu | Kế hoạch |
| Tuần 7 | Kiểm thử & Sửa lỗi | Lập bảng Test Case đầy đủ theo CLO3 (hợp lệ, dữ liệu sai, truy cập trái phép), rà soát và sửa lỗi | Kế hoạch |
| Tuần 8 | Triển khai & Báo cáo | Hoàn thiện báo cáo tổng kết đồ án, hướng dẫn cài đặt & sử dụng, chuẩn bị slide bảo vệ | Kế hoạch |

### 1.2. Lịch sử Commit thực tế (Tuần 3 – Tuần 5)

| Commit | Thông điệp commit | Phạm vi thay đổi |
| :---: | :--- | :--- |
| `6fad659` | `feat: khởi tạo cấu trúc dự án ASP.NET MVC 5, CSDL SQL Server và thuật toán cốt lõi` | Tạo `README.md`, `database/` (2 script SQL), `src/NhaTrangTravel.sln`, project Web MVC 5 và project Unit Test (27 file) |
| `db71d99` | `fix: cấu hình UTF-8 (fileEncoding và CodePage 65001) khắc phục lỗi font tiếng Việt` | Bổ sung `fileEncoding="utf-8"` trong `Web.config`, `<CodePage>65001</CodePage>` trong `.csproj` (3 file) |
| `58c5fae` | `feat: xây dựng chức năng Du khách (Danh sách, Lọc, Tìm kiếm, Chi tiết)` | Tạo `PlacesController`, `PlaceListViewModel`, Views `Places/Index`, `Places/Details`, cập nhật `Home/Index`, `_Layout`, `site.js`, `site.css` (9 file) |
| `604d340` | `feat: xây dựng chức năng Quản trị Admin (Đăng nhập, Phân quyền, CRUD Địa điểm & Danh mục)` | Tạo `AdminAuthorizeAttribute`, `LoginViewModel`, `AccountController`, `AdminPlacesController`, `AdminCategoriesController`, 9 Razor Views quản trị & đăng nhập, cấu hình Forms Auth & Route (19 file) |

---

## PHẦN II. KẾT QUẢ TUẦN 3 — DỰNG NỀN TẢNG & CƠ SỞ DỮ LIỆU

### 2.1. Tổ chức cấu trúc dự án gọn sạch
- `database/`: Chứa các script T-SQL idempotent khởi tạo lược đồ và dữ liệu mẫu.
- `docs/`: Chứa báo cáo tuần và bộ sơ đồ thiết kế (`.drawio` và `.png`).
- `src/NhaTrangTravel.sln`: Gồm 2 project tách biệt:
  - `NhaTrangTravel`: Ứng dụng Web ASP.NET MVC 5 (.NET Framework 4.8) dùng `PackageReference` (`Microsoft.AspNet.Mvc` 5.3.0, `EntityFramework` 6.5.1).
  - `NhaTrangTravel.Tests`: Project Unit Test (`MSTest`) đối chứng thuật toán và kiểm tra hàm băm mật khẩu.

### 2.2. Cơ sở dữ liệu SQL Server (`NhaTrangTravel_DACS`)
Thiết kế giữ đúng **3 bảng cốt lõi đạt chuẩn 3NF** theo `database/01_CreateSchema.sql` và dữ liệu mẫu trong `database/02_SeedData.sql`:

| Bảng | Khóa chính (PK) | Khóa ngoại (FK) | Ràng buộc toàn vẹn & Index | Dữ liệu mẫu |
| :--- | :--- | :--- | :--- | :---: |
| `Users` | `PK_Users` (`UserId`, `CLUSTERED`) | — | `UQ_Users_Username` (`Username`), `CK_Users_Role` (`Role IN (N'Admin')`), `DF_Users_Role` | 1 tài khoản (`admin`) |
| `Categories` | `PK_Categories` (`CategoryId`, `CLUSTERED`) | — | `UQ_Categories_Name` (`CategoryName`) | 5 danh mục |
| `Places` | `PK_Places` (`PlaceId`, `CLUSTERED`) | `FK_Places_Categories` (`CategoryId -> Categories.CategoryId`, `ON DELETE NO_ACTION`) | `DF_Places_CreatedAt`, `IX_Places_CategoryId` (`NONCLUSTERED`), `IX_Places_PlaceName` (`NONCLUSTERED`) | 10 địa điểm |

### 2.3. Chuẩn hóa UTF-8 toàn ứng dụng
Khi chạy thử trên IIS Express phát hiện lỗi hiển thị tiếng Việt ở Razor View (`.cshtml`) do thiếu khai báo bảng mã nguồn. Đã khắc phục triệt để bằng cách bổ sung `fileEncoding="utf-8"` vào thẻ `<globalization>` trong `src/NhaTrangTravel/Web.config` và `<CodePage>65001</CodePage>` vào `NhaTrangTravel.csproj`.

### 2.4. Cài đặt và đối chứng 3 thuật toán cốt lõi (`PlaceAlgorithms.cs`)
Cả 3 thuật toán tự cài bằng C# thuần trong `Algorithms/PlaceAlgorithms.cs` đã được kiểm thử đúng đắn 100% so với thư viện chuẩn `.NET / LINQ` và đo thời gian chạy thực tế bằng `System.Diagnostics.Stopwatch` trên tập dữ liệu giả lập:

| Kích thước ($n$) | `LinearSearchByKeyword` vs `LINQ Where` | `BinarySearchById` vs `Array.BinarySearch` | `MergeSort` vs `LINQ OrderBy` |
| :---: | :--- | :--- | :--- |
| $n = 100$ | 0.1860 ms vs 0.3598 ms | 0.0006 ms vs 0.0011 ms | 0.0880 ms vs 0.0815 ms |
| $n = 1.000$ | 1.4418 ms vs 1.4128 ms | 0.0004 ms vs 0.0006 ms | 0.3734 ms vs 0.3001 ms |
| $n = 10.000$ | 15.0350 ms vs 14.6391 ms | 0.0005 ms vs 0.0010 ms | 5.9769 ms vs 4.4740 ms |

---

## PHẦN III. KẾT QUẢ TUẦN 4 — CHỨC NĂNG DU KHÁCH

Hoàn thiện luồng tra cứu cho Du khách khớp với các Use Case `UC01–UC04` và biểu đồ tuần tự `Sequence_DuKhach`:
- **Trang chủ (`HomeController.Index`):** Hiển thị 5 danh mục nổi bật (liên kết lọc nhanh), thanh tìm kiếm nhanh ở Hero và danh sách địa điểm sắp xếp mới nhất bằng `PlaceAlgorithms.MergeSort`.
- **Trang danh sách, lọc & tìm kiếm (`PlacesController.Index`, `PlaceListViewModel`):**
  - Lọc theo `CategoryId` trực tiếp tại SQL Server (tận dụng Non-Clustered Index `IX_Places_CategoryId`) kèm `.Include(p => p.Category)` tránh N+1 query.
  - Tìm kiếm từ khóa không phân biệt hoa/thường trên tên và địa chỉ bằng `PlaceAlgorithms.LinearSearchByKeyword`.
  - Sắp xếp theo 3 tùy chọn (`Mới nhất`, `Tên A - Z`, `Tên Z - A`) bằng `PlaceAlgorithms.MergeSort` (ổn định).
  - Phân trang (`PageSize = 6`) giữ nguyên tham số lọc/tìm kiếm/sắp xếp.
- **Trang chi tiết địa điểm (`PlacesController.Details`):**
  - Kiểm tra tham số `id` (`400 Bad Request` nếu không hợp lệ, `404 Not Found` nếu không tìm thấy).
  - Tra cứu địa điểm bằng `PlaceAlgorithms.BinarySearchById` trên danh sách đã sắp xếp theo `PlaceId`, kèm gợi ý tối đa 3 địa điểm cùng danh mục.
- **Giao diện Responsive:** HTML5 ngữ nghĩa (`<header>`, `<nav>`, `<main>`, `<section>`, `<article>`, `<footer>`), CSS3 Flexbox/Grid (`@media max-width: 900px` và `600px`) và JavaScript thuần `Scripts/site.js` cho menu di động.

---

## PHẦN IV. KẾT QUẢ TUẦN 5 — QUẢN TRỊ ADMIN & BẢO MẬT

Hoàn thiện khu vực Quản trị (`UC05–UC07` và `Sequence_Admin`) với các cơ chế bảo mật và toàn vẹn dữ liệu chặt chẽ:

| Hạng mục bảo mật / Toàn vẹn | Cách cài đặt trong mã nguồn | Mục đích |
| :--- | :--- | :--- |
| Băm mật khẩu | `PasswordHasher.cs` dùng PBKDF2-SHA256 (16-byte salt, 10.000 vòng, so sánh hằng thời gian) | Không lưu mật khẩu plain-text trong CSDL |
| Cookie & Session | `FormsAuthentication` trong `Web.config` kèm `<httpCookies httpOnlyCookies="true" />` | Ngăn JavaScript đọc cookie xác thực |
| Phân quyền Admin | `[AdminAuthorize]` đặt ở cấp class trên `AdminPlacesController` và `AdminCategoriesController` | Chặn tuyệt đối truy cập trái phép, kiểm tra lại `Role == "Admin"` từ DB nếu Session hết hạn |
| Chống CSRF | `[ValidateAntiForgeryToken]` trên mọi action `POST` (kể cả `Logout`) và `@Html.AntiForgeryToken()` trong View | Ngăn giả mạo yêu cầu từ trang web khác |
| Chống Over-posting & XSS | `[Bind(Include = "...")]` (không bind PK/`CreatedAt`); `IsSafeImageUrl` chỉ nhận `http://`, `https://`, `/` | Ngăn sửa khóa chính và chèn link `javascript:` |
| Chống Open Redirect & Enum | Kiểm tra `Url.IsLocalUrl(returnUrl)` sau đăng nhập; báo lỗi chung khi sai tài khoản/mật khẩu | Không chuyển hướng ra ngoài và không lộ tên đăng nhập |
| Toàn vẹn Khóa ngoại & `UNIQUE` | Kiểm tra `CategoryId` tồn tại khi thêm/sửa địa điểm; kiểm tra trùng `CategoryName`; chặn xóa danh mục nếu còn địa điểm tham chiếu (`FK_Places_Categories`) | Tránh lỗi vi phạm ràng buộc DB và bảo toàn dữ liệu |
| Transaction ACID | Mọi thao tác Thêm/Sửa/Xóa đều bọc trong `_db.Database.BeginTransaction()` và `tx.Commit()` | Đảm bảo tính nguyên tử (Atomicity) khi ghi CSDL |

### Kết quả kiểm thử thực tế đã chạy sau khi hoàn thành
1. **Unit Test (`vstest.console.exe`):** `6/6` test **Passed** (`PlaceAlgorithmsTests`: 4 test, `PasswordHasherTests`: 2 test).
2. **Kiểm thử luồng Du khách trên IIS Express (`http://localhost:54321/`):**
   - `GET /` (`200`), `GET /Places` (`200`), `GET /Places?page=2` (`200`), `GET /Places?keyword=Ponagar` (`200`), `GET /Places?categoryId=1&sortBy=name_asc` (`200`), `GET /Places/Details/1` (`200`), `GET /Places/Details/9999` (`404`).
3. **Kiểm thử Bảo mật & CRUD Admin trên IIS Express:**
   - Truy cập `/Admin/Places` và `/Admin/Categories` khi chưa đăng nhập → bị chặn `302` về `/Account/Login`.
   - Đăng nhập sai mật khẩu → trả `200`, hiển thị thông báo lỗi, không cấp cookie `.ASPXAUTH`.
   - Đăng nhập đúng (`admin` / `Admin@123`) → cấp cookie `.ASPXAUTH` (`HttpOnly=True`), truy cập thành công `/Admin/Places` (`200`) và `/Admin/Categories` (`200`).
   - Gửi `POST /Admin/Places/Create` thiếu token CSRF → bị từ chối (`500`).
   - Gửi `POST /Admin/Categories/Delete/1` (danh mục đang có địa điểm) → bị chặn xóa, giữ nguyên dữ liệu.
   - Thực hiện đủ vòng đời `Create → Edit → Delete` địa điểm thử nghiệm → CSDL `NhaTrangTravel_DACS` trở về nguyên vẹn (`Users=1`, `Categories=5`, `Places=10`).
   - `POST /Account/Logout` → đăng xuất thành công; truy cập lại `/Admin/Places` bị chặn về `/Account/Login`.

---

## PHẦN V. ĐỐI CHIẾU ÁP DỤNG 6 MÔN CƠ SỞ NGÀNH

| STT | Môn Cơ sở ngành | Minh chứng cụ thể trong mã nguồn Tuần 3 – Tuần 5 |
| :-: | :--- | :--- |
| 1 | **Cơ sở dữ liệu** | 3 bảng chuẩn 3NF (`Users`, `Categories`, `Places`), đầy đủ PK/FK/`UNIQUE`/`CHECK`/Index, `.Include()` tránh N+1 query, kiểm tra FK trước khi xóa danh mục và Transaction ACID khi ghi. |
| 2 | **Cấu trúc dữ liệu & Giải thuật** | Tự cài đặt và sử dụng thật cả 3 thuật toán (`LinearSearchByKeyword`, `BinarySearchById`, `MergeSort`) trong `PlaceAlgorithms.cs`, đối chứng `LINQ`/`Array.BinarySearch` và đo `Stopwatch`. |
| 3 | **Lập trình hướng đối tượng** | Entity (`User`, `Category`, `Place`), ViewModel (`PlaceListViewModel`, `LoginViewModel`), Đóng gói, Kế thừa (`Controller`, `AuthorizeAttribute`, `DbContext`), Đa hình (`ActionResult`, `override AuthorizeCore`, `override Dispose`). |
| 4 | **Phát triển ứng dụng Web** | Đúng kiến trúc ASP.NET MVC 5 + EF 6 + Razor View, Routing `/Admin/Places/...`, Data Annotations + `ModelState.IsValid`, FormsAuth + `[AdminAuthorize]`, `[ValidateAntiForgeryToken]`, `PasswordHasher`. |
| 5 | **Thiết kế Web** | HTML5 ngữ nghĩa, CSS3 Grid/Flexbox Responsive (máy tính và điện thoại, bảng quản trị cuộn ngang), JavaScript thuần `site.js` cho menu mobile, UTF-8 chuẩn tiếng Việt. |
| 6 | **Phân tích & Thiết kế HTTT** | Mã nguồn khớp 100% toàn bộ 7 Use Case (`UC01–UC07`), ERD 3NF và 2 biểu đồ tuần tự (Du khách, Admin) đã thiết kế ở Tuần 2. |

---

## PHẦN VI. KẾ HOẠCH THỰC HIỆN TUẦN 6 – TUẦN 8

- **Tuần 6 (Hoàn thiện giao diện & Dữ liệu):** Bổ sung hình ảnh địa điểm lưu cục bộ trong `Content/images/` để demo ổn định không phụ thuộc Internet; hoàn thiện trải nghiệm Responsive trên thiết bị di động và kiểm tra dữ liệu hiển thị.
- **Tuần 7 (Kiểm thử & Sửa lỗi theo CLO3):** Lập bảng Test Case đầy đủ cho toàn bộ luồng (đăng nhập, xem danh sách/chi tiết, tìm kiếm, thêm/sửa/xóa, nhập sai dữ liệu, truy cập trái phép); kiểm thử và sửa lỗi nếu phát sinh.
- **Tuần 8 (Triển khai & Báo cáo bảo vệ):** Hoàn thiện Báo cáo tổng kết đồ án, Hướng dẫn cài đặt & sử dụng, và Slide thuyết trình bảo vệ (trọng tâm: kiến trúc MVC, thiết kế CSDL 3NF, 3 thuật toán tự cài và cơ chế phân quyền/bảo mật).
