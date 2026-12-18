# Biên bản Kiểm thử Luồng Quản trị & Bảo mật (Bước 1)

- **Dự án:** Website Quảng bá Du lịch Nha Trang (`NhaTrangTravel`)
- **Ngày thực hiện:** 16/12/2026
- **Môi trường kiểm thử:**
  - Web Server cục bộ: IIS Express (`http://localhost:54321/`, .NET Framework 4.8, ASP.NET MVC 5)
  - Cơ sở dữ liệu: SQL Server `.\SQLEXPRESS` — `NhaTrangTravel_DACS` (`1` tài khoản Admin, `5` danh mục, `10` địa điểm)
  - Công cụ kiểm thử: VSTest (`vstest.console.exe`), trình duyệt E2E trên `http://localhost:54321`, và kiểm thử HTTP `POST` kiểm tra Anti-Forgery Token.

---

## 1. Kết quả Unit Test tự động (`NhaTrangTravel.Tests`)

Chạy sau lần chỉnh sửa cuối cùng bằng `MSBuild.exe` và `vstest.console.exe` (`src\NhaTrangTravel.Tests\bin\Debug\net48\NhaTrangTravel.Tests.dll`):

- **Tổng số test:** `10`
- **Đạt (Passed):** `10/10`
- **Thời gian chạy:** `0.8625` giây

| STT | Tên Unit Test | Nhóm kiểm thử | Kết quả |
| :---: | :--- | :--- | :---: |
| 1 | `HashAndVerify_ValidAndInvalidPasswords_WorkAsExpected` | Băm PBKDF2-SHA256 & kiểm tra mật khẩu | Passed |
| 2 | `Verify_SeededAdminPasswordHash_MatchesAdmin123` | Khớp hash mẫu của tài khoản `admin` | Passed |
| 3 | `LinearSearchByKeyword_MatchesLinqWhere_AcrossNormalAndEdgeCases` | Thuật toán `LinearSearchByKeyword` vs `LINQ` | Passed |
| 4 | `BinarySearchById_MatchesArrayBinarySearch_AcrossBoundaryCases` | Thuật toán `BinarySearchById` vs `Array.BinarySearch` | Passed |
| 5 | `MergeSort_MatchesLinqOrderBy_AndPreservesStability` | Thuật toán `MergeSort` vs `LINQ OrderBy` | Passed |
| 6 | `Benchmark_CompareCustomAlgorithmsWithDotNetLibrary` | Đối chứng hiệu năng `n = 100 / 1.000 / 10.000` | Passed |
| 7 | `AdminAuthorize_BlocksAnonymousAndUnauthorizedUsers_AllowsValidAdmin` | Phân quyền `[AdminAuthorize]` | Passed |
| 8 | `AdminControllers_RequireAdminAuthorizeAttribute` | Kiểm tra gắn `[AdminAuthorize]` trên Controller | Passed |
| 9 | `SensitivePostActions_RequireValidateAntiForgeryToken` | Kiểm tra `[ValidateAntiForgeryToken]` trên 8 action `POST` | Passed |
| 10 | `ModelsValidation_RejectsInvalidInputAndAcceptsValidInput` | Validation Data Annotations của Model | Passed |

---

## 2. Bảng Test Case E2E & Bảo mật (`TC01`–`TC10`)

