# BÁO CÁO TUẦN 1: TÌM HIỂU LÝ THUYẾT NỀN TẢNG & PHÂN TÍCH ĐỘ PHỨC TẠP

**Dự án:** Website Quảng bá Du lịch Nha Trang  
**Học phần:** Đồ án Cơ sở Ngành Công nghệ Thông tin  
**Sinh viên thực hiện:** Lê Minh Trung  
**Công nghệ đã chốt:** Microsoft SQL Server (RDBMS), C# (.NET) — ASP.NET MVC 5 + Entity Framework (ORM), HTML5/CSS3 Responsive, JavaScript, Git/GitHub.  
**Mục tiêu CLOs liên quan:** CLO1, CLO2, CLO3, CLO4 (xây dựng nền tảng lý thuyết chuẩn mực trước khi phân tích, thiết kế và cài đặt).

---

## PHẦN 1. CƠ SỞ LÝ THUYẾT NỀN TẢNG (BÁM SÁT 5 MÔN CƠ SỞ NGÀNH)

Mọi quyết định thiết kế và cài đặt của dự án đều được xây dựng dựa trên lý thuyết chuẩn mực của 5 môn học cơ sở ngành đã học:

### 1.1. Cơ sở dữ liệu (Database Systems)
*(Tài liệu tham chiếu: `Co_so_du_lieu-HocVienBCVT`, `CSDL2007v1-ThayThuan`, `DB_DavidMaier`)*

- **Mô hình Thực thể – Kết hợp (ER / ERD) & Mô hình Quan hệ:**
  - Biểu diễn dữ liệu nghiệp vụ thành các tập thực thể (Entities), thuộc tính (Attributes) và mối kết hợp (Relationships) kèm bản số (`1-1`, `1-n`, `n-n`).
  - Chuyển đổi từ ERD sang lược đồ quan hệ trong Microsoft SQL Server: mỗi thực thể thành một bảng, mối kết hợp `1-n` được biểu diễn bằng Khóa ngoại (Foreign Key) bên phía `n`.
- **Chuẩn hóa dữ liệu (Normalization 1NF – 3NF):**
  - **1NF (Dạng chuẩn 1):** Mọi thuộc tính chỉ chứa giá trị nguyên tố (atomic), không có nhóm lặp.
  - **2NF (Dạng chuẩn 2):** Đạt 1NF và mọi thuộc tính không khóa đều phụ thuộc hàm đầy đủ vào toàn bộ khóa chính.
  - **3NF (Dạng chuẩn 3):** Đạt 2NF và không tồn tại phụ thuộc bắc cầu giữa các thuộc tính không khóa (ví dụ: thông tin tên danh mục được tách riêng sang bảng `Categories`, không lưu lặp lại dạng chuỗi trong `Places` để tránh dị thường thêm, sửa, xóa).
- **Ràng buộc toàn vẹn (Integrity Constraints):**
  - `PRIMARY KEY` (khóa chính định danh duy nhất mỗi dòng), `FOREIGN KEY` (toàn vẹn tham chiếu giữa `Places.CategoryId` và `Categories.CategoryId`), `UNIQUE` (chống trùng tên đăng nhập `Users.Username`), `NOT NULL`, `DEFAULT` và `CHECK` (ràng buộc miền giá trị hợp lệ ngay tại tầng CSDL).
- **Giao dịch ACID & Chỉ mục (B-Tree Index):**
  - Các thao tác ghi dữ liệu tuân thủ 4 tính chất **ACID** (*Atomicity, Consistency, Isolation, Durability*).
  - SQL Server sử dụng cấu trúc **B-Tree** (Clustered Index cho khóa chính và Non-Clustered Index cho khóa ngoại/cột tìm kiếm) giúp tăng tốc độ truy vấn thay vì quét toàn bảng (*Full Table Scan*).

### 1.2. Cấu trúc dữ liệu và Giải thuật (Data Structures & Algorithms)
*(Tài liệu tham chiếu: `CTDL-01-Basic_concepts`, `CTDL-03-Tree-01..04`, `CTDL-06-Search-01..02`, `CTDL-07-Sort`, `CTDL_ĐHBKtpHCM`)*

