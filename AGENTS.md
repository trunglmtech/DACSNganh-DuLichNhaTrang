# AGENTS.md — Hướng dẫn & Quy ước Dự án Đồ án Cơ sở Ngành

## 1. Tổng quan dự án
- **Tên dự án:** Website Quảng bá Du lịch Nha Trang
- **Loại hình:** Đồ án Cơ sở Ngành Công nghệ Thông tin (làm cá nhân, tự phân chia công việc theo tuần).
- **Mục tiêu:** Xây dựng cổng thông tin giới thiệu các địa điểm du lịch Nha Trang và cho phép quản trị viên (Admin) quản lý nội dung.

---

## 2. Công nghệ đã chốt
*(Theo tài liệu `Tai_Lieu_Backend_Website_Quang_Ba_Du_Lich_Nha_Trang.docx`)*

- **Hệ quản trị Cơ sở dữ liệu:** Microsoft SQL Server (RDBMS — tuân thủ mô hình quan hệ, chuẩn hóa 3NF, đầy đủ Primary Key, Foreign Key, ràng buộc CHECK, Transaction ACID và đánh Index).
- **Ngôn ngữ & Framework Backend:** C# (.NET) — **ASP.NET MVC** kết hợp **Entity Framework (ORM)**.
- **Frontend:** HTML5, CSS3, Responsive (hiển thị và thao tác tốt trên điện thoại), JavaScript.
- **Quản lý mã nguồn:** Git / GitHub.

> **Quy tắc cứng:** Không tự ý chuyển sang công nghệ, ngôn ngữ hoặc CSDL ngoài stack đã chốt ở trên.
> **Nguyên tắc đơn giản & dễ vấn đáp:** Giữ thiết kế ở mức cơ bản, gọn gàng, không cầu kỳ (không dùng design pattern phức tạp hay thuật toán quá nâng cao để sinh viên dễ hiểu và tự tin trình bày phản biện). CSDL giữ đúng 3 bảng cốt lõi `Users`, `Categories`, `Places` (chuẩn 3NF); thuật toán tự cài giữ 3 thuật toán cơ bản nhất: **Linear Search**, **Binary Search**, **MergeSort** (trong 1 lớp `PlaceAlgorithms.cs`, đối chứng với `LINQ` / `Array.BinarySearch`).

---

## 3. Chuẩn đầu ra (CLOs) & Sản phẩm nộp

### CLO1 — Phân tích & Yêu cầu hệ thống
- **Chức năng chính:** Giới thiệu địa điểm du lịch Nha Trang và cho phép quản trị nội dung.
- **Đầu vào:** Thông tin địa điểm (tên, mô tả, hình ảnh, loại/danh mục), từ khóa tìm kiếm, tài khoản đăng nhập.
- **Đầu ra:** Trang danh sách địa điểm, trang chi tiết địa điểm, trang kết quả tìm kiếm, trang quản trị.
- **Ràng buộc bắt buộc:**
  - Phân quyền chặt chẽ: chỉ Admin mới được thêm, sửa, xóa nội dung.
  - Kiểm tra hợp lệ dữ liệu đầu vào (Validation cả client & server).
  - Mật khẩu phải được bảo vệ/mã hóa an toàn (không lưu plain-text).
  - Giao diện Responsive, dùng được trên điện thoại.

### CLO2 — Thiết kế hệ thống & Cơ sở dữ liệu
- Thiết kế kiến trúc theo đúng mô hình **MVC (Model – View – Controller)**.
- **Cơ sở dữ liệu SQL Server:** Cốt lõi gồm 3 bảng `Users`, `Categories`, `Places`; có thể thiết kế mở rộng thêm các bảng phụ hợp lý, gọn gàng để đáp ứng tốt nghiệp vụ thực tế mà vẫn giữ cấu trúc sạch sẽ, chuẩn hóa 3NF.
- **Sơ đồ thiết kế:** Use Case Diagram, ERD (Entity Relationship Diagram) / Lược đồ quan hệ.
- **Giao diện (UI):** Trang chủ / danh sách, trang chi tiết, trang tìm kiếm, trang quản trị.

### CLO3 — Cài đặt, Kiểm thử & Hoàn thiện
- Cài đặt website bằng **ASP.NET MVC** chạy ổn định trên máy cục bộ.
- **Kiểm thử:** Lập bảng Test Case đầy đủ cho các luồng: đăng nhập, xem danh sách/chi tiết, tìm kiếm, thêm/sửa/xóa, kiểm tra dữ liệu nhập sai (invalid input) và kiểm tra truy cập trái phép (unauthorized access).
- **Hoàn thiện:** Sửa lỗi phát hiện sau kiểm thử; viết hướng dẫn cài đặt và hướng dẫn sử dụng.