| Mã TC | Nhóm kiểm thử | Trường hợp kiểm thử | Đầu vào / Thao tác | Kết quả kỳ vọng | Kết quả thực tế | Trạng thái | Minh chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| TC01 | Du khách | Xem trang chủ | `GET /` | HTTP 200, hiển thị 5 danh mục & địa điểm mới nhất | HTTP 200, hiển thị đúng trang chủ công khai (cũng đã xác nhận lại sau khi đăng xuất) | Pass | [01_TrangChu_NhaTrangTravel.png](screenshots/01_TrangChu_NhaTrangTravel.png) |
| TC02 | Du khách | Lọc danh mục + sắp xếp | `GET /Places?categoryId=1&sortBy=name_asc` | HTTP 200, lọc đúng danh mục & sắp xếp A–Z | Đã kiểm tra và xác nhận kết quả hiển thị đúng | Pass | [02_DanhSach_TimKiem_NhaTrangTravel.png](screenshots/02_DanhSach_TimKiem_NhaTrangTravel.png) |
| TC03 | Du khách | Tìm kiếm từ khóa | `GET /Places?keyword=Ponagar` | HTTP 200, trả về *Tháp Bà Ponagar* | Đã kiểm tra và xác nhận kết quả chính xác | Pass | [02_DanhSach_TimKiem_NhaTrangTravel.png](screenshots/02_DanhSach_TimKiem_NhaTrangTravel.png) |
| TC04 | Du khách | Xem chi tiết hợp lệ & không tồn tại | `Details/1` và `Details/9999` | `id=1` trả 200; `id=9999` trả 404 | `id=1` hiển thị chi tiết + gợi ý; `id=9999` trả 404 | Pass | [03_ChiTiet_DiaDiem_NhaTrangTravel.png](screenshots/03_ChiTiet_DiaDiem_NhaTrangTravel.png) |
| TC05 | Quản trị | Đăng nhập sai & đúng mật khẩu | `admin / SaiMatKhau123` rồi `admin / Admin@123` | Sai: ở lại `/Account/Login` báo lỗi; Đúng: vào khu vực `/Admin/*` | Sai báo `"Tên đăng nhập hoặc mật khẩu không đúng."`; Đúng vào được `/Admin/Places` (10 địa điểm) và `/Admin/Categories` (5 danh mục) | Pass | [05_Admin_QuanLy_DiaDiem.png](screenshots/05_Admin_QuanLy_DiaDiem.png) *(Trang Login có ô mật khẩu nên ảnh chụp bị sandbox ẩn)* |
| TC06 | Quản trị | CRUD Địa điểm (`Create` → `Edit` → `Delete`) | Thêm `"Địa điểm Test Bước 1"`, sửa thành `"Địa điểm Test Bước 1 (Đã sửa)"`, rồi xóa | Lưu, cập nhật và xóa thành công trong SQL Server, bảng quay về 10 địa điểm gốc | Thêm lên 11 dòng (`#12`), sửa tên thành công, xóa thành công, bảng trở về đúng 10 địa điểm gốc | Pass | [05_Admin_QuanLy_DiaDiem.png](screenshots/05_Admin_QuanLy_DiaDiem.png) |
| TC07 | Dữ liệu sai | Bỏ trống trường bắt buộc & nhập URL `javascript:alert(1)` | Submit trống `/Admin/Places/Create`; sau đó nhập đủ thông tin nhưng `ImageUrl = "javascript:alert(1)"` | Chặn lưu, hiển thị thông báo Validation trên client/server | Submit trống bị HTML5 validation chặn ngay tại `Danh mục`; `javascript:alert(1)` bị server chặn và báo `"Đường dẫn hình ảnh phải bắt đầu bằng http://, https:// hoặc /."` | Pass | [06_Admin_Validation_LoiNhapLieu.png](screenshots/06_Admin_Validation_LoiNhapLieu.png) |
| TC08 | Ràng buộc DB | Trùng tên danh mục, CRUD danh mục rỗng & chặn xóa khóa ngoại `FK_Places_Categories` | Thêm trùng `"Biển & Đảo"`; CRUD `"Danh mục Test"`; vào xóa `"Biển & Đảo"` (đang có 3 địa điểm) | Báo lỗi trùng tên; CRUD danh mục rỗng thành công; chặn xóa danh mục đang có địa điểm | Báo `"Tên danh mục này đã tồn tại."`; CRUD danh mục rỗng thành công; trang `/Admin/Categories/Delete/1` hiển thị cảnh báo đỏ khóa ngoại `FK_Places_Categories` và ẩn nút Xác nhận xóa | Pass | [07_Admin_QuanLy_DanhMuc.png](screenshots/07_Admin_QuanLy_DanhMuc.png), [08_Admin_ChanXoa_KhoaNgoai.png](screenshots/08_Admin_ChanXoa_KhoaNgoai.png) |
| TC09 | Truy cập trái phép | Truy cập Admin khi chưa đăng nhập & sau khi Đăng xuất | `GET /Admin/Places`, `GET /Admin/Categories` trước khi login; bấm `Đăng xuất` (`POST /Account/Logout`) rồi truy cập lại `/Admin/Places` | Chặn và redirect về `/Account/Login?ReturnUrl=...`; sau khi đăng xuất quay về `/` và truy cập lại bị chặn | Redirect về `/Account/Login?ReturnUrl=%2fAdmin%2fPlaces` và `%2fAdmin%2fCategories`; sau khi đăng xuất chuyển về `/` và truy cập lại bị chặn về Login | Pass | Xác nhận trên trình duyệt E2E + Unit Test `AdminAuthorize` |
| TC10 | Chống CSRF | Gửi `POST` thiếu `__RequestVerificationToken` | `POST http://localhost:54321/Account/Login` không kèm Anti-Forgery Token | Từ chối xử lý (`HttpAntiForgeryException` / HTTP 500) | Server từ chối với HTTP `500 Internal Server Error` | Pass | Kiểm tra HTTP trực tiếp + Unit Test Reflection |

