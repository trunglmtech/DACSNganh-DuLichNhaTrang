# MÔ HÌNH PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG THÔNG TIN
## DỰ ÁN: WEBSITE QUẢNG BÁ DU LỊCH NHA TRANG

**Tài liệu tham chiếu:**
- *Giáo trình Phân tích và Thiết kế Hệ thống Thông tin* — Trần Đình Quế (2013) — tiếp cận hướng đối tượng với **UML** (Xác định yêu cầu, Ca sử dụng, Phân tích tĩnh: Biểu đồ lớp, Phân tích động: Biểu đồ tuần tự).
- *Kỹ thuật Phân tích và Thiết kế Hệ thống Thông tin Hướng cấu trúc* — TS. Lê Văn Phùng — tiếp cận hướng cấu trúc (**BFD**, **DFD mức ngữ cảnh**, **ERD** & Lược đồ quan hệ 3NF).
- **Chuẩn đầu ra liên quan:** CLO1, CLO2.

---

## PHẦN 1. XÁC ĐỊNH YÊU CẦU & TÁC NHÂN (ACTORS)

### 1.1. Tác nhân hệ thống (Actors)
1. **Du khách (`Guest`):** Người dùng phổ thông truy cập website để khám phá, tìm kiếm, lọc và xem chi tiết các địa điểm du lịch tại Nha Trang (cũng có thể gửi đánh giá địa điểm nếu mở rộng). Không yêu cầu đăng nhập khi xem thông tin công khai.
2. **Quản trị viên (`Admin`):** Người quản lý hệ thống có tài khoản được cấp quyền `Admin`. Sau khi đăng nhập thành công, Admin có quyền thêm, sửa, xóa danh mục, địa điểm du lịch và kiểm duyệt nội dung.

### 1.2. Yêu cầu chức năng (Functional Requirements)

| Mã YC | Nhóm chức năng | Mô tả yêu cầu | Tác nhân |
| :---: | :--- | :--- | :---: |
| FR01 | Xem danh sách địa điểm | Hiển thị danh sách địa điểm du lịch Nha Trang nổi bật trên Trang chủ và trang Danh sách có phân trang. | Du khách |
| FR02 | Lọc theo danh mục | Lọc các địa điểm theo loại/danh mục (Biển đảo, Di tích lịch sử, Vui chơi giải trí, Ẩm thực...). | Du khách |
| FR03 | Tìm kiếm địa điểm | Tìm kiếm địa điểm theo từ khóa (tên địa điểm, khu vực/địa chỉ, mô tả ngắn). | Du khách |
| FR04 | Xem chi tiết địa điểm | Hiển thị đầy đủ thông tin địa điểm: tên, danh mục, hình ảnh, địa chỉ, mô tả chi tiết, lượt xem và đánh giá liên quan. | Du khách |
| FR05 | Gửi đánh giá (mở rộng) | Cho phép du khách gửi nhận xét và điểm đánh giá (1–5 sao) cho địa điểm. | Du khách |
| FR06 | Đăng nhập / Đăng xuất | Xác thực tài khoản quản trị viên bằng `Username` và `Password` (kiểm tra mật khẩu băm an toàn). | Admin |
| FR07 | Quản lý Địa điểm (CRUD) | Xem danh sách, thêm mới, chỉnh sửa, xóa/ẩn địa điểm du lịch kèm tải lên hoặc cập nhật hình ảnh. | Admin |
| FR08 | Quản lý Danh mục (CRUD) | Xem, thêm mới, cập nhật, xóa danh mục địa điểm (kiểm tra ràng buộc toàn vẹn trước khi xóa). | Admin |

