# BÁO CÁO TUẦN 1: TÌM HIỂU LÝ THUYẾT NỀN TẢNG & PHÂN TÍCH ĐỘ PHỨC TẠP

**Dự án:** Website Quảng bá Du lịch Nha Trang  
**Học phần:** Đồ án Cơ sở Ngành Công nghệ Thông tin  
**Sinh viên thực hiện:** Lê Minh Trung  
**Công nghệ đã chốt:** Microsoft SQL Server, C# (.NET) — ASP.NET MVC 5 + Entity Framework (ORM), HTML5/CSS3 Responsive, JavaScript, Git/GitHub.  
**Nguyên tắc thiết kế:** Bám sát đúng kiến thức 6 môn cơ sở ngành, giữ thiết kế cơ bản, gọn gàng và dễ trình bày khi vấn đáp.

---

## PHẦN 1. CƠ SỞ LÝ THUYẾT NỀN TẢNG (6 MÔN CƠ SỞ NGÀNH)

### 1.1. Cơ sở dữ liệu (Database Systems)
*(Tài liệu tham chiếu: `Co_so_du_lieu-HocVienBCVT`, `CSDL2007v1-ThayThuan`)*
- **Mô hình ER / ERD & Mô hình Quan hệ:** Biểu diễn các thực thể (`Users`, `Categories`, `Places`) và mối kết hợp `1-n`, chuyển thành bảng trong SQL Server với Khóa chính (`PK`) và Khóa ngoại (`FK`).
- **Chuẩn hóa 1NF – 3NF:** Tách bảng `Categories` riêng khỏi `Places` để tránh lặp dữ liệu và tránh phụ thuộc bắc cầu (đạt chuẩn 3NF).
- **Ràng buộc toàn vẹn & Index:** Dùng `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE` (chống trùng `Username`), `NOT NULL`, `CHECK` và **B-Tree Index** của SQL Server để tăng tốc tìm kiếm/lọc.

### 1.2. Cấu trúc dữ liệu và Giải thuật
*(Tài liệu tham chiếu: `CTDL-01-Basic_concepts`, `CTDL-06-Search`, `CTDL-07-Sort`, `CTDL_ĐHBKtpHCM`)*
- **Ký pháp Big-O ($O$):** Đánh giá độ phức tạp thời gian và không gian ở trường hợp xấu nhất khi số lượng địa điểm $n$ tăng lên.
- **Thuật toán cơ bản áp dụng:**
  - **Tìm kiếm tuyến tính (Linear Search):** Duyệt tuần tự từng phần tử, độ phức tạp $O(n)$.
  - **Tìm kiếm nhị phân (Binary Search):** Chia đôi mảng đã sắp xếp theo khóa, độ phức tạp $O(\log n)$.
  - **Sắp xếp trộn (MergeSort):** Chia để trị, độ phức tạp $O(n \log n)$ ổn định trong mọi trường hợp.

### 1.3. Lập trình hướng đối tượng (C# & UML)
*(Tài liệu tham chiếu: `OOAD_with_UML`, `C# Programming Yellow Book`)*
- **4 tính chất OOP:** Đóng gói (Properties `get; set;`, `private`/`public`), Kế thừa (lớp `Controller` trong MVC), Đa hình (`ActionResult` trả về View/Redirect), Trừu tượng hóa (`DbContext`).
- **UML cơ bản:** Vẽ sơ đồ Use Case, Class Diagram và Sequence Diagram theo chuẩn.

### 1.4. Phát triển ứng dụng Web (ASP.NET MVC 5)
*(Tài liệu tham chiếu: `ASP.NET MVC`, `Professional_ASPNET_MVC_5_Galloway_Jon_M`)*
- **Mô hình MVC:** Tách 3 phần rõ ràng — **Model** (Entity + Data Annotations kiểm tra dữ liệu), **View** (Razor `.cshtml`), **Controller** (xử lý HTTP Request, kiểm tra `ModelState.IsValid`).
- **Bảo mật & Phân quyền (CLO1):** Kiểm tra dữ liệu nhập ở cả Client & Server; mã hóa/băm mật khẩu (không lưu plain-text); chỉ `Admin` đăng nhập mới được Thêm/Sửa/Xóa (`[Authorize]` / Session) kèm `[ValidateAntiForgeryToken]`.

### 1.5. Thiết kế Web (HTML5, CSS3 & Responsive)
*(Tài liệu tham chiếu: `baigiangThietKeWeb-HuongLy`)*
- Sử dụng HTML5 ngữ nghĩa (`<header>`, `<nav>`, `<main>`, `<footer>`), CSS3 Flexbox/Grid và Media Queries (`@media`) để website hiển thị gọn gàng trên cả máy tính và điện thoại.