---

## 3. Lỗi phát hiện & khắc phục trong quá trình kiểm thử

1. **Khung `ValidationSummary` hiển thị hộp đỏ rỗng khi chỉ có lỗi theo trường (`ImageUrl`):**
   - **Hiện tượng:** Khi nhập `ImageUrl = "javascript:alert(1)"` trên `/Admin/Places/Create`, server trả lỗi gắn vào trường `ImageUrl`, nhưng ở đầu form vẫn xuất hiện một khung `.alert-danger` rỗng vì `@Html.ValidationSummary(true, "", new { @class = "alert alert-danger" })` luôn được render kể cả khi không có lỗi tổng quát (`ModelState[string.Empty]`).
   - **Khắc phục:**
     - Bổ sung `.validation-summary-valid { display: none; }` trong `src/NhaTrangTravel/Content/site.css`.
     - Chỉ render `@Html.ValidationSummary(true, ...)` khi `ViewData.ModelState.ContainsKey(string.Empty) && ViewData.ModelState[string.Empty].Errors.Count > 0` trong 5 view: `Views/Account/Login.cshtml`, `Views/AdminPlaces/Create.cshtml`, `Views/AdminPlaces/Edit.cshtml`, `Views/AdminCategories/Create.cshtml`, `Views/AdminCategories/Edit.cshtml`.
   - **Xác nhận lại sau sửa:** Đã kiểm tra lại cả 5 trang (`GET` sạch, đăng nhập sai vẫn hiện khung lỗi đỏ, `javascript:alert(1)` chỉ hiện lỗi dưới ô `Hình ảnh` và không còn khung rỗng), build lại thành công và chạy `10/10` Unit Test Passed; CSDL giữ nguyên dữ liệu sạch (`1` User, `5` Categories, `10` Places).

---

## 4. Kiểm thử Bước 2: UI/UX Editorial (`vietnam.travel`), Ảnh thật cục bộ & Mobile Responsive (16/12/2026)