- **Đánh giá độ phức tạp và Ký pháp tiệm cận ($O$, $\Omega$, $\Theta$):**
  - **Big-O ($O$):** Cận trên (trường hợp xấu nhất — *worst-case*), dùng làm chuẩn đánh giá an toàn cho hiệu năng website khi dữ liệu tăng lên.
  - **Big-Omega ($\Omega$):** Cận dưới (trường hợp tốt nhất).
  - **Big-Theta ($\Theta$):** Cận chặt (khi cận trên và cận dưới trùng bậc).
  - Phân biệt **Độ phức tạp thời gian** (số phép toán cơ bản theo kích thước đầu vào $n$) và **Độ phức tạp không gian** (bộ nhớ phụ phát sinh trong quá trình xử lý).
- **Thuật toán tìm kiếm & Cấu trúc cây:**
  - **Tìm kiếm tuần tự (*Linear Search*):** Duyệt từng phần tử trên mảng/bảng chưa đánh chỉ mục mất $O(n)$.
  - **Tìm kiếm nhị phân (*Binary Search*) & Cây cân bằng (*AVL / B-Tree*):** Dữ liệu được duy trì thứ tự trong cây cân bằng có chiều cao $h = O(\log n)$, đưa chi phí tìm kiếm khóa xuống $O(\log n)$.
- **Thuật toán sắp xếp (*Sorting*):**
  - Các thuật toán sắp xếp cơ bản (*Selection Sort, Insertion Sort, Bubble Sort*) có độ phức tạp $O(n^2)$, chỉ phù hợp tập nhỏ.
  - Các thuật toán hiệu quả (*QuickSort, MergeSort, HeapSort / IntroSort* trong .NET và bộ sắp xếp của SQL Server) đạt độ phức tạp trung bình $O(n \log n)$.

### 1.3. Lập trình hướng đối tượng (C# & UML)
*(Tài liệu tham chiếu: `OOAD_with_UML`, `C# Programming Yellow Book`, `C# 12 in a Nutshell`)*

- **4 tính chất cốt lõi của OOP áp dụng vào C#:**
  - **Đóng gói (*Encapsulation*):** Tổ chức dữ liệu và phương thức bên trong lớp (`Entity`, `ViewModel`, `Service`), dùng access modifier (`private`, `public`, `protected`) và Properties (`get; set;`) để bảo vệ trạng thái hợp lệ.
  - **Kế thừa (*Inheritance*):** Tái sử dụng thuộc tính/hành vi chung (ví dụ lớp cơ sở dùng chung trường thời gian tạo/cập nhật hoặc `Controller` kế thừa `System.Web.Mvc.Controller`).
  - **Đa hình (*Polymorphism*):** Ghi đè hành vi (`override`), trả về các kiểu `ActionResult` khác nhau (`ViewResult`, `RedirectToRouteResult`, `HttpStatusCodeResult`) từ cùng chữ ký phương thức.
  - **Trừu tượng hóa (*Abstraction*):** Che giấu chi tiết cài đặt thông qua Interface/Repository hoặc tầng trừu tượng truy cập dữ liệu của Entity Framework (`DbContext`, `DbSet<T>`).
- **Ký pháp UML chuẩn (`OOAD_with_UML`):**
  - **Use Case Diagram:** Xác định tác nhân (*Guest/Du khách*, *Admin/Quản trị viên*), các ca sử dụng và quan hệ `<<include>>`, `<<extend>>`.
  - **Class Diagram:** Mô tả lớp, thuộc tính, phương thức và quan hệ kết hợp (*Association*), phụ thuộc (*Dependency*).

### 1.4. Phát triển ứng dụng Web (ASP.NET MVC)
*(Tài liệu tham chiếu: `ASP.NET MVC`, `Professional_ASPNET_MVC_5_Galloway_Jon_M`)*

