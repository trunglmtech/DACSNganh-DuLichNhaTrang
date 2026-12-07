# THIẾT KẾ LÕI THUẬT TOÁN TỰ CÀI VÀ PHƯƠNG PHÁP ĐỐI CHỨNG THƯ VIỆN
## DỰ ÁN: WEBSITE QUẢNG BÁ DU LỊCH NHA TRANG

**Tài liệu tham chiếu:**
- Môn **Cấu trúc dữ liệu và giải thuật** (`CTDL-01-Basic_concepts`, `CTDL-03-Tree-01..04`, `CTDL-06-Search-01..02`, `CTDL-07-Sort`, `CTDL-Lab04-Cay_nhi_phan_tim_kiem`, `CTDL-Lab05-Cay_can_bang-AVL`, `CTDL_ĐHBKtpHCM`).
- Môn **Lập trình hướng đối tượng (C# & UML)** (`C# 12 in a Nutshell`, `OOAD_with_UML`).
- **Nguyên tắc bắt buộc:** Sinh viên tự cài đặt lõi thuật toán bằng C# thuần (không phụ thuộc hàm xử lý có sẵn của thư viện); chỉ sử dụng thư viện chuẩn `.NET` / `LINQ` để **đối chứng kết quả đúng** và **so sánh hiệu năng (benchmark)**.

---

## PHẦN 1. NGUYÊN TẮC THIẾT KẾ & KIẾN TRÚC ĐỐI CHỨNG (CUSTOM CORE VS. LIBRARY REFERENCE)

### 1.1. Kiến trúc phân tách theo OOP (Strategy Pattern & Interface)
Để đảm bảo mã nguồn sạch sẽ, có thể hoán đổi dễ dàng giữa **bản tự cài đặt** (chạy thực tế trong nghiệp vụ) và **bản thư viện đối chứng** (chạy trong kiểm thử/benchmark), toàn bộ lõi thuật toán được đặt trong thư mục/namespace `Algorithms/` và tuân thủ các Interface chuẩn:

```csharp
namespace NhaTrangTravel.Algorithms.Contracts
{
    // 1. Tìm kiếm chuỗi (KMP tự cài vs. string.IndexOf / Contains)
    public interface ITextSearcher
    {
        bool ContainsMatch(string text, string pattern);
        int IndexOfFirstMatch(string text, string pattern);
    }

    // 2. Sắp xếp danh sách địa điểm (MergeSort/QuickSort tự cài vs. LINQ OrderBy / List.Sort)
    public interface IPlaceSorter<T>
    {
        void Sort(T[] items, Comparison<T> comparison);
    }

    // 3. Chọn Top-K phần tử nổi bật (Min-Heap tự cài vs. OrderByDescending().Take(k))
    public interface ITopKSelector<T>
    {
        T[] SelectTopK(T[] items, int k, Comparison<T> comparison);
    }

    // 4. Bảng băm tự cài (Separate Chaining vs. System.Collections.Generic.Dictionary)
    public interface ICustomHashMap<TKey, TValue>
    {
        void Put(TKey key, TValue value);
        bool TryGet(TKey key, out TValue value);
        bool ContainsKey(TKey key);
    }
}
```

### 1.2. Quy trình đối chứng 2 bước (Verification & Benchmark)
Mỗi thuật toán tự cài đặt đều có một lớp kiểm thử đối chứng tương ứng trong tầng `Tests/` (CLO3):
1. **Đối chứng tính đúng đắn (Correctness Equivalence):**
   - Chạy cùng bộ dữ liệu đầu vào (trường hợp rỗng, 1 phần tử, dữ liệu đã sắp xếp, đảo ngược, trùng khóa, tiếng Việt có dấu/không dấu, ký tự đặc biệt) trên cả **Lõi tự cài** và **Thư viện chuẩn .NET**.
   - Khẳng định kết quả đầu ra trùng khớp 100% (cùng tập bản ghi, cùng thứ tự với thuật toán sắp xếp ổn định).
2. **Đối chứng hiệu năng (Performance Benchmark):**
   - Dùng `System.Diagnostics.Stopwatch` đo thời gian thực thi (ms) và bộ nhớ cấp phát trên các kích thước dữ liệu giả lập $n \in \{100,\, 1.000,\, 10.000\}$ để kiểm chứng thực nghiệm cận tiệm cận Big-$O$ đã phân tích ở Tuần 1.

---

## PHẦN 2. 5 THUẬT TOÁN CỐT LÕI ÁP DỤNG TRONG DỰ ÁN

### Thuật toán 1: Tìm kiếm chuỗi KMP (Knuth-Morris-Pratt) + Chuẩn hóa Tiếng Việt
- **Bài toán trong dự án:** Tìm kiếm địa điểm du lịch theo từ khóa nhập từ thanh tìm kiếm (`PlaceName`, `Address`, `ShortDescription`), hỗ trợ du khách gõ không dấu (ví dụ gõ `"thap ba"` vẫn khớp `"Tháp Bà Ponagar"`).
- **Phương pháp thiết kế:**
  - **Quy hoạch động (Dynamic Programming):** Tiền xử lý mẫu tìm kiếm `pattern` (độ dài $M$) để xây dựng mảng tiền tố **LPS** (*Longest Proper Prefix which is also Suffix*).
  - **Chuẩn hóa chuỗi (Preprocessing):** Tự cài bảng ánh xạ ký tự tiếng Việt có dấu sang không dấu và chuyển chữ thường (`NormalizeVietnamese`) bằng mảng/từ điển ánh xạ ký tự trước khi so khớp.
- **Ý tưởng cốt lõi:** Khi so khớp tại vị trí $i$ của văn bản (độ dài $N$) và $j$ của mẫu xảy ra sai khác, thuật toán không quay lui con trỏ $i$ trên văn bản mà nhảy $j \leftarrow \text{LPS}[j - 1]$, đảm bảo con trỏ $i$ chỉ đi tới tuyến tính.
- **Độ phức tạp:**
  - Thời gian: Tiền xử lý $O(M)$, tìm kiếm $O(N)$ $\Rightarrow$ tổng **$O(N + M)$** trong mọi trường hợp (tốt hơn vét cạn $O(N \cdot M)$).
  - Không gian phụ: **$O(M)$** cho mảng `LPS`.
- **Thư viện đối chứng:** `string.IndexOf(pattern, StringComparison.OrdinalIgnoreCase)` / `string.Contains(...)` của .NET.

---

### Thuật toán 2: Sắp xếp Trộn (MergeSort — Stable) & Sắp xếp Nhanh (QuickSort — Median-of-Three)
- **Bài toán trong dự án:** Sắp xếp danh sách địa điểm hiển thị theo nhiều tiêu chí khác nhau ở trang Danh sách và trang Quản trị (theo tên A–Z, lượt xem giảm dần, giá vé tăng/giảm dần, ngày tạo mới nhất).
- **Phương pháp thiết kế:** **Chia để trị (Divide & Conquer)**.
  - **MergeSort (dùng khi cần tính ổn định — *Stable Sort*):** Chia đôi mảng liên tục tới kích thước $1$, rồi trộn hai nửa đã sắp xếp bằng con trỏ kép. Đảm bảo giữ nguyên thứ tự tương đối của các địa điểm có cùng giá trị tiêu chí (ví dụ cùng giá vé hoặc cùng lượt xem).
  - **QuickSort cải tiến (*Median-of-Three Pivot*):** Chọn phần tử chốt (`pivot`) là trung vị của 3 phần tử `(left, mid, right)` để tránh suy biến $O(n^2)$ khi dữ liệu đã gần sắp xếp; phân hoạch theo sơ đồ Hoare/Lomuto và đệ quy hai phía.
- **Độ phức tạp:**
  - **MergeSort:** Thời gian **$O(n \log n)$** ở mọi trường hợp (tốt nhất, trung bình, xấu nhất); Không gian phụ **$O(n)$** cho mảng tạm khi trộn.
  - **QuickSort (Median-of-Three):** Thời gian trung bình **$O(n \log n)$**, xấu nhất $O(n^2)$ (rất hiếm nhờ chọn trung vị 3 điểm); Không gian phụ **$O(\log n)$** cho ngăn xếp đệ quy.
- **Thư viện đối chứng:** `System.Linq.Enumerable.OrderBy(...)` (dùng Stable QuickSort trong .NET) và `List<T>.Sort(...)` (dùng IntroSort trong .NET).

---

### Thuật toán 3: Cây Nhị Phân Tìm Kiếm Cân Bằng (AVL Tree) & Tìm Kiếm Nhị Phân (Binary Search)
- **Bài toán trong dự án:**
  - Duy trì bộ chỉ mục trong bộ nhớ đệm cho các địa điểm theo `PlaceId` hoặc theo `TicketPrice` (giá vé tham quan) để tra cứu nhanh theo khóa và lọc địa điểm trong khoảng giá vé $[P_{\min}, P_{\max}]$.
  - Kết hợp **Tìm kiếm nhị phân (Binary Search)** trên mảng địa điểm đã sắp xếp theo `TicketPrice` / `PlaceName` để tìm biên trái (`lower_bound`) và biên phải (`upper_bound`).
- **Phương pháp thiết kế:**
  - **Cấu trúc Cây cân bằng (Self-Balancing BST — AVL Tree):** Mỗi nút lưu `Height`; sau mỗi thao tác chèn/xóa, tính hệ số cân bằng $\text{BF} = \text{height}(left) - \text{height}(right) \in \{-1, 0, +1\}$. Nếu $|\text{BF}| > 1$, thực hiện 1 trong 4 phép xoay chuẩn: **LL (Right Rotate), RR (Left Rotate), LR (Left-Right), RL (Right-Left)**.
  - **Chia để trị (Binary Search):** Thu hẹp không gian tìm kiếm đi một nửa sau mỗi bước so sánh.
- **Độ phức tạp:**
  - Chiều cao cây AVL luôn bị chặn bởi $h < 1.44 \log_2(n + 2) = O(\log n)$.
  - Tìm kiếm / Chèn / Xóa trên AVL: **$O(\log n)$** thời gian, **$O(n)$** không gian lưu cây.
  - Tìm kiếm khoảng giá $[P_{\min}, P_{\max}]$ trên cây AVL hoặc bằng Binary Search (`lower_bound`/`upper_bound`): **$O(\log n + k)$** (với $k$ là số địa điểm thỏa mãn).
- **Thư viện đối chứng:** `SortedDictionary<TKey, TValue>` (Red-Black Tree trong .NET) và `Array.BinarySearch(...)`.

---

### Thuật toán 4: Bảng Băm Tự Cài Đặt (Hash Table — Separate Chaining + Rehashing)
- **Bài toán trong dự án:**
  - Nhóm nhanh danh sách địa điểm theo `CategoryId` và đếm số lượng địa điểm mỗi danh mục (phục vụ thanh lọc và Dashboard Admin) trong một lượt duyệt.
  - Kiểm tra nhanh trùng lặp `Slug` hoặc `Username` khi Admin nhập liệu hàng loạt / kiểm tra trong bộ nhớ đệm.
- **Phương pháp thiết kế:**
  - **Kỹ thuật Băm (Hashing) & Xử lý đụng độ bằng Dây chuyền tách biệt (*Separate Chaining*):**
    - Hàm băm đa thức cho chuỗi (*Polynomial Rolling Hash*): $H(s) = \left(\sum_{i=0}^{L-1} s[i] \cdot B^i\right) \bmod M$ (với $B = 31$ hoặc $131$, $M$ là số nguyên tố) và nén chỉ số bucket $idx = (hash \ \& \ \text{0x7FFFFFFF}) \bmod capacity$.
    - Mỗi bucket là một danh sách liên kết đơn tự cài (`HashNode<TKey, TValue>`).
    - **Tự động mở rộng (*Rehashing*):** Khi hệ số tải $\alpha = \frac{\text{count}}{\text{capacity}} > 0.75$, nhân đôi kích thước bảng (lên số nguyên tố kế tiếp) và băm lại toàn bộ phần tử.
- **Độ phức tạp:**
  - Thời gian trung bình cho `Put`, `TryGet`, `ContainsKey`: **$O(1)$** (trường hợp xấu nhất nếu mọi khóa đụng độ: $O(n)$).
  - Nhóm/đếm $n$ địa điểm theo danh mục: **$O(n)$** (thay vì $O(n \cdot m)$ nếu lồng vòng lặp).
  - Độ phức tạp không gian: **$O(n + \text{capacity})$**.
- **Thư viện đối chứng:** `System.Collections.Generic.Dictionary<TKey, TValue>`.

---

### Thuật toán 5: Chọn Top-K Địa Điểm Nổi Bật / Gợi Ý Liên Quan (Min-Heap Kích Thước $K$)
- **Bài toán trong dự án:**
  - Trang chủ cần lấy **Top-$K$ địa điểm nổi bật/xem nhiều nhất** ($K = 6$).
  - Trang chi tiết cần lấy **Top-$K$ địa điểm liên quan** cùng danh mục có lượt xem hoặc điểm đánh giá cao nhất ($K = 4$).
- **Phương pháp thiết kế:** **Tham lam (Greedy) kết hợp Cấu trúc Đống Nhị Phân (*Min-Heap*)**:
  - Duy trì một **Min-Heap** tự cài trên mảng có kích thước cố định tối đa $K$, trong đó phần tử gốc `heap[0]` luôn là phần tử **nhỏ nhất** trong nhóm $K$ phần tử tốt nhất hiện tại.
  - Duyệt qua từng địa điểm trong $n$ địa điểm:
    - Nếu số phần tử trong heap $< K$: chèn vào cuối và thực hiện `SiftUp` (*Heapify Up*).
    - Nếu số phần tử đã đủ $K$ và phần tử mới lớn hơn `heap[0]`: thay `heap[0]` bằng phần tử mới và thực hiện `SiftDown` (*Heapify Down*).
  - Cuối cùng lấy $K$ phần tử từ heap ra theo thứ tự giảm dần.
- **Độ phức tạp:**
  - Thời gian: **$O(n \log K)$** — tối ưu hơn hẳn cách sắp xếp toàn bộ mảng rồi cắt lấy $K$ phần tử ($O(n \log n)$) khi $K \ll n$.
  - Không gian phụ: **$O(K)$** (rất tiết kiệm RAM, không cần cấp phát thêm mảng $O(n)$).
- **Thư viện đối chứng:** `items.OrderByDescending(...).Take(k).ToArray()` của `LINQ`.

---

## PHẦN 3. BẢNG TỔNG HỢP THUẬT TOÁN — PHƯƠNG PHÁP THIẾT KẾ — ĐỐI CHỨNG

| STT | Thuật toán tự cài (Lõi C#) | Bài toán trong dự án | Phương pháp thiết kế | Thời gian | Không gian | Thư viện .NET đối chứng |
| :-: | :--- | :--- | :--- | :---: | :---: | :--- |
| 1 | **KMP + Chuẩn hóa tiếng Việt** | Tìm kiếm địa điểm theo từ khóa (có/không dấu) | Quy hoạch động (mảng LPS) | $O(N + M)$ | $O(M)$ | `string.IndexOf` / `Contains` |
| 2 | **MergeSort & QuickSort (Median-of-3)** | Sắp xếp danh sách địa điểm đa tiêu chí | Chia để trị (Divide & Conquer) | $O(n \log n)$ | $O(n)$ / $O(\log n)$ | `LINQ OrderBy` / `List.Sort` |
| 3 | **AVL Tree & Binary Search** | Chỉ mục bộ nhớ, tra cứu & lọc khoảng giá vé | Cây cân bằng (LL/RR/LR/RL) & Chia để trị | $O(\log n)$ / $O(\log n + k)$ | $O(n)$ / $O(1)$ | `SortedDictionary` / `Array.BinarySearch` |
| 4 | **Hash Table (Separate Chaining)** | Nhóm/đếm địa điểm theo danh mục, kiểm tra trùng | Băm đa thức + Danh sách liên kết + Rehashing | $O(1)$ TB ($O(n)$ nhóm) | $O(n)$ | `Dictionary<TKey, TValue>` |
| 5 | **Min-Heap Top-K** | Lấy Top-$K$ địa điểm nổi bật & gợi ý liên quan | Tham lam + Đống nhị phân (`SiftUp/SiftDown`) | $O(n \log K)$ | $O(K)$ | `OrderByDescending().Take(k)` |

---

## PHẦN 4. KẾT LUẬN ÁP DỤNG VÀO ĐỒ ÁN

1. Toàn bộ 5 thuật toán trên sẽ được **sinh viên tự cài đặt từ đầu bằng C# thuần** trong tầng `Algorithms/` khi bước vào giai đoạn lập trình (CLO3).
2. Mọi hàm xử lý tương ứng trong `.NET Framework / LINQ` chỉ dùng trong bộ **Test Đối Chứng (`AlgorithmBenchmarkTests`)** để:
   - Chứng minh thuật toán tự cài cho **kết quả chính xác tuyệt đối** như thư viện chuẩn.
   - Ghi lại số liệu **so sánh thời gian chạy thực tế** đưa vào báo cáo và slide bảo vệ (CLO4).