### 1.3. Yêu cầu phi chức năng (Non-Functional Requirements — CLO1)
1. **Phân quyền chặt chẽ:** Chỉ tài khoản có vai trò `Admin` đã đăng nhập hợp lệ mới được truy cập các trang quản trị (`/Admin/...`) và thực hiện Thêm/Sửa/Xóa; truy cập trái phép phải bị chặn (`401/403` hoặc chuyển hướng về trang đăng nhập).
2. **Kiểm tra hợp lệ dữ liệu (Validation):** Kiểm tra cả ở tầng Client (HTML5 / jQuery Validation) và Server (`Data Annotations` + `ModelState.IsValid` + ràng buộc SQL Server).
3. **Bảo mật mật khẩu:** Mật khẩu trong bảng `Users` phải được băm một chiều kèm Salt (PBKDF2 / BCrypt), không lưu dạng văn bản thuần (*plain-text*), kèm token chống tấn công CSRF (`[ValidateAntiForgeryToken]`).
4. **Giao diện Responsive:** Bố cục HTML5 + CSS3 tương thích tốt trên màn hình điện thoại di động, máy tính bảng và máy tính để bàn.
5. **Hiệu năng truy vấn:** Các thao tác tìm kiếm, lọc và phân trang sử dụng Index B-Tree và `OFFSET/FETCH` phía SQL Server để đạt độ phức tạp $O(\log n)$.

---

## PHẦN 2. MÔ HÌNH CA SỬ DỤNG (USE CASE DIAGRAM & ĐẶC TẢ)

### 2.1. Sơ đồ Use Case tổng quát (UML)

```mermaid
flowchart LR
    Guest(["Du khách (Guest)"])
    Admin(["Quản trị viên (Admin)"])

    subgraph Sys["Hệ thống Website Quảng bá Du lịch Nha Trang"]
        UC1["UC01: Xem danh sách địa điểm"]
        UC2["UC02: Lọc theo danh mục"]
        UC3["UC03: Tìm kiếm địa điểm"]
        UC4["UC04: Xem chi tiết địa điểm"]
        UC5["UC05: Gửi đánh giá địa điểm"]
        UC6["UC06: Đăng nhập / Đăng xuất"]
        UC7["UC07: Quản lý Địa điểm (CRUD)"]
        UC8["UC08: Quản lý Danh mục (CRUD)"]
    end

    Guest --> UC1
    Guest --> UC2
    Guest --> UC3
    Guest --> UC4
    Guest --> UC5

    Admin --> UC6
    Admin --> UC7
    Admin --> UC8

    UC4 -. "<<extend>>" .-> UC1
    UC5 -. "<<extend>>" .-> UC4
    UC7 -. "<<include>>" .-> UC6
    UC8 -. "<<include>>" .-> UC6
```

### 2.2. Đặc tả chi tiết các Use Case cốt lõi

| Mã UC | Tên Use Case | Tác nhân | Tiền điều kiện | Luồng sự kiện chính | Hậu điều kiện / Ngoại lệ |
| :---: | :--- | :---: | :--- | :--- | :--- |
| **UC01 / UC02 / UC03** | Xem danh sách, Lọc & Tìm kiếm địa điểm | Du khách | Hệ thống đang hoạt động | 1. Du khách vào trang chủ hoặc trang danh sách.<br>2. Nhập từ khóa hoặc chọn danh mục.<br>3. Hệ thống truy vấn SQL Server theo từ khóa/danh mục + phân trang và hiển thị kết quả. | Hiển thị danh sách khớp điều kiện; nếu không có dữ liệu thì hiển thị thông báo "Không tìm thấy địa điểm phù hợp". |
| **UC04** | Xem chi tiết địa điểm | Du khách | Địa điểm tồn tại và đang kích hoạt (`IsActive = 1`) | 1. Du khách chọn một địa điểm.<br>2. Hệ thống truy vấn chi tiết theo `PlaceId`, tăng `ViewCount` và nạp các đánh giá liên quan.<br>3. Hiển thị trang chi tiết đầy đủ ảnh, mô tả, địa chỉ. | Nếu `PlaceId` không hợp lệ hoặc không tồn tại $\rightarrow$ trả về trang lỗi `404 Not Found`. |
| **UC06** | Đăng nhập Quản trị | Admin | Tài khoản Admin đang hoạt động (`IsActive = 1`) | 1. Admin mở trang `/Account/Login` và nhập `Username`, `Password`.<br>2. Server kiểm tra Validation.<br>3. Server tìm `Username`, đối chiếu `PasswordHash` + `PasswordSalt`.<br>4. Tạo phiên đăng nhập / Auth Cookie kèm Role `Admin` và chuyển tới Dashboard. | Sai thông tin $\rightarrow$ thông báo lỗi chung ("Tên đăng nhập hoặc mật khẩu không đúng"), không tiết lộ chi tiết tài khoản. |
| **UC07** | Quản lý Địa điểm (CRUD) | Admin | Admin đã đăng nhập (`[Authorize(Roles="Admin")]`) | 1. Admin chọn Thêm / Sửa / Xóa địa điểm.<br>2. Nhập dữ liệu (Tên, Danh mục, Địa chỉ, Mô tả, Hình ảnh).<br>3. Server kiểm tra `ModelState.IsValid` và file ảnh hợp lệ.<br>4. Lưu xuống SQL Server trong Transaction ACID. | Nếu chưa đăng nhập / không phải Admin $\rightarrow$ từ chối truy cập (`401/403`). Dữ liệu sai $\rightarrow$ giữ nguyên form và báo lỗi cụ thể. |
| **UC08** | Quản lý Danh mục (CRUD) | Admin | Admin đã đăng nhập (`[Authorize(Roles="Admin")]`) | 1. Admin xem danh sách, thêm, sửa hoặc xóa danh mục.<br>2. Kiểm tra tên danh mục không rỗng và không trùng lặp. | Không cho phép xóa danh mục đang có địa điểm tham chiếu (`FK_Places_Categories`), báo cảnh báo để Admin xử lý trước. |