- **Kiến trúc MVC (Model – View – Controller):**
  - **Model:** Chứa các lớp thực thể ánh xạ CSDL qua Entity Framework, các `ViewModel` chuyên biệt cho giao diện và luật kiểm tra hợp lệ bằng **Data Annotations** (`[Required]`, `[StringLength]`, `[RegularExpression]`, v.v.).
  - **View:** Sử dụng **Razor View Engine** (`.cshtml`) kết hợp Layout chung (`_Layout.cshtml`) và Partial View để hiển thị HTML sạch sẽ, an toàn chống XSS (mặc định HTML-encode khi dùng `@Model...`).
  - **Controller:** Tiếp nhận HTTP Request thông qua hệ thống **Routing**, điều phối xử lý nghiệp vụ, kiểm tra `ModelState.IsValid` ở server và trả về `ActionResult`.
- **Bảo mật & Phân quyền (CLO1):**
  - Kiểm tra hợp lệ hai lớp: **Client-side Validation** (jQuery Validation / HTML5) để phản hồi nhanh và **Server-side Validation** (`ModelState.IsValid`) để chống giả mạo request.
  - Bảo vệ mật khẩu bằng hàm băm một chiều kèm Salt (PBKDF2 / BCrypt / SHA-256 + Salt), tuyệt đối không lưu mật khẩu dạng văn bản thuần (*plain-text*).
  - Phân quyền Admin chặt chẽ bằng Filter `[Authorize(Roles = "Admin")]` hoặc Custom ActionFilter kiểm tra Session/Claims cho toàn bộ thao tác Thêm/Sửa/Xóa; dùng `[ValidateAntiForgeryToken]` chống tấn công CSRF.

### 1.5. Thiết kế Web (HTML5, CSS3 & Responsive Web Design)
*(Tài liệu tham chiếu: `baigiangThietKeWeb-HuongLy`)*

- **HTML5 ngữ nghĩa (*Semantic HTML*):** Sử dụng đúng thẻ `<header>`, `<nav>`, `<main>`, `<section>`, `<article>`, `<footer>` giúp cấu trúc trang rõ ràng, thân thiện với SEO và thiết bị đọc.
- **CSS3 & Bố cục hiện đại:** Áp dụng Flexbox và CSS Grid để dàn trang linh hoạt cho danh sách thẻ địa điểm (*card layout*), trang chi tiết và bảng quản trị.
- **Responsive Web Design (CLO1):** Sử dụng thẻ `<meta name="viewport" content="width=device-width, initial-scale=1.0">` kết hợp **Media Queries** (`@media`) theo hướng *Mobile-First* hoặc điểm ngắt chuẩn (*breakpoints* cho điện thoại, máy tính bảng, máy tính để bàn), đảm bảo chữ dễ đọc, nút bấm vừa ngón tay và không vỡ khung trên điện thoại.

---

## PHẦN 2. PHÂN TÍCH ĐỘ PHỨC TẠP THUẬT TOÁN & TRUY VẤN CHO DỰ ÁN

### 2.1. Định nghĩa tham số bài toán
Để phân tích định lượng cho Website Quảng bá Du lịch Nha Trang, ký hiệu các đại lượng đầu vào như sau:
- $n$: Tổng số địa điểm du lịch trong bảng `Places`.
- $m$: Tổng số danh mục trong bảng `Categories` (thực tế $m \ll n$, ví dụ $m \approx 5\text{–}15$).
- $u$: Tổng số tài khoản người dùng/quản trị trong bảng `Users`.
- $k$: Số lượng địa điểm thỏa mãn điều kiện lọc/tìm kiếm.
- $p$: Kích thước trang hiển thị (*page size*, hằng số nhỏ ví dụ $p = 9$ hoặc $p = 12$).
- $d$: Số lượng chỉ mục (Index) được khai báo trên bảng `Places` (hằng số nhỏ, $d \approx 3\text{–}4$).
- $L$: Độ dài trung bình của chuỗi tên/mô tả địa điểm hoặc từ khóa tìm kiếm.

---

### 2.2. Phân tích chi tiết từng chức năng chính

