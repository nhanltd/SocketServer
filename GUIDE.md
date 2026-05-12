# Hướng dẫn chi tiết Dự án C# Socket Web Server

Tài liệu này cung cấp cái nhìn tổng quan và chi tiết về cấu trúc, luồng hoạt động và các mẫu thiết kế (Design Patterns) được sử dụng trong dự án Web Server xây dựng từ Socket.

## 1. Hướng dẫn tạo dự án

Dự án được xây dựng dưới dạng một ứng dụng Console trong .NET.

**Các bước khởi tạo:**
1. Mở terminal và tạo mới project:
   ```bash
   dotnet new console -n SocketServer
   ```
2. Cấu trúc thư mục cần có:
   * `HttpServer.cs`: Lớp xử lý kết nối TCP.
   * `HttpRequest.cs` & `HttpResponse.cs`: Lớp xử lý giao thức HTTP.
   * `ChatManager.cs` & `UserRepository.cs`: Quản lý dữ liệu (Singleton).
   * `PageBuilder.cs`: Tạo giao diện HTML (Builder).
   * `Program.cs`: Nơi chứa logic điều hướng (Routing).
   * `users.json`: File lưu trữ thông tin người dùng.

3. Chạy dự án:
   ```bash
   dotnet run
   ```

---

## 2. Luồng hoạt động (Workflow)

Hệ thống hoạt động theo mô hình Request-Response cơ bản của giao thức HTTP:

1.  **Lắng nghe (Listen):** `HttpServer` sử dụng `TcpListener` để lắng nghe kết nối tại cổng 8080.
2.  **Chấp nhận (Accept):** Khi có client (trình duyệt) kết nối, một luồng xử lý bất đồng bộ (`HandleClientAsync`) được tạo ra.
3.  **Phân tích (Parse):** `HttpRequest.Parse` đọc dữ liệu thô từ Stream và chuyển đổi thành đối tượng `HttpRequest` (bao gồm Method, Path, Headers, Cookies, FormData).
4.  **Điều hướng (Routing):** Trong `Program.cs`, hàm `HandleRequest` sẽ kiểm tra Method và Path để quyết định logic xử lý.
5.  **Tạo phản hồi (Response):** Sử dụng `PageBuilder` để tạo HTML hoặc `HttpResponse.Redirect` để chuyển trang.
6.  **Gửi dữ liệu:** `HttpResponse.GetBytes()` chuyển đổi phản hồi thành mảng byte chuẩn HTTP để gửi về trình duyệt.
7.  **Đóng kết nối:** Kết nối TCP được đóng ngay sau khi gửi phản hồi.

---

## 3. Các Endpoint (Đường dẫn API)

Hệ thống cung cấp 5 endpoint chính:

| Endpoint | Method | Chức năng |
| :--- | :--- | :--- |
| `/` | GET | Hiển thị thông tin sinh viên và nút đăng nhập/vào chat. |
| `/login` | GET | Hiển thị trang đăng nhập. |
| `/login` | POST | Xác thực người dùng. Nếu đúng, cấp Cookie `token` và redirect tới `/chat`. |
| `/chat` | GET | Liệt kê danh sách các phòng chat và trạng thái (Online/Offline). |
| `/chat/:id` | GET | Hiển thị nội dung tin nhắn và form gửi tin nhắn trong một phòng cụ thể. |
| `/chat/:id` | POST | Nhận tin nhắn mới, cập nhật trạng thái phòng thành Online. |

---

## 4. Các Mẫu thiết kế (Design Patterns)

Dự án áp dụng 2 mẫu thiết kế quan trọng:

### Singleton Pattern
Được áp dụng cho `UserRepository` và `ChatManager`.
*   **Mục đích:** Đảm bảo chỉ có một instance duy nhất quản lý dữ liệu trong suốt vòng đời ứng dụng. Tránh việc đọc file JSON hoặc khởi tạo phòng chat nhiều lần gây xung đột.
*   **Cách dùng:** Truy cập qua thuộc tính `Instance` (ví dụ: `ChatManager.Instance`).
*   **Thread-safety:** Sử dụng `lock` để đảm bảo an toàn khi nhiều client truy cập cùng lúc.

### Builder Pattern
Được áp dụng cho lớp `PageBuilder`.
*   **Mục đích:** Giúp việc tạo các trang HTML phức tạp trở nên dễ dàng và rõ ràng hơn thông qua phương thức Fluent Interface.
*   **Cách dùng:**
    ```csharp
    var html = new PageBuilder()
        .SetTitle("My Page")
        .SetUser(username)
        .AddContent("<h1>Hello</h1>")
        .Build();
    ```
*   **Lợi ích:** Tách biệt logic giao diện (CSS, Layout) khỏi logic xử lý nghiệp vụ.

---

## 5. Quản lý Phiên (Session) & Cookie

Dự án sử dụng cơ chế Cookie để duy trì trạng thái đăng nhập:

*   **Lưu Token:** Sau khi POST `/login` thành công, server gửi header `Set-Cookie: token={username}; Path=/; HttpOnly`.
*   **Xác thực:** Trong mỗi Request, lớp `HttpRequest` sẽ phân tích header `Cookie`. Nếu có `token`, hệ thống coi như người dùng đã đăng nhập.
*   **Bảo mật:** Sử dụng cờ `HttpOnly` để ngăn chặn JavaScript phía client truy cập vào cookie, giúp giảm thiểu rủi ro tấn công XSS.

---

## 6. Logic đặc biệt (Chat Status)

*   **Trạng thái Online/Offline:** Một phòng chat được coi là **Online** nếu có hoạt động (gửi tin nhắn) trong vòng **3 phút** gần nhất.
*   **Tự động xóa lịch sử:** Khi một phòng chat chuyển từ Online sang Offline (sau 3 phút không có tin nhắn), toàn bộ lịch sử tin nhắn của phòng đó sẽ bị xóa sạch để bắt đầu phiên mới. Việc kiểm tra này diễn ra mỗi khi người dùng truy cập vào danh sách phòng hoặc vào một phòng cụ thể.

---

## 7. Lưu trữ dữ liệu

Dữ liệu người dùng được lưu trữ trong file `users.json`:
*   Khi server khởi động, `UserRepository` sẽ đọc file này vào bộ nhớ.
*   Nếu file chưa tồn tại, nó sẽ tự động tạo các user mặc định (`nntu`, `AdTekDev`).