---

## PHẦN 3. MÔ HÌNH HƯỚNG CẤU TRÚC (BFD & DFD MỨC NGỮ CẢNH)

*(Áp dụng theo giáo trình Kỹ thuật Phân tích và Thiết kế Hệ thống Thông tin Hướng cấu trúc — TS. Lê Văn Phùng)*

### 3.1. Sơ đồ Phân rã Chức năng (BFD — Business Function Diagram)

```mermaid
flowchart TD
    Root["Hệ thống Website Quảng bá Du lịch Nha Trang"]

    Root --> F1["1. Cổng thông tin Du khách"]
    Root --> F2["2. Quản trị Hệ thống (Admin)"]

    F1 --> F11["1.1 Hiển thị Trang chủ & Địa điểm nổi bật"]
    F1 --> F12["1.2 Xem Danh sách & Lọc theo Danh mục"]
    F1 --> F13["1.3 Tìm kiếm Địa điểm theo Từ khóa"]
    F1 --> F14["1.4 Xem Chi tiết Địa điểm"]
    F1 --> F15["1.5 Gửi Đánh giá & Nhận xét"]

    F2 --> F21["2.1 Xác thực & Phân quyền Admin"]
    F2 --> F22["2.2 Quản lý Danh mục Địa điểm"]
    F2 --> F23["2.3 Quản lý Địa điểm Du lịch"]
    F2 --> F24["2.4 Kiểm duyệt Đánh giá"]
```

### 3.2. Sơ đồ Luồng Dữ liệu Mức 0 — Ngữ cảnh (Context DFD)

```mermaid
flowchart LR
    Guest["Du khách (Guest)"]
    P0(("0. Hệ thống Website\nQuảng bá Du lịch\nNha Trang"))
    Admin["Quản trị viên (Admin)"]

    Guest -- "Từ khóa tìm kiếm, Bộ lọc danh mục,\nYêu cầu xem chi tiết, Nội dung đánh giá" --> P0
    P0 -- "Trang danh sách, Kết quả tìm kiếm,\nChi tiết địa điểm, Thông báo phản hồi" --> Guest

    Admin -- "Thông tin đăng nhập, Dữ liệu Thêm/Sửa/Xóa\n(Danh mục, Địa điểm, Hình ảnh)" --> P0
    P0 -- "Trạng thái xác thực, Trang quản trị,\nDanh sách quản lý, Thông báo lỗi/thành công" --> Admin
```

---

## PHẦN 4. PHÂN TÍCH TĨNH — BIỂU ĐỒ LỚP (UML CLASS DIAGRAM)

*(Áp dụng ký pháp UML chuẩn từ `OOAD_with_UML` và `Giáo trình PTTKHTTT 2013`, tương ứng tầng Model trong ASP.NET MVC & Entity Framework)*