#### 1. Xem chi tiết một địa điểm theo mã (`PlaceId`)
- **Mô tả:** Người dùng nhấn vào một địa điểm từ trang chủ/danh sách để mở trang chi tiết (`/Places/Details/{id}`).
- **Cách 1 — Chưa có chỉ mục (Linear Scan):** Duyệt tuần tự toàn bộ $n$ dòng trong bảng `Places` để tìm bản ghi khớp `PlaceId` $\Rightarrow$ Thời gian **$O(n)$**.
- **Cách 2 — Có Clustered B-Tree Index trên Khóa chính `PlaceId` (SQL Server mặc định):**
  - Cây B-Tree có bậc phân nhánh $B$ lớn (hàng trăm khóa/node trang 8KB), chiều cao cây là $h = O(\log_B n) = O(\log n)$.
  - Tra cứu chính xác 1 bản ghi theo `PlaceId` và nối (`JOIN`) với `Categories` qua khóa chính `CategoryId` ($O(\log m)$) $\Rightarrow$ Thời gian **$O(\log n + \log m) \approx O(\log n)$**.
- **Độ phức tạp không gian:** **$O(1)$** (chỉ nạp 1 đối tượng `PlaceDetailViewModel`).

#### 2. Xem danh sách địa điểm & Phân trang (*Pagination*)
- **Mô tả:** Hiển thị danh sách địa điểm theo từng trang ($p$ địa điểm/trang) trên trang chủ và trang quản trị.
- **Cách 1 — Tải toàn bộ danh sách về RAM rồi mới cắt trang (`ToList().Skip(...).Take(...)`):**
  - Đọc hết $n$ bản ghi từ SQL Server lên ứng dụng $\Rightarrow$ Thời gian **$O(n)$**, Không gian **$O(n)$** (lãng phí bộ nhớ và băng thông khi $n$ lớn).
- **Cách 2 — Phân trang phía SQL Server với `ORDER BY ... OFFSET @skip ROWS FETCH NEXT @p ROWS ONLY`:**
  - Nếu cột sắp xếp đã có Index, SQL Server duyệt qua $\text{offset}$ phần tử đầu trên lá B-Tree rồi lấy $p$ phần tử kế tiếp $\Rightarrow$ Thời gian **$O(\log n + \text{offset} + p)$**, Không gian **$O(p) = O(1)$** (vì $p$ là hằng số).
- **Cách 3 — Tối ưu nâng cao bằng Keyset Pagination (`WHERE PlaceId < @lastId ORDER BY PlaceId DESC`):**
  - Nhảy thẳng tới vị trí trang tiếp theo trên B-Tree không cần đếm bỏ qua $\text{offset}$ dòng $\Rightarrow$ Thời gian **$O(\log n + p) = O(\log n)$**, Không gian **$O(p) = O(1)$**.

#### 3. Lọc địa điểm theo danh mục (`CategoryId`)
- **Mô tả:** Du khách chọn xem địa điểm thuộc một loại cụ thể (ví dụ: *Biển đảo*, *Di tích lịch sử*, *Ẩm thực*).
- **Chưa tối ưu (không có Index trên khóa ngoại `CategoryId`):** Phải quét toàn bộ bảng `Places` kiểm tra điều kiện `CategoryId = @id` $\Rightarrow$ **$O(n)$**.
- **Đã tối ưu (tạo Non-Clustered Index trên `Places(CategoryId)`):**
  - Định vị phần tử đầu tiên khớp `@id` trên B-Tree mất $O(\log n)$, sau đó duyệt liên tiếp $k$ bản ghi cùng danh mục (hoặc chỉ lấy $p$ bản ghi của trang hiện tại) $\Rightarrow$ Thời gian **$O(\log n + k)$** (nếu kết hợp phân trang đầu danh sách chỉ còn **$O(\log n + p)$**).
- **Độ phức tạp không gian:** **$O(k)$** (hoặc **$O(p) = O(1)$** khi phân trang tại SQL).

#### 4. Tìm kiếm địa điểm theo từ khóa (`Keyword`)
- **Mô tả:** Người dùng nhập từ khóa (ví dụ `"Tháp Bà"`, `"Hòn Mun"`) vào thanh tìm kiếm.
- **Trường hợp 4a — Tìm kiếm chuỗi con bất kỳ (`LIKE N'%keyword%'`):**
  - Không thể dùng B-Tree Index thông thường vì ký tự đại diện `%` nằm ở đầu chuỗi. SQL Server buộc phải quét toàn bộ $n$ bản ghi và so khớp chuỗi độ dài $L$ (thuật toán so khớp chuỗi như KMP/tìm kiếm trực tiếp) $\Rightarrow$ Thời gian **$O(n \cdot L)$**.
