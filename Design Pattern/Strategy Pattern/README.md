# Strategy Design Pattern (C# / .NET)

Tài liệu tóm tắt về **Strategy Design Pattern** dựa trên ví dụ tính giá vé khuyến mãi trong project này.

---

## 1. Strategy Design Pattern là gì?

**Strategy Pattern** là một Behavioral Design Pattern cho phép bạn tách các thuật toán (hoặc hành vi) khác nhau ra thành từng class riêng biệt, cùng tuân theo một hợp đồng chung (`interface`), và có thể **hoán đổi linh hoạt lúc chạy (runtime)** mà không cần sửa code của class đang sử dụng chúng.

### Cấu trúc trong project này

| Thành phần | File trong project | Vai trò |
| :--- | :--- | :--- |
| **Strategy (Interface)** | `IPromoteStrategy.cs` | Định nghĩa hợp đồng chung `DoDiscount(double price)` |
| **Concrete Strategies** | `NoDiscountStrategy.cs`, `HalfDiscountStrategy.cs`, `QuaterDiscountStrategy.cs` | Cài đặt từng công thức giảm giá cụ thể |
| **Context** | `Ticket.cs` | Lưu giữ thông tin vé và tham chiếu `IPromoteStrategy`, ủy quyền việc tính giảm giá qua `_promoteStrategy.DoDiscount(_price)` |
| **Client** | `Program.cs` | Chọn và thay đổi strategy cho `Ticket` thông qua constructor hoặc `SetPromoteStrategy(...)` |

```mermaid
classDiagram
    class Ticket {
        -IPromoteStrategy _promoteStrategy
        -double _price
        +SetPromoteStrategy(IPromoteStrategy)
        +GetPromotePrice() double
    }
    class IPromoteStrategy {
        <<interface>>
        +DoDiscount(double price) double
    }
    class NoDiscountStrategy {
        +DoDiscount(double price) double
    }
    class HalfDiscountStrategy {
        +DoDiscount(double price) double
    }
    class QuaterDiscountStrategy {
        +DoDiscount(double price) double
    }

    Ticket --> IPromoteStrategy
    IPromoteStrategy <|.. NoDiscountStrategy
    IPromoteStrategy <|.. HalfDiscountStrategy
    IPromoteStrategy <|.. QuaterDiscountStrategy
```

---

## 2. So sánh: Không dùng vs Có dùng Strategy Pattern

### Nếu KHÔNG dùng Strategy
Toàn bộ logic giảm giá thường bị dồn vào `Ticket.GetPromotePrice()` bằng `if / else if` hoặc `switch`:
- **Vi phạm Open/Closed Principle (OCP):** Mỗi lần thêm khuyến mãi mới phải sửa trực tiếp vào `Ticket.cs`, dễ làm hỏng logic cũ.
- **Vi phạm Single Responsibility Principle (SRP):** `Ticket` vừa quản lý dữ liệu vé, vừa ôm toàn bộ công thức tính khuyến mãi.
- **Khó bảo trì & test:** Logic dính chặt vào nhau trong một hàm dài, khó tái sử dụng cho các đối tượng khác (như `Order`, `Combo`).

### Nếu DÙNG Strategy
- **Dễ mở rộng (đạt OCP):** Thêm kiểu giảm giá mới chỉ cần tạo 1 class mới implement `IPromoteStrategy`, không đụng vào `Ticket.cs`.
- **Tách biệt trách nhiệm (đạt SRP):** Mỗi strategy chỉ lo đúng 1 công thức giảm giá → ngắn gọn, dễ đọc, dễ viết unit test độc lập.
- **Đổi hành vi lúc runtime:** Cùng một đối tượng `ticket`, bạn có thể đổi qua lại giữa các chiến lược giảm giá bất cứ lúc nào bằng `SetPromoteStrategy(...)`.

---

## 3. Khi nào NÊN dùng và KHÔNG NÊN dùng?

### Nên dùng khi:
- Có **nhiều cách xử lý / nhiều thuật toán** cho cùng một tác vụ (tính giảm giá, tính phí vận chuyển, thanh toán, nén file, sắp xếp, xuất báo cáo...).
- Các quy tắc nghiệp vụ **thay đổi thường xuyên** hoặc liên tục bổ sung thêm loại mới.
- Cần **thay đổi hành vi của đối tượng lúc chạy (runtime)**.
- Code hiện tại đang có chuỗi `if / else if` hoặc `switch` dài để chọn cách xử lý.

### Không nên dùng khi:
- Chỉ có **1–2 trường hợp rất đơn giản** và gần như **không bao giờ thay đổi** (dùng Strategy sẽ tạo thêm nhiều class/file không cần thiết — *over-engineering*).
- Các nhánh xử lý chỉ khác nhau ở một tham số nhỏ (ví dụ chỉ khác mỗi hệ số giảm giá cố định) mà có thể giải quyết bằng 1 biến/tham số thay vì tạo hàng loạt class.
- Trong C# hiện đại, nếu các chiến lược cực kỳ đơn giản (chỉ 1 hàm ngắn), đôi khi dùng `Func<double, double>` (delegate/lambda) sẽ gọn hơn là tạo nhiều class riêng.

---

## 4. Tại sao dùng `interface` thay vì `abstract class`?

### Lý do ưu tiên `interface` (`IPromoteStrategy`)
1. **Không có code hoặc dữ liệu dùng chung:**
   `NoDiscountStrategy`, `HalfDiscountStrategy`, `QuaterDiscountStrategy` không chia sẻ field hay đoạn logic chung nào; mỗi class chỉ cài đặt công thức riêng trong `DoDiscount`. `interface` đủ để định nghĩa hợp đồng mà không kéo theo ràng buộc kế thừa.
2. **Đúng ngữ nghĩa thiết kế:**
   - `interface` biểu diễn **"có khả năng làm gì" (can-do)** — đúng với bản chất hoán đổi hành vi của Strategy.
   - `abstract class` biểu diễn **"là một loại gì" (is-a)** và dùng để chia sẻ trạng thái/code chung.
3. **C# chỉ cho đơn kế thừa class, nhưng cho đa thực thi interface:**
   Một class chỉ kế thừa được tối đa **1 `abstract class`**, nhưng có thể implement **nhiều `interface`** cùng lúc:
   ```csharp
   // Hợp lệ: 1 class cha + nhiều interface
   class VipPromotion : BaseCampaign, IPromoteStrategy, IExpirable, ILoggable { ... }
   ```
   Nhờ đó, một class đã kế thừa từ lớp cha khác vẫn có thể đóng vai trò là `IPromoteStrategy` mà không bị kẹt giới hạn đơn kế thừa.
4. **Giảm phụ thuộc (Loose Coupling) & dễ Unit Test / DI:**
   `Ticket` chỉ phụ thuộc vào một hợp đồng thuần túy, rất dễ mock khi viết unit test hoặc đăng ký vào Dependency Injection container trong .NET.

### Khi nào nên dùng `abstract class`?
Chỉ khi các strategy **thật sự có phần dữ liệu hoặc logic dùng chung lặp đi lặp lại** (ví dụ: mọi strategy đều cần validate `price >= 0`, kiểm tra hạn khuyến mãi `ExpireDate`, hoặc ghi log trước khi tính tiền).

Trong trường hợp đó, cách làm chuẩn nhất là **kết hợp cả hai**:
- Giữ `IPromoteStrategy` làm hợp đồng để `Ticket` phụ thuộc vào.
- Tạo thêm `abstract class PromoteStrategyBase : IPromoteStrategy` để chứa phần code/field dùng chung cho các strategy con kế thừa.