```mermaid
classDiagram
    class User {
        +int UserId
        +string Username
        +string PasswordHash
        +string PasswordSalt
        +string FullName
        +string Email
        +string Role
        +bool IsActive
        +DateTime CreatedAt
        +VerifyPassword(string rawPassword) bool
    }

    class Category {
        +int CategoryId
        +string CategoryName
        +string Slug
        +string Description
        +int DisplayOrder
        +bool IsActive
        +ICollection~Place~ Places
    }

    class Place {
        +int PlaceId
        +int CategoryId
        +int CreatedByUserId
        +string PlaceName
        +string Slug
        +string ShortDescription
        +string Description
        +string Address
        +string ImageUrl
        +decimal TicketPrice
        +string OpenHours
        +int ViewCount
        +bool IsFeatured
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Category Category
        +User CreatedByUser
        +ICollection~Review~ Reviews
    }

    class Review {
        +int ReviewId
        +int PlaceId
        +string ReviewerName
        +int Rating
        +string Comment
        +bool IsApproved
        +DateTime CreatedAt
        +Place Place
    }

    Category "1" --> "0..*" Place : phân loại
    User "1" --> "0..*" Place : quản trị / tạo
    Place "1" --> "0..*" Review : có đánh giá
```

---

## PHẦN 5. THIẾT KẾ CƠ SỞ DỮ LIỆU — ERD & LƯỢC ĐỒ QUAN HỆ (3NF)

Từ 3 bảng cốt lõi trong CLO2 (`Users`, `Categories`, `Places`), hệ thống mở rộng thêm 1 bảng phụ gọn gàng là `Reviews` để phục vụ đánh giá địa điểm thực tế mà vẫn giữ mô hình sạch sẽ, đạt **chuẩn 3NF** (mọi thuộc tính không khóa chỉ phụ thuộc trực tiếp vào khóa chính, không lặp nhóm, không phụ thuộc bắc cầu).

### 5.1. Sơ đồ Thực thể – Kết hợp (ERD)

```mermaid
erDiagram
    USERS ||--o{ PLACES : "tạo / quản lý"
    CATEGORIES ||--o{ PLACES : "thuộc danh mục"
    PLACES ||--o{ REVIEWS : "nhận đánh giá"

    USERS {
        int UserId PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar PasswordSalt
        nvarchar FullName
        nvarchar Email UK
        nvarchar Role
        bit IsActive
        datetime2 CreatedAt
    }

    CATEGORIES {
        int CategoryId PK
        nvarchar CategoryName UK
        varchar Slug UK
        nvarchar Description
        int DisplayOrder
        bit IsActive
    }

    PLACES {
        int PlaceId PK
        int CategoryId FK
        int CreatedByUserId FK
        nvarchar PlaceName
        varchar Slug UK
        nvarchar ShortDescription
        nvarchar Description
        nvarchar Address
        nvarchar ImageUrl
        decimal TicketPrice
        nvarchar OpenHours
        int ViewCount
        bit IsFeatured
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    REVIEWS {
        int ReviewId PK
        int PlaceId FK
        nvarchar ReviewerName
        tinyint Rating
        nvarchar Comment
        bit IsApproved
        datetime2 CreatedAt
    }
```

### 5.2. Lược đồ Quan hệ, Ràng buộc toàn vẹn & Chỉ mục (SQL Server)

1. **`Users` (`UserId`, `Username`, `PasswordHash`, `PasswordSalt`, `FullName`, `Email`, `Role`, `IsActive`, `CreatedAt`)**
   - `PK_Users`: `UserId` (`INT IDENTITY(1,1)`).
   - `UQ_Users_Username`: `Username` (`NVARCHAR(50) NOT NULL UNIQUE`).
   - `UQ_Users_Email`: `Email` (`NVARCHAR(100) NULL UNIQUE`).
   - `CK_Users_Role`: `CHECK (Role IN ('Admin', 'Editor'))` (mặc định `'Admin'`).
2. **`Categories` (`CategoryId`, `CategoryName`, `Slug`, `Description`, `DisplayOrder`, `IsActive`)**
   - `PK_Categories`: `CategoryId` (`INT IDENTITY(1,1)`).
   - `UQ_Categories_Name`, `UQ_Categories_Slug`: chống trùng tên và đường dẫn thân thiện.
   - `CK_Categories_DisplayOrder`: `CHECK (DisplayOrder >= 0)`.