- **Trường hợp 4b — Tìm kiếm tiền tố (`LIKE N'keyword%'`) có Non-Clustered Index trên `Places(Name)`:**
  - B-Tree tìm vị trí tiền tố khớp đầu tiên trong $O(\log n)$, rồi quét các khóa lân cận cùng tiền tố $\Rightarrow$ Thời gian **$O(\log n + k \cdot L)$**.
- **Hướng tối ưu cho tìm kiếm toàn văn (nếu mở rộng dữ liệu lớn):**
  - Sử dụng **Full-Text Search (Inverted Index)** của SQL Server hoặc tách từ khóa chuẩn hóa: ánh xạ từ khóa tới danh sách `PlaceId` trong **$O(1)$–$O(\log V)$** (với $V$ là kích thước từ điển), sau đó lấy $k$ kết quả.
- **Độ phức tạp không gian:** **$O(k)$** (hoặc **$O(p)$** khi phân trang).

#### 5. Sắp xếp danh sách địa điểm (theo Tên hoặc Ngày tạo mới nhất)
- **Mô tả:** Hiển thị địa điểm mới nhất trước (`ORDER BY CreatedAt DESC`) hoặc theo bảng chữ cái (`ORDER BY Name ASC`).
- **Sắp xếp trực tiếp tập $n$ phần tử chưa có Index:**
  - Dùng thuật toán sắp xếp tổng quát (QuickSort / MergeSort / IntroSort) mất **$O(n \log n)$** thời gian và **$O(n)$** không gian phụ (hoặc $O(\log n)$ stack với QuickSort tại chỗ, $O(n)$ với MergeSort).
  - Nếu chỉ sắp xếp tập $k$ kết quả sau khi đã lọc theo danh mục: giảm xuống **$O(k \log k)$**.
- **Đã tối ưu (tạo Index theo cột sắp xếp, ví dụ `IX_Places_CreatedAt`):**
  - Dữ liệu trên lá của cây B-Tree đã được duy trì sẵn thứ tự, không cần chạy thuật toán sắp xếp lúc đọc $\Rightarrow$ Thời gian lấy $p$ phần tử đầu chỉ còn **$O(\log n + p)$**, Không gian **$O(p) = O(1)$**.

#### 6. Đăng nhập & Kiểm tra phân quyền Admin
- **Mô tả:** Quản trị viên đăng nhập bằng `Username` và `Password`; hệ thống kiểm tra quyền `Admin` trước khi cho phép truy cập trang quản trị.
- **Tra cứu tài khoản theo `Username`:** Cột `Username` có ràng buộc `UNIQUE` (tự động tạo Unique Non-Clustered Index trong SQL Server) $\Rightarrow$ Thời gian tra cứu **$O(\log u)$**.
- **Xác minh mật khẩu băm (*Hash Verification*):** Hàm băm mật khẩu (như PBKDF2 với số vòng lặp cố định) chạy trong thời gian hằng số theo kích thước mật khẩu giới hạn $\Rightarrow$ **$O(1)$** (hằng số đủ lớn có chủ đích để chống tấn công brute-force, khoảng vài chục mili-giây).
- **Kiểm tra phân quyền trên mỗi Request (`[Authorize]` / Session):** Đọc thông tin quyền từ cookie xác thực đã giải mã / Session trong bộ nhớ $\Rightarrow$ Thời gian **$O(1)$**, Không gian **$O(1)$**.