### CLO4 — Quy trình, Báo cáo & Bảo vệ
- Quản lý mã nguồn qua Git/GitHub, commit rõ ràng theo tiến độ.
- Tự phân chia công việc theo từng tuần và xuất báo cáo tiến độ hàng tuần cho giảng viên hướng dẫn.
- Chuẩn bị demo chạy thật và nội dung phản biện về: thiết kế MVC, thiết kế cơ sở dữ liệu, và cơ chế phân quyền.

### Sản phẩm nộp cuối kỳ
1. Website chạy được trên máy.
2. Mã nguồn đầy đủ (kèm script CSDL SQL Server).
3. Báo cáo đồ án (Phân tích, Thiết kế, Kiểm thử, Hướng dẫn cài đặt & sử dụng).
4. Slide thuyết trình bảo vệ.

---

## 4. Nguyên tắc bắt buộc: Bám sát các môn Cơ sở ngành
Mọi thiết kế, cài đặt, thuật toán, sơ đồ UML/ERD, giao diện và tài liệu báo cáo **bắt buộc** phải vận dụng đúng lý thuyết, thuật ngữ và chuẩn mực từ các môn cơ sở ngành đã học. Khi cần tra cứu chi tiết kiến thức hoặc đối chiếu thuật ngữ/quy chuẩn, ưu tiên đọc các bản Markdown đã trích xuất trong `markdown_docs/` (tương ứng với các tài liệu PDF gốc trong workspace):

1. **Cơ sở dữ liệu** (`markdown_docs/Cơ sở dữ liệu/` | gốc: `Cơ sở dữ liệu/`)
   - Áp dụng mô hình thực thể – kết hợp (ER/ERD), chuyển sang lược đồ quan hệ chuẩn 1NF–3NF, ràng buộc toàn vẹn (PK, FK, CHECK, UNIQUE), SQL Server T-SQL và đánh Index.
2. **Cấu trúc dữ liệu và giải thuật** (`markdown_docs/Cấu trúc dữ liệu và giải thuật/` | gốc: `Cấu trúc dữ liệu và giải thuật/`)
   - Áp dụng tư duy thuật toán tìm kiếm, sắp xếp, phân tích độ phức tạp (như B-Tree Index $O(\log n)$, tìm kiếm/lọc dữ liệu, phân trang) vào thiết kế truy vấn và xử lý dữ liệu.
   - **Quy tắc tự cài lõi thuật toán:** Sinh viên tự cài đặt lõi 3 thuật toán cơ bản (**Linear Search**, **Binary Search**, **MergeSort**) bằng C# trong một lớp gọn `Algorithms/PlaceAlgorithms.cs`; chỉ sử dụng thư viện chuẩn (.NET/LINQ) để **đối chứng tính đúng đắn và so sánh thời gian chạy (`Stopwatch`)**.
3. **Lập trình hướng đối tượng (C# & UML)** (`markdown_docs/Lập trình hướng đối tượng/` | gốc: `Lập trình hướng đối tượng/`)
   - Áp dụng đóng gói, kế thừa, đa hình, thiết kế lớp/Entity/ViewModel chuẩn C#, và vẽ sơ đồ Use Case, Class/ERD đúng ký pháp UML (`OOAD_with_UML.pdf`).
4. **Phát triển ứng dụng Web (ASP.NET MVC)** (`markdown_docs/Phát triển ứng dụng Web/` | gốc: `Phát triển ứng dụng Web/`)
   - Tuân thủ kiến trúc ASP.NET MVC 5 (Routing, Controller, ActionResult, Data Annotations, Entity Framework, Razor View, `[Authorize]` / Session phân quyền).
5. **Thiết kế Web** (`markdown_docs/Thiết kế Web/` | gốc: `Thiết kế Web/`)
   - Tuân thủ nguyên tắc bố cục HTML5, CSS3, Responsive Web Design (hỗ trợ tốt trên màn hình điện thoại), điều hướng rõ ràng và trải nghiệm người dùng.
6. **Phân tích và Thiết kế Hệ thống Thông tin** (`markdown_docs/Phân tích thiết kế hệ thống thông tin/` | gốc: `Phân tích thiết kế hệ thống thông tin/`)
   - Áp dụng quy trình xác định yêu cầu, phân tích tĩnh/động theo UML (Use Case, Class, Sequence, Activity) và kỹ thuật hướng cấu trúc (BFD, DFD, ERD).

---

## 5. Quy tắc Git & GitHub (CLO4)
- **Repository:** `https://github.com/trunglmtech/DACSNganh-DuLichNhaTrang` (nhánh chính: `main`).
- **Quy trình bắt buộc:** Sau mỗi lần chỉnh sửa, hoàn thành chức năng, tài liệu hoặc mốc công việc theo CLOs, phải commit với thông điệp rõ ràng theo chuẩn (`docs:`, `feat:`, `fix:`, `test:`, `chore:`) và push liên tục lên `origin/main`.

