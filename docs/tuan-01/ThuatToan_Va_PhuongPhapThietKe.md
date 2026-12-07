# THUẬT TOÁN TỰ CÀI ĐẶT & PHƯƠNG PHÁP ĐỐI CHỨNG THƯ VIỆN
## DỰ ÁN: WEBSITE QUẢNG BÁ DU LỊCH NHA TRANG

**Tài liệu tham chiếu:** Môn *Cấu trúc dữ liệu và giải thuật* (`CTDL-06-Search`, `CTDL-07-Sort`, `CTDL_ĐHBKtpHCM`) và *Lập trình hướng đối tượng (C#)*.  
**Nguyên tắc thực hiện:** Sinh viên tự cài đặt lõi **3 thuật toán cơ bản** bằng C# thuần trong 1 lớp gọn là `Algorithms/PlaceAlgorithms.cs`. Thư viện chuẩn `.NET / LINQ` chỉ dùng trong bài test để **đối chứng kết quả đúng** và **so sánh thời gian chạy (`Stopwatch`)**.

---

## 1. BA THUẬT TOÁN CỐT LÕI & PHƯƠNG PHÁP THIẾT KẾ

### Thuật toán 1: Tìm kiếm tuyến tính (`LinearSearch`)
- **Bài toán trong dự án:** Tìm kiếm địa điểm theo từ khóa người dùng nhập (khớp một phần trong tên địa điểm hoặc địa chỉ, không phân biệt hoa/thường).
- **Phương pháp thiết kế:** Duyệt tuần tự (*Sequential Search* / vét cạn có kiểm soát).
- **Cách hoạt động:** Duyệt qua từng phần tử `i = 0 .. n - 1` của danh sách `Places`, kiểm tra tên/địa chỉ có chứa từ khóa hay không, nếu khớp thì đưa vào danh sách kết quả.
- **Độ phức tạp:**
  - Thời gian: Tốt nhất $O(1)$ (nếu chỉ tìm 1 phần tử đầu), Trung bình & Xấu nhất **$O(n)$**.
  - Không gian phụ: **$O(k)$** với $k$ là số kết quả tìm được.
- **Thư viện đối chứng:** `places.Where(p => ...).ToList()` của `LINQ`.

### Thuật toán 2: Tìm kiếm nhị phân (`BinarySearch`)
- **Bài toán trong dự án:** Tra cứu nhanh một địa điểm theo mã `PlaceId` trong mảng/danh sách đã được sắp xếp tăng dần theo `PlaceId`.
- **Phương pháp thiết kế:** **Chia để trị (Divide & Conquer)**.
- **Cách hoạt động:**
  1. Đặt `left = 0`, `right = n - 1`.
  2. Tính vị trí giữa `mid = left + (right - left) / 2`.
  3. Nếu `items[mid].PlaceId == targetId` $\rightarrow$ trả về `items[mid]`.
  4. Nếu `items[mid].PlaceId < targetId` $\rightarrow$ tìm nửa phải (`left = mid + 1`); ngược lại tìm nửa trái (`right = mid - 1`).
- **Độ phức tạp:**
  - Thời gian: Tốt nhất $O(1)$, Trung bình & Xấu nhất **$O(\log n)$**.
  - Không gian phụ: **$O(1)$** (cài đặt bằng vòng lặp `while`).
- **Thư viện đối chứng:** `Array.BinarySearch(...)` hoặc `List<T>.BinarySearch(...)` của `.NET`.

### Thuật toán 3: Sắp xếp trộn (`MergeSort`)
- **Bài toán trong dự án:** Sắp xếp danh sách địa điểm trên trang Danh sách và trang Quản trị theo Tên địa điểm (`A–Z`) hoặc theo Ngày tạo (`Mới nhất`).
- **Phương pháp thiết kế:** **Chia để trị (Divide & Conquer)** và đảm bảo tính **ổn định (Stable Sort)**.
- **Cách hoạt động:**
  1. **Chia (Divide):** Chia đôi mảng hiện tại thành hai nửa `[left..mid]` và `[mid+1..right]` cho đến khi mỗi mảng con chỉ còn 1 phần tử.
  2. **Trị & Trộn (Conquer & Merge):** Đệ quy sắp xếp từng nửa rồi dùng hai con trỏ trộn hai nửa đã có thứ tự thành một mảng tăng/giảm dần hoàn chỉnh.
- **Độ phức tạp:**
  - Thời gian: **$O(n \log n)$** trong mọi trường hợp (tốt nhất, trung bình, xấu nhất).
  - Không gian phụ: **$O(n)$** cho mảng tạm khi trộn.
- **Thư viện đối chứng:** `places.OrderBy(...).ToList()` của `LINQ` / `List<T>.Sort()`.

---

## 2. CẤU TRÚC LỚP TỰ CÀI ĐẶT (`Algorithms/PlaceAlgorithms.cs`)

Giữ gọn trong một lớp tĩnh/dịch vụ duy nhất để dễ đọc, dễ bảo trì và dễ giải thích khi vấn đáp:

```csharp
namespace NhaTrangTravel.Algorithms
{
    public static class PlaceAlgorithms
    {
        // 1. Tìm kiếm tuyến tính theo từ khóa (O(n))
        public static List<Place> LinearSearchByKeyword(IList<Place> places, string keyword) { ... }

        // 2. Tìm kiếm nhị phân theo PlaceId trên mảng đã sắp xếp tăng dần (O(log n))
        public static Place BinarySearchById(IList<Place> sortedPlaces, int targetPlaceId) { ... }

        // 3. Sắp xếp trộn MergeSort theo tiêu chí truyền vào (O(n log n))
        public static List<Place> MergeSort(IList<Place> places, Comparison<Place> comparison) { ... }
    }
}
```

---

## 3. PHƯƠNG PHÁP ĐỐI CHỨNG VỚI THƯ VIỆN CHUẨN

Trong phần kiểm thử (CLO3), chạy cùng một tập dữ liệu trên **Hàm tự cài (`PlaceAlgorithms`)** và **Hàm thư viện (`.NET / LINQ`)**:
1. **Kiểm tra tính đúng đắn:** So sánh danh sách/phần tử trả về của hai bên phải **giống nhau 100%** (tập hợp kết quả, thứ tự sắp xếp, cả trường hợp mảng rỗng và không tìm thấy).
2. **So sánh hiệu năng:** Dùng `System.Diagnostics.Stopwatch` đo thời gian chạy (tính bằng mili-giây) với $n = 100$, $n = 1.000$ và $n = 10.000$ bản ghi giả lập để ghi nhận vào báo cáo bảo vệ.

| STT | Thuật toán tự cài | Phương pháp thiết kế | Độ phức tạp | Thư viện .NET đối chứng |
| :-: | :--- | :--- | :---: | :--- |
| 1 | `LinearSearchByKeyword` | Duyệt tuần tự | $O(n)$ | `LINQ Where` |
| 2 | `BinarySearchById` | Chia để trị | $O(\log n)$ | `Array.BinarySearch` |
| 3 | `MergeSort` | Chia để trị (Stable) | $O(n \log n)$ | `LINQ OrderBy` / `List.Sort` |
