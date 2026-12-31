# Giải thích dễ hiểu về Scope & Service Lifetime trong .NET

Tài liệu này giúp bạn hiểu rõ **Scoped là gì**, tại sao cần **`CreateScope()`** trong `DataExtensions.cs`, và phân biệt **3 vòng đời (Lifetime)** trong ASP.NET Core — đặc biệt dành cho bạn nào đã có nền tảng **Node.js** hoặc **Java (Spring Boot)**.

---

## 1. Trước hết: Dependency Injection (DI) là gì?

Trước khi hiểu `Scoped`, hãy nhớ lại cách bạn làm việc với object trong code:

- **Cách thủ công (tự `new`):** Mỗi chỗ cần dùng `GameStoreContext` bạn lại tự `new GameStoreContext(...)` và tự truyền chuỗi kết nối, tự `Dispose()` khi xong → rất rối và dễ quên đóng kết nối DB.
- **Cách dùng DI (Dependency Injection) của .NET:**
  1. Ở `Program.cs`, bạn **đăng ký trước** các công cụ cần dùng vào một "kho quản lý" gọi là **DI Container** (`builder.Services`).
  2. Lúc nào endpoint hoặc class cần dùng, bạn chỉ việc **khai báo ở tham số** (ví dụ `(GameStoreContext db)`), .NET sẽ **tự tạo, tự truyền vào, và tự dọn dẹp** giúp bạn.

> Khi đăng ký một service vào `builder.Services`, bạn phải trả lời câu hỏi:
> **"Mỗi lần có người xin dùng service này, tôi nên tạo mới hoàn toàn, dùng chung theo từng request, hay dùng chung cho cả app?"**
>
> Câu trả lời cho câu hỏi đó chính là **Service Lifetime** (gồm `Transient`, `Scoped`, `Singleton`).

---

## 2. "Scope" và `Scoped` nghĩa là gì?

- **Scope** = _Phạm vi / một phiên làm việc_.
- Trong Web API ASP.NET Core, **1 Scope mặc định = 1 HTTP Request** (tính từ lúc client gửi request lên server cho tới khi server trả response xong).
- Khi một service được đăng ký là **`Scoped`**:
  1. Khi có HTTP Request tới, .NET tạo **1 bản (instance)** của service đó.
  2. Trong suốt quá trình xử lý request đó, dù đi qua bao nhiêu file/hàm/service khác nhau, tất cả đều **dùng chung đúng 1 bản** đó.
  3. Khi request trả kết quả xong, **Scope đóng lại** và service đó **tự động bị hủy** (đóng kết nối DB, giải phóng RAM).
  4. Sang HTTP Request tiếp theo (hoặc của người dùng khác), .NET tạo ra **1 bản hoàn toàn mới**.

```mermaid
flowchart LR
    subgraph Req1["HTTP Request 1 (Khách A)"]
        S1["Service 1"] --> L1["GameStoreContext #1 (Xanh)"]
        S2["Service 2"] --> L1
    end

    subgraph Req2["HTTP Request 2 (Khách B)"]
        S3["Service 1"] --> L2["GameStoreContext #2 (Tím)"]
        S4["Service 2"] --> L2
    end
```

---

## 3. So sánh 3 loại Lifetime trong .NET

| Kiểu trong .NET    | Cách tạo & hủy                                                                              | Ví dụ ngoài đời (Siêu thị)                                                              | Tương đương Java (Spring Boot)                | Hay dùng cho                                                  |
| :----------------- | :------------------------------------------------------------------------------------------ | :-------------------------------------------------------------------------------------- | :-------------------------------------------- | :------------------------------------------------------------ |
| **`AddSingleton`** | Tạo **1 lần duy nhất** lúc app khởi động, sống tới lúc tắt app. Mọi request đều dùng chung. | **Máy lạnh** của siêu thị — cả ngày ai vào cũng dùng chung 1 hệ thống.                  | `@Scope("singleton")` _(mặc định của Spring)_ | Config (`IConfiguration`), Cache toàn cục                     |
| **`AddScoped`**    | Tạo **1 lần cho mỗi HTTP Request**, dùng chung trong request đó, xong request là hủy.       | **Giỏ hàng** — mỗi lượt khách cầm 1 giỏ đi qua các quầy, tính tiền xong là trả lại giỏ. | `@RequestScope` / `@Scope("request")`         | **`DbContext` (`GameStoreContext`)**, thông tin User hiện tại |
| **`AddTransient`** | **Mỗi lần gọi là tạo mới**, kể cả trong cùng 1 request hỏi 2 lần vẫn ra 2 object khác nhau. | **Ly giấy uống nước** — mỗi lần cần lấy 1 cái mới, dùng xong bỏ luôn.                   | `@Scope("prototype")`                         | Các helper/validator nhỏ, không giữ state                     |

### Quy đổi nhanh sang Node.js (Express / Fastify)