| Mã TC | Nhóm kiểm thử | Trường hợp kiểm thử | Đầu vào / Thiết bị | Kết quả kỳ vọng | Kết quả thực tế | Trạng thái | Minh chứng |
| :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| TC11 | Dữ liệu & Ảnh thật | Cập nhật đúng 30 địa điểm theo danh sách Vinpearl với 121 ảnh chụp thực tế cục bộ | Chạy `database/02_SeedData.sql` | 30 địa điểm chuẩn danh sách Vinpearl với bài viết 4 đoạn, 0 ảnh `placehold.co`, toàn bộ 121 ảnh `.jpg` tải HTTP 200 | `TotalPlaces = 30`, `PlaceholderCount = 0`; toàn bộ 121 ảnh `.jpg` (1 Hero + 30 thumbnail + 90 ảnh tư liệu) tải HTTP 200 | Pass | [01_TrangChu_NhaTrangTravel.png](screenshots/01_TrangChu_NhaTrangTravel.png) |
| TC12 | UI/UX Editorial | Giao diện Trang chủ & Bài viết tạp chí phong cách `vietnam.travel` | Desktop `1280×800` tại `GET /` & `/Places/Details/1` | Trang chủ Bento + Hero full-bleed (nút 30 địa điểm, chip `Nhà hát Đó`); Bài viết có Hero Cover chữ đè ảnh + Glass Facts, Story Overlay Banner, Bento Gallery, Events Glass, hiệu ứng scroll reveal & Lightbox | Hiển thị đúng bố cục tạp chí, `12/12` `[data-reveal]` kích hoạt mượt, Lightbox chuyển slide `1/4 -> 2/4`, `scrollWidth = 1265px <= 1280px` | Pass | [01_TrangChu_NhaTrangTravel.png](screenshots/01_TrangChu_NhaTrangTravel.png), [03_ChiTiet_DiaDiem_NhaTrangTravel.png](screenshots/03_ChiTiet_DiaDiem_NhaTrangTravel.png) |
| TC13 | Danh sách & Chi tiết chuyên sâu | Trang `/Places` (30 địa điểm / 5 trang) & kiểm tra các địa điểm mới (*Nhà hát Đó*, *Các quán cafe view đẹp đường Trần Phú*) | Desktop `1280×800` | Phân trang 30 địa điểm (5 trang × 6 mục), toàn bộ ảnh trên 5 trang tải HTTP 200, chi tiết địa điểm mới đủ 8 phân khu & 4 ảnh tư liệu | Đã kiểm tra đủ 5/5 trang `/Places` và chi tiết *Nhà hát Đó* (`Rối Mơ`), *Các quán cafe view đẹp đường Trần Phú* (4 quán + 4 ảnh) đều HTTP 200 | Pass | [02_DanhSach_TimKiem_NhaTrangTravel.png](screenshots/02_DanhSach_TimKiem_NhaTrangTravel.png), [03b_ChiTiet_ThuVienAnh_SuKien.png](screenshots/03b_ChiTiet_ThuVienAnh_SuKien.png), [03c_ChiTiet_SuKien_KinhMo.png](screenshots/03c_ChiTiet_SuKien_KinhMo.png) |
| TC14 | Responsive Mobile | Kiểm tra thao tác & bố cục trên điện thoại | Mobile `390×844` trên `/`, `/Places`, `/Places/Details/1` | Không tràn ngang (`scrollWidth <= 390px`), menu `#navToggle` mở rõ nét, các thẻ & bộ lọc xếp 1 cột gọn gàng | Cả 3 trang đều `375px <= 390px` (không tràn ngang), bấm `#navToggle` mở `.main-nav.is-open` trên nền trắng rõ chữ, chip & nút phân trang cân đối | Pass | [09_Mobile_Responsive_TrangChu.png](screenshots/09_Mobile_Responsive_TrangChu.png), [10_Mobile_Responsive_DanhSach.png](screenshots/10_Mobile_Responsive_DanhSach.png) |

---

## 5. Kết luận & Bước tiếp theo

- **Kết luận Bước 1 & Bước 2:** Toàn bộ luồng Du khách và Quản trị, phân quyền `[AdminAuthorize]`, mã hóa `PBKDF2-SHA256`, validation đầu vào, ràng buộc khóa ngoại/duy nhất, chống CSRF, bộ 11 địa điểm với ảnh thật cục bộ, giao diện editorial `vietnam.travel` và Responsive Mobile (`390×844`) đã hoàn thiện và kiểm thử đạt **`10/10` Unit Test** và **`14/14` Test Case (`TC01`–`TC14`)**.
- **Bước tiếp theo (25/12 – 27/12 — Bước 3):** Cập nhật Báo cáo đồ án cuối kỳ với bộ ảnh giao diện mới & bảng Test Case `TC01`–`TC14`, chuẩn bị Slide thuyết trình bảo vệ và chạy thử kịch bản demo 5–7 phút.
