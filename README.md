# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD) | Buổi 2 – Bảo mật & Phân quyền JWT


---


## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.


---


## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026


---


## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-nguyenvonhathuy/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│   └── FormLogin.cs                    # Giao diện Đăng nhập hệ thống
│
└── README.md                           # Tài liệu mô tả dự án
🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.
Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.
Chọn mục Startup Project  tích chọn Multiple startup projects.
Thiết lập cột Action cho cả 2 project thành Start:
MiniSupermarket.API  Start
MiniSupermarket.WinForms  Start
Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.
Lưu ý: Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: https://localhost:7122/api/) tại FormCategoryManagement.cs và FormCustomerManagement.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.
👨‍💻 5. Tác giả
Họ tên sinh viên: [Nguyễn Võ Nhật Huy]
Mã sinh viên: [2124110215]
Lớp học phần: [CCQ2411G]


---

## 🔐 Buổi 2: Bảo mật JWT, Phân quyền & Validation

### 1. Backend (`MiniSupermarket.API`)
- **Xác thực JWT (`AuthController`):** Cung cấp endpoint `POST /api/auth/login` cấp phát JWT Token (HS256) với 2 tài khoản mẫu:
  - `admin` / `123456` (Quyền `Admin`)
  - `cashier` / `123456` (Quyền `Cashier`)
- **Bảo vệ & Phân quyền API (`[Authorize]`):**
  - `CategoriesController`: Yêu cầu đăng nhập, phân quyền riêng `admin-dashboard` (`Admin`) và `staff-pos` (`Admin, Cashier`).
  - `CustomersController`: Cho phép `Admin, Cashier` xem/thêm/sửa/tìm kiếm; chỉ `Admin` được phép xóa (`DELETE`).
- **Validation (Data Annotations):** Ràng buộc dữ liệu đầu vào cho `Customer` (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`).

### 2. WinForms Client (`MiniSupermarket.WinForms`)
- **`FormLogin`:** Màn hình đăng nhập hệ thống, gọi API `/api/auth/login` để lấy JWT Token.
- **`SessionManager`:** Lưu trữ `JwtToken` và `CurrentRole` dùng chung cho toàn ứng dụng.
- **Đính kèm Bearer Token & Phân quyền giao diện:** Cập nhật `FormCategoryManagement` và `FormCustomerManagement` gửi kèm `Authorization: Bearer <token>` khi gọi API; tự động khóa nút Xóa trên `FormCustomerManagement` khi đăng nhập bằng quyền `Cashier`.
