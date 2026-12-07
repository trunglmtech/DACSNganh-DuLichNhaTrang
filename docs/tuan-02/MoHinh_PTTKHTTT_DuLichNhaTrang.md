# MÔ HÌNH PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG THÔNG TIN
## DỰ ÁN: WEBSITE QUẢNG BÁ DU LỊCH NHA TRANG

**Tài liệu tham chiếu:**
- *Giáo trình Phân tích và Thiết kế Hệ thống Thông tin* — Trần Đình Quế (2013) (UML: Use Case, Class, Sequence).
- *Kỹ thuật Phân tích và Thiết kế Hệ thống Thông tin Hướng cấu trúc* — TS. Lê Văn Phùng (BFD, DFD mức ngữ cảnh, ERD).
- **Nguyên tắc thiết kế:** Gọn gàng, chuẩn lý thuyết cơ sở ngành, sử dụng đúng **3 bảng cốt lõi** (`Users`, `Categories`, `Places`) theo CLO2 để dễ hiểu và dễ trình bày khi vấn đáp.

---

## 1. XÁC ĐỊNH TÁC NHÂN & YÊU CẦU HỆ THỐNG (CLO1)

- **2 Tác nhân (Actors):**
  1. **Du khách (`Guest`):** Truy cập xem danh sách, lọc theo danh mục, tìm kiếm từ khóa và xem chi tiết địa điểm (không cần đăng nhập).
  2. **Quản trị viên (`Admin`):** Đăng nhập để thêm, sửa, xóa danh mục và địa điểm du lịch.
- **Ràng buộc bắt buộc:**
  - Phân quyền chặt chẽ: chỉ `Admin` mới được thêm/sửa/xóa.
  - Kiểm tra hợp lệ dữ liệu cả Client và Server (`ModelState.IsValid`).
  - Bảo vệ/mã hóa mật khẩu (băm mật khẩu, không lưu plain-text).
  - Giao diện Responsive, dùng được trên điện thoại.

---

## 2. SƠ ĐỒ USE CASE (UML)

```mermaid
flowchart LR
    Guest(["Du khách"])
    Admin(["Quản trị viên (Admin)"])

    subgraph Sys["Website Quảng bá Du lịch Nha Trang"]
        UC1["UC01: Xem danh sách địa điểm"]
        UC2["UC02: Lọc theo danh mục"]
        UC3["UC03: Tìm kiếm theo từ khóa"]
        UC4["UC04: Xem chi tiết địa điểm"]
        UC5["UC05: Đăng nhập / Đăng xuất"]
        UC6["UC06: Quản lý Địa điểm (Thêm/Sửa/Xóa)"]
        UC7["UC07: Quản lý Danh mục (Thêm/Sửa/Xóa)"]
    end

    Guest --> UC1
    Guest --> UC2
    Guest --> UC3
    Guest --> UC4

    Admin --> UC5
    Admin --> UC6
    Admin --> UC7

    UC4 -. "<<extend>>" .-> UC1
    UC6 -. "<<include>>" .-> UC5
    UC7 -. "<<include>>" .-> UC5
```

---

## 3. MÔ HÌNH HƯỚNG CẤU TRÚC (BFD & DFD MỨC NGỮ CẢNH)

### 3.1. Sơ đồ Phân rã Chức năng (BFD)

```mermaid
flowchart TD
    Root["Website Quảng bá Du lịch Nha Trang"]
    Root --> F1["1. Chức năng Du khách"]
    Root --> F2["2. Chức năng Quản trị (Admin)"]

    F1 --> F11["1.1 Xem trang chủ & danh sách địa điểm"]
    F1 --> F12["1.2 Lọc theo danh mục"]
    F1 --> F13["1.3 Tìm kiếm theo từ khóa"]
    F1 --> F14["1.4 Xem chi tiết địa điểm"]

    F2 --> F21["2.1 Đăng nhập & Phân quyền"]
    F2 --> F22["2.2 Quản lý Danh mục (CRUD)"]
    F2 --> F23["2.3 Quản lý Địa điểm (CRUD)"]
```

### 3.2. Sơ đồ Luồng dữ liệu Mức 0 — Ngữ cảnh (Context DFD)

```mermaid
flowchart LR
    Guest["Du khách"]
    P0(("0. Website\nDu lịch Nha Trang"))
    Admin["Quản trị viên"]

    Guest -- "Từ khóa, Danh mục chọn,\nYêu cầu xem chi tiết" --> P0
    P0 -- "Danh sách, Kết quả tìm kiếm,\nChi tiết địa điểm" --> Guest

    Admin -- "Tài khoản đăng nhập,\nThông tin Địa điểm / Danh mục" --> P0
    P0 -- "Trang quản trị,\nThông báo kết quả" --> Admin
```

---

## 4. BIỂU ĐỒ LỚP (UML CLASS DIAGRAM)