- **`Singleton`**: Biến/instance tạo ở ngoài cùng của file `server.js` (như `const cache = new Map()`), mọi request vào đều dùng chung.
- **`Scoped`**: Thứ bạn gắn vào từng request trong middleware (như `req.db = createDbSession()` ở đầu request, và đóng lại ở sự kiện `res.on('finish', ...)`).
- **`Transient`**: Gọi `new Helper()` ngay bên trong từng hàm mỗi khi cần dùng.

---

## 4. Tại sao `GameStoreContext` (`DbContext`) lại là `Scoped`?

Khi bạn gọi `builder.Services.AddSqlServer<GameStoreContext>(...)`, EF Core tự động đăng ký `GameStoreContext` với vòng đời **`Scoped`**. Lý do:

1. **Tại sao KHÔNG thể là `Singleton`?**
   `DbContext` không hỗ trợ chạy đa luồng (not thread-safe). Nếu dùng `Singleton` (cả app dùng chung 1 `GameStoreContext`), khi 2 người bấm gọi API cùng lúc, EF Core sẽ đụng độ dữ liệu và **crash ngay**.
2. **Tại sao KHÔNG nên là `Transient`?**
   Giả sử trong 1 API `POST /games`, bạn có `GameService` và `AuditLogService` đều ghi xuống DB. Nhờ `Scoped`, cả 2 service **dùng chung 1 `GameStoreContext`** (1 kết nối DB, có thể gom vào 1 transaction). Nếu là `Transient`, mỗi service mở một kết nối riêng rất tốn tài nguyên và khó đồng bộ.

---

## 5. Giải mã `CreateScope()` trong `DataExtensions.cs`

Bây giờ nhìn lại 3 dòng code trong `data/DataExtensions.cs` của bạn:

```csharp
public static void MigrateDb(this WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
    dbContext.Database.Migrate();
}
```

**Câu hỏi:** _Tại sao không lấy thẳng `app.Services.GetRequiredService<GameStoreContext>()` mà phải gọi `CreateScope()`?_

**Trả lời:**

- `GameStoreContext` là **`Scoped`** — nó bắt buộc phải sống bên trong một **Scope** (bình thường là 1 HTTP Request).
- Nhưng `MigrateDb` chạy **lúc server vừa mới khởi động** (trước `app.Run()`), lúc này **chưa có bất kỳ HTTP Request nào cả**, tức là chưa có Scope nào tồn tại.
- Nếu bạn lấy thẳng `GameStoreContext` từ `app.Services` (cấp toàn cục / Root), .NET sẽ **chặn và báo lỗi ngay** vì không cho phép dịch vụ `Scoped` sống trôi nổi ngoài Scope (nếu sống ở Root nó sẽ biến thành `Singleton` mất!).
- Vì vậy ta phải:
  1. `using var scope = app.Services.CreateScope();` → **Tự mở tạm một Scope giả** (giống giả lập 1 lượt làm việc). Chữ `using` đảm bảo hết hàm là Scope tự đóng.
  2. `scope.ServiceProvider.GetRequiredService<GameStoreContext>();` → **Lấy `GameStoreContext` từ trong Scope tạm đó**.
  3. `dbContext.Database.Migrate();` → Chạy migration xong, thoát hàm là `scope` tự hủy, kết nối DB đóng lại sạch sẽ.

---

## 6. Lỗi kinh điển người mới hay gặp: "Captive Dependency"

Có một quy tắc vàng trong .NET DI bạn nên nhớ:

> **Không bao giờ inject một service `Scoped` vào bên trong một service `Singleton`.**

Ví dụ sai:

```csharp
// SAI: MyCache là Singleton (sống mãi mãi), nhưng lại giữ GameStoreContext (chỉ sống 1 request)
public class MyCache(GameStoreContext db) { ... }
builder.Services.AddSingleton<MyCache>();
```

Nếu làm vậy, `GameStoreContext` bị "nhốt" bên trong `Singleton` và không bao giờ được hủy sau request → gây lỗi rò rỉ bộ nhớ, dữ liệu cũ bị kẹt hoặc crash khi nhiều request chạy song song. (.NET có cơ chế tự phát hiện lỗi này ở môi trường `Development` và báo lỗi ngay khi `Build()`.)

---

## 7. Tóm tắt 3 ý cần nhớ nhất

1. **`Scoped`** = Tạo **1 lần cho mỗi HTTP Request**, dùng chung suốt request đó, xong request thì tự hủy.
2. **`DbContext` luôn là `Scoped`** để vừa an toàn khi nhiều người dùng cùng lúc, vừa dùng chung được kết nối trong cùng 1 request.
3. **`CreateScope()`** chỉ dùng khi bạn cần mượn một service `Scoped` ở **ngoài HTTP Request** (như lúc khởi động app chạy `MigrateDb`, hoặc trong background job).