#### 7. Thao tác quản trị CRUD (Thêm, Sửa, Xóa địa điểm)
- **Mô tả:** Admin thực hiện `INSERT`, `UPDATE`, `DELETE` một bản ghi trên bảng `Places` trong Transaction ACID.
- **Độ phức tạp:**
  - Kiểm tra khóa ngoại `CategoryId` tồn tại trong `Categories`: **$O(\log m)$**.
  - Ghi bản ghi vào bảng `Places` và cập nhật lại $d$ cây B-Tree Index (khóa chính + các chỉ mục phụ): mỗi cây B-Tree mất $O(\log n)$ cho thao tác chèn/xóa/tách hoặc gộp nút $\Rightarrow$ Tổng thời gian **$O(d \cdot \log n + \log m) = O(\log n)$** (vì $d$ là hằng số nhỏ).
  - **Đánh đổi (*Space-Time Tradeoff*):** Đánh nhiều Index giúp đọc/tìm kiếm rất nhanh nhưng làm tăng nhẹ chi phí ghi $O(d \cdot \log n)$ và tốn thêm dung lượng lưu trữ Index. Vì Website Quảng bá Du lịch Nha Trang có **tần suất đọc/xem cao hơn rất nhiều so với tần suất Admin thêm/sửa/xóa**, việc đánh Index hợp lý là tối ưu.
- **Độ phức tạp không gian:** **$O(1)$** cho mỗi thao tác ghi đơn lẻ.

---

### 2.3. Bảng tổng hợp độ phức tạp các chức năng

| STT | Chức năng nghiệp vụ | CTDL / Thuật toán áp dụng | Chưa tối ưu | Đã tối ưu (Index / Phân trang SQL) | Không gian phụ |
| :-: | :--- | :--- | :---: | :---: | :---: |
| 1 | Xem chi tiết địa điểm (`PlaceId`) | Clustered B-Tree Index | $O(n)$ | **$O(\log n)$** | $O(1)$ |
| 2 | Danh sách & Phân trang ($p$ mục/trang) | SQL `OFFSET/FETCH` / Keyset trên B-Tree | $O(n)$ | **$O(\log n + \text{offset} + p)$** / **$O(\log n + p)$** | $O(p) = O(1)$ |
| 3 | Lọc theo danh mục (`CategoryId`) | Non-Clustered B-Tree Index trên FK | $O(n)$ | **$O(\log n + k)$** (hoặc $O(\log n + p)$) | $O(p) = O(1)$ |
| 4 | Tìm kiếm theo từ khóa | B-Tree (tiền tố) / So khớp chuỗi / FTS | $O(n \cdot L)$ | **$O(\log n + k \cdot L)$** (tiền tố) | $O(p) = O(1)$ |
| 5 | Sắp xếp danh sách địa điểm | IntroSort / MergeSort / B-Tree có sẵn thứ tự | $O(n \log n)$ | **$O(\log n + p)$** (nhờ Index sẵn thứ tự) | $O(1)$ |
| 6 | Đăng nhập & Phân quyền Admin | Unique B-Tree Index + Hash Verification + Session | $O(u)$ | **$O(\log u)$** + $O(1)$ kiểm tra quyền | $O(1)$ |
| 7 | Thêm / Sửa / Xóa địa điểm (Admin) | Transaction ACID + Cập nhật $d$ cây B-Tree | $O(n)$ (nếu kiểm tra trùng tuyến tính) | **$O(d \cdot \log n)$** | $O(1)$ |

---

## PHẦN 3. TỔNG KẾT TUẦN 1 & ĐỊNH HƯỚNG TUẦN TIẾP THEO

1. **Kết quả đạt được trong Tuần 1:**
   - Hệ thống hóa đầy đủ cơ sở lý thuyết từ 5 môn cơ sở ngành (CSDL, CTDL&GT, OOP/UML, ASP.NET MVC, Thiết kế Web) làm kim chỉ nam cho toàn bộ đồ án.
   - Phân tích định lượng độ phức tạp thời gian và không gian cho 7 nhóm chức năng chính, làm rõ lý do thiết kế Index và phân trang phía SQL Server (giảm từ $O(n)$ / $O(n \log n)$ xuống $O(\log n)$).
2. **Định hướng triển khai tiếp theo (Tuần 2):**
   - Đặc tả chi tiết yêu cầu chức năng & phi chức năng (CLO1).
   - Thiết kế sơ đồ Use Case, ERD và chuyển đổi sang lược đồ quan hệ chuẩn 3NF kèm script SQL Server có đầy đủ PK, FK, CHECK, UNIQUE và Index (CLO2).