```mermaid
classDiagram
    class User {
        +int UserId
        +string Username
        +string PasswordHash
        +string FullName
        +string Role
    }

    class Category {
        +int CategoryId
        +string CategoryName
        +string Description
        +ICollection~Place~ Places
    }

    class Place {
        +int PlaceId
        +int CategoryId
        +string PlaceName
        +string Address
        +string Description
        +string ImageUrl
        +DateTime CreatedAt
        +Category Category
    }

    Category "1" --> "0..*" Place : phân loại
```

---

## 5. THIẾT KẾ CƠ SỞ DỮ LIỆU — ERD & LƯỢC ĐỒ QUAN HỆ (3NF)

Giữ đúng **3 bảng cốt lõi** (`Users`, `Categories`, `Places`), gọn nhẹ, đạt **chuẩn 3NF**:

```mermaid
erDiagram
    CATEGORIES ||--o{ PLACES : "chứa"

    USERS {
        int UserId PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar FullName
        nvarchar Role
    }

    CATEGORIES {
        int CategoryId PK
        nvarchar CategoryName UK
        nvarchar Description
    }

    PLACES {
        int PlaceId PK
        int CategoryId FK
        nvarchar PlaceName
        nvarchar Address
        nvarchar Description
        nvarchar ImageUrl
        datetime2 CreatedAt
    }
```

### Lược đồ Quan hệ & Ràng buộc (SQL Server)
1. **`Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`)**
   - `PK_Users` (`UserId`), `UQ_Users_Username` (`Username`), `CK_Users_Role` (`Role IN ('Admin')`).
2. **`Categories` (`CategoryId`, `CategoryName`, `Description`)**
   - `PK_Categories` (`CategoryId`), `UQ_Categories_Name` (`CategoryName`).
3. **`Places` (`PlaceId`, `CategoryId`, `PlaceName`, `Address`, `Description`, `ImageUrl`, `CreatedAt`)**
   - `PK_Places` (`PlaceId`), `FK_Places_Categories` (`CategoryId` $\rightarrow$ `Categories.CategoryId`).
   - **Non-Clustered Index:** `IX_Places_CategoryId` trên `(CategoryId)` và `IX_Places_PlaceName` trên `(PlaceName)`.

---

## 6. BIỂU ĐỒ TUẦN TỰ (SEQUENCE DIAGRAM)

### 6.1. Luồng Du khách Tìm kiếm & Xem Chi tiết Địa điểm

```mermaid
sequenceDiagram
    actor Guest as Du khách
    participant Ctrl as PlacesController
    participant DB as SQL Server (EF)
    participant View as Razor View

    Guest->>Ctrl: GET /Places?keyword=ThapBa&categoryId=1
    Ctrl->>DB: Truy vấn Places theo từ khóa & CategoryId
    DB-->>Ctrl: Danh sách Place khớp điều kiện
    Ctrl->>View: Trả về View(Danh sách)
    View-->>Guest: Hiển thị danh sách Responsive

    Guest->>Ctrl: GET /Places/Details/5
    Ctrl->>DB: Tìm Place theo PlaceId = 5
    DB-->>Ctrl: Thông tin chi tiết địa điểm
    Ctrl->>View: Trả về View(Place)
    View-->>Guest: Hiển thị trang chi tiết
```

### 6.2. Luồng Admin Đăng nhập & Thêm Địa điểm

```mermaid
sequenceDiagram
    actor Admin as Quản trị viên
    participant Auth as AccountController
    participant AdminCtrl as AdminPlacesController
    participant DB as SQL Server (EF)

    Admin->>Auth: POST /Account/Login (Username, Password)
    Auth->>DB: Tìm User & kiểm tra PasswordHash
    alt Hợp lệ & Role == "Admin"
        Auth-->>Admin: Tạo Session/Cookie Admin & vào trang Quản trị
    else Sai thông tin
        Auth-->>Admin: Báo lỗi đăng nhập
    end

    Admin->>AdminCtrl: POST /Admin/Places/Create (Dữ liệu + Token)
    AdminCtrl->>AdminCtrl: Kiểm tra [Authorize] & ModelState.IsValid
    alt Hợp lệ
        AdminCtrl->>DB: INSERT INTO Places
        DB-->>AdminCtrl: Lưu thành công
        AdminCtrl-->>Admin: Chuyển về danh sách quản trị
    else Không hợp lệ hoặc chưa đăng nhập
        AdminCtrl-->>Admin: Chặn truy cập hoặc báo lỗi nhập liệu
    end
```

---

## 7. KIẾN TRÚC TỔNG THỂ ASP.NET MVC 5

```mermaid
flowchart LR
    Client["Trình duyệt (Desktop / Mobile)\nHTML5 + CSS3 Responsive"]
    Ctrl["Controllers\n(Home, Places, Account, AdminPlaces)"]
    Model["Models + PlaceAlgorithms\n(Users, Categories, Places)"]
    View["Razor Views (.cshtml)\n(Trang chủ, Chi tiết, Tìm kiếm, Quản trị)"]
    EF["Entity Framework + SQL Server\n(Users, Categories, Places)"]

    Client <-->|"HTTP Request / Response"| Ctrl
    Ctrl <--> Model
    Ctrl <--> EF
    Ctrl --> View
    View --> Client
```