3. **`Places` (`PlaceId`, `CategoryId`, `CreatedByUserId`, `PlaceName`, `Slug`, `ShortDescription`, `Description`, `Address`, `ImageUrl`, `TicketPrice`, `OpenHours`, `ViewCount`, `IsFeatured`, `IsActive`, `CreatedAt`, `UpdatedAt`)**
   - `PK_Places`: `PlaceId` (`INT IDENTITY(1,1)`).
   - `FK_Places_Categories`: `CategoryId` tham chiếu `Categories(CategoryId)` (`ON DELETE NO ACTION` để bảo vệ toàn vẹn).
   - `FK_Places_Users`: `CreatedByUserId` tham chiếu `Users(UserId)`.
   - `CK_Places_TicketPrice`: `CHECK (TicketPrice >= 0)`.
   - `CK_Places_ViewCount`: `CHECK (ViewCount >= 0)`.
   - **Non-Clustered Index tối ưu hiệu năng ($O(\log n)$):**
     - `IX_Places_CategoryId` trên `(CategoryId, IsActive)` phục vụ lọc nhanh theo danh mục.
     - `IX_Places_PlaceName` trên `(PlaceName)` phục vụ tìm kiếm tiền tố và sắp xếp theo tên.
     - `IX_Places_CreatedAt` trên `(CreatedAt DESC)` phục vụ phân trang danh sách mới nhất.
4. **`Reviews` (`ReviewId`, `PlaceId`, `ReviewerName`, `Rating`, `Comment`, `IsApproved`, `CreatedAt`)**
   - `PK_Reviews`: `ReviewId` (`INT IDENTITY(1,1)`).
   - `FK_Reviews_Places`: `PlaceId` tham chiếu `Places(PlaceId)` (`ON DELETE CASCADE`).
   - `CK_Reviews_Rating`: `CHECK (Rating BETWEEN 1 AND 5)`.
   - **Non-Clustered Index:** `IX_Reviews_PlaceId` trên `(PlaceId, IsApproved, CreatedAt DESC)`.

---

## PHẦN 6. PHÂN TÍCH ĐỘNG — BIỂU ĐỒ TUẦN TỰ (SEQUENCE DIAGRAM)

### 6.1. Luồng Du khách Tìm kiếm & Xem Chi tiết Địa điểm

```mermaid
sequenceDiagram
    actor Guest as Du khách (Browser)
    participant Router as ASP.NET Routing
    participant Ctrl as PlacesController
    participant EF as Entity Framework (DbContext)
    participant DB as SQL Server
    participant View as Razor View (.cshtml)

    Guest->>Router: GET /Places?keyword=ThapBa&categoryId=2&page=1
    Router->>Ctrl: Index(keyword, categoryId, page)
    Ctrl->>EF: Truy vấn Places theo CategoryId & Keyword (Skip/Take)
    EF->>DB: SELECT ... WHERE IsActive=1 AND CategoryId=2 ORDER BY ... OFFSET 0 FETCH NEXT 9
    DB-->>EF: Trả về danh sách tối đa 9 bản ghi (sử dụng Index)
    EF-->>Ctrl: List<Place> + TotalCount
    Ctrl->>View: Trả về View(PlaceListViewModel)
    View-->>Guest: Hiển thị HTML5 Responsive danh sách kết quả

    Guest->>Router: GET /Places/Details/5
    Router->>Ctrl: Details(id = 5)
    Ctrl->>EF: Find(5) + Include(Category, Reviews)
    EF->>DB: SELECT theo PK PlaceId = 5 (Clustered B-Tree O(log n))
    DB-->>EF: Thông tin chi tiết địa điểm
    Ctrl->>EF: Cập nhật ViewCount += 1 & SaveChanges()
    Ctrl->>View: Trả về View(PlaceDetailViewModel)
    View-->>Guest: Hiển thị trang chi tiết địa điểm
```

### 6.2. Luồng Admin Đăng nhập & Thêm Mới Địa điểm