### 1.6. Phân tích và Thiết kế Hệ thống Thông tin (PTTKHTTT)
*(Tài liệu tham chiếu: `Giáo trình phân tích và thiết kế hệ thống thông tin - 2013`, `Kỹ thuật phân tích thiết kế hệ thống thông tin hướng cấu trúc`)*
- Thực hiện đúng trình tự: Xác định yêu cầu $\rightarrow$ Mô hình hóa chức năng (Use Case, BFD, DFD mức ngữ cảnh) $\rightarrow$ Phân tích tĩnh (Class Diagram, ERD 3NF) $\rightarrow$ Phân tích động (Sequence Diagram).

---

## PHẦN 2. PHÂN TÍCH ĐỘ PHỨC TẠP CHO CÁC CHỨC NĂNG CHÍNH

### 2.1. Ký hiệu tham số
- $n$: Số địa điểm trong bảng `Places`.
- $m$: Số danh mục trong bảng `Categories` ($m \ll n$).
- $u$: Số tài khoản trong bảng `Users`.
- $k$: Số địa điểm khớp điều kiện lọc/tìm kiếm.
- $p$: Số địa điểm trên 1 trang (kích thước trang cố định, ví dụ $p = 9$).

### 2.2. Độ phức tạp từng chức năng
1. **Xem chi tiết địa điểm theo `PlaceId`:**
   - Chưa có Index: duyệt tuần tự mất $O(n)$.
   - Có Clustered B-Tree Index trên khóa chính `PlaceId`: **$O(\log n)$**, bộ nhớ phụ **$O(1)$**.
2. **Xem danh sách & Phân trang:**
   - Tải toàn bộ về RAM mới cắt trang: $O(n)$ thời gian và $O(n)$ bộ nhớ.
   - Phân trang tại SQL (`ORDER BY ... OFFSET @skip FETCH NEXT @p`): **$O(\log n + \text{offset} + p)$**, bộ nhớ **$O(p) = O(1)$**.
3. **Lọc địa điểm theo danh mục (`CategoryId`):**
   - Chưa có Index: quét cả bảng $O(n)$.
   - Có Non-Clustered Index trên khóa ngoại `CategoryId`: **$O(\log n + k)$**, bộ nhớ **$O(k)$** (hoặc $O(p) = O(1)$ khi phân trang).
4. **Tìm kiếm địa điểm theo từ khóa:**
   - Tìm chuỗi con chứa từ khóa (`LIKE N'%kw%'` hoặc dùng **Linear Search** tự cài so khớp trên danh sách): **$O(n)$** (xét theo số bản ghi $n$), bộ nhớ **$O(k)$**.
5. **Sắp xếp danh sách địa điểm (theo Tên hoặc Ngày tạo):**
   - Dùng **MergeSort** tự cài (Chia để trị): **$O(n \log n)$** thời gian, **$O(n)$** bộ nhớ tạm.
   - Nếu đọc trực tiếp từ SQL có Index trên cột sắp xếp: **$O(\log n + p)$**.
6. **Đăng nhập Admin & Thao tác Thêm/Sửa/Xóa (CRUD):**
   - Tìm `Username` qua `UNIQUE` Index: **$O(\log u)$**, kiểm tra mật khẩu băm và quyền Session: **$O(1)$**.
   - Thêm/Sửa/Xóa 1 bản ghi trong bảng `Places` kèm cập nhật Index: **$O(\log n)$**, bộ nhớ **$O(1)$**.

### 2.3. Bảng tổng hợp độ phức tạp

| STT | Chức năng | Cấu trúc / Thuật toán | Chưa tối ưu | Đã tối ưu | Không gian |
| :-: | :--- | :--- | :---: | :---: | :---: |
| 1 | Xem chi tiết (`PlaceId`) | Clustered B-Tree Index / Binary Search | $O(n)$ | **$O(\log n)$** | $O(1)$ |
| 2 | Danh sách & Phân trang | SQL `OFFSET/FETCH` | $O(n)$ | **$O(\log n + \text{offset} + p)$** | $O(p) = O(1)$ |
| 3 | Lọc theo danh mục | Non-Clustered Index trên `CategoryId` | $O(n)$ | **$O(\log n + k)$** | $O(k)$ / $O(1)$ |
| 4 | Tìm kiếm theo từ khóa | Linear Search / SQL `LIKE` | $O(n)$ | **$O(n)$** (nhanh do $n$ nhỏ/vừa) | $O(k)$ |
| 5 | Sắp xếp danh sách | MergeSort (Chia để trị) | $O(n^2)$ | **$O(n \log n)$** | $O(n)$ |
| 6 | Đăng nhập & CRUD Admin | Unique Index + Hash + B-Tree | $O(u)$ / $O(n)$ | **$O(\log u)$** / **$O(\log n)$** | $O(1)$ |