```mermaid
sequenceDiagram
    actor Admin as Quản trị viên (Browser)
    participant AuthCtrl as AccountController
    participant PlaceCtrl as AdminPlacesController
    participant Sec as PasswordHasher & AuthFilter
    participant EF as Entity Framework (DbContext)
    participant DB as SQL Server

    Admin->>AuthCtrl: POST /Account/Login (Username, Password, AntiForgeryToken)
    AuthCtrl->>EF: Tìm User theo Username
    EF->>DB: SELECT * FROM Users WHERE Username = @u (Unique Index O(log u))
    DB-->>EF: Bản ghi User (PasswordHash, PasswordSalt, Role)
    AuthCtrl->>Sec: VerifyPassword(Password, PasswordHash, PasswordSalt)
    alt Thông tin hợp lệ & Role == "Admin"
        Sec-->>AuthCtrl: Hợp lệ
        AuthCtrl-->>Admin: Cấp Auth Cookie/Session & Redirect /Admin/Places
    else Sai thông tin hoặc bị khóa
        Sec-->>AuthCtrl: Không hợp lệ
        AuthCtrl-->>Admin: Trả lại Login View kèm thông báo lỗi
    end

    Admin->>PlaceCtrl: POST /Admin/Places/Create (PlaceFormViewModel + Image + Token)
    PlaceCtrl->>Sec: Kiểm tra [Authorize(Roles="Admin")] & [ValidateAntiForgeryToken]
    alt Chưa đăng nhập hoặc không phải Admin
        Sec-->>Admin: HTTP 401/403 (Chặn truy cập trái phép)
    else Đúng quyền Admin
        PlaceCtrl->>PlaceCtrl: Kiểm tra ModelState.IsValid (Server Validation)
        alt Dữ liệu hợp lệ
            PlaceCtrl->>EF: Thêm Place mới & SaveChanges()
            EF->>DB: BEGIN TRAN -> INSERT INTO Places -> COMMIT (ACID)
            DB-->>EF: Thành công
            PlaceCtrl-->>Admin: Redirect /Admin/Places kèm thông báo thành công
        else Dữ liệu không hợp lệ
            PlaceCtrl-->>Admin: Trả lại Create View hiển thị lỗi từng trường
        end
    end
```

---

## PHẦN 7. KIẾN TRÚC TỔNG THỂ ASP.NET MVC 5

```mermaid
flowchart LR
    Client["Trình duyệt (Desktop / Mobile)\nHTML5 + CSS3 Responsive + JS"]
    Routing["ASP.NET MVC Routing\n& Action Filters ([Authorize])"]
    Controllers["Controllers\n(Home, Places, Account, AdminPlaces, AdminCategories)"]
    Models["Models & ViewModels\n(Data Annotations Validation)"]
    Views["Razor Views (.cshtml)\n(_Layout, Index, Details, Search, Admin)"]
    EF["Entity Framework 6\n(NhaTrangTravelDbContext)"]
    SQL[("Microsoft SQL Server\nUsers, Categories, Places, Reviews\nPK, FK, CHECK, B-Tree Index")]

    Client -->|"HTTP Request"| Routing
    Routing --> Controllers
    Controllers <-->|"Binding & Validation"| Models
    Controllers <-->|"LINQ to Entities"| EF
    EF <-->|"T-SQL / ACID"| SQL
    Controllers -->|"ActionResult + ViewModel"| Views
    Views -->|"HTML Response"| Client
```

---

## TỔNG KẾT
Bộ mô hình trên đã thống nhất đầy đủ hai cách tiếp cận trong môn **Phân tích và Thiết kế Hệ thống Thông tin**:
- **Hướng đối tượng (UML):** Use Case Diagram, đặc tả Use Case, Class Diagram và Sequence Diagram ánh xạ trực tiếp sang cấu trúc lớp C# & ASP.NET MVC 5.
- **Hướng cấu trúc:** BFD, DFD mức ngữ cảnh và ERD/lược đồ quan hệ chuẩn 3NF kèm khóa, ràng buộc và chỉ mục SQL Server.

Tài liệu này là bản thiết kế chuẩn để triển khai **Script SQL Server (`01_CreateDatabase.sql`)** và dựng khung **Project ASP.NET MVC 5** ở bước tiếp theo.
