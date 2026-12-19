# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:**
> - **Buổi 1:** Xây dựng RESTful Web API & Kết nối WinForms Client (CRUD)
> - **Buổi 2:** Bảo mật & Phân quyền JWT
> - **Buổi 3:** Tích hợp CSDL quan hệ (MySQL) và Entity Framework Core Code-First, Migrations & phân hệ Customers
> - **Buổi 4:** Thiết kế kiến trúc WinForms Single-Form Shell (`FormMainShell`), nhúng Form động & Điều hướng phân quyền RBAC (`Admin / Cashier / Warehouse`)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) kết nối cơ sở dữ liệu MySQL (`NhatHuy_SweetLand_POS`) thông qua Entity Framework Core Code-First (`Pomelo.EntityFrameworkCore.MySql`), xử lý nghiệp vụ, xác thực JWT và cung cấp các RESTful API bất đồng bộ (`async/await`, LINQ).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` kèm JWT Bearer Token để giao tiếp với Web API và hiển thị dữ liệu lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 9.0)
* **Backend:** ASP.NET Core Web API, Entity Framework Core 9.0 (Code-First, Migrations, `HasData`, LINQ `async/await`), `PasswordHasher<User>`, JWT Bearer (HS256)
* **Cơ sở dữ liệu:** MySQL (XAMPP) qua `Pomelo.EntityFrameworkCore.MySql`
* **Frontend:** Windows Forms App (.NET 9.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-nguyenvonhathuy-2124110215/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Controllers/
│   │   ├── AuthController.cs           # API đăng nhập & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (EF Core)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core)
│   │   ├── OrdersController.cs         # API Thanh toán POS (Checkout) & Báo cáo nhanh
│   │   ├── ProductsController.cs       # API CRUD, Tìm kiếm & Tra cứu Barcode Sản phẩm
│   │   └── UsersController.cs          # API Quản trị tài khoản & Phân quyền (Admin)
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # DbContext quản lý 6 bảng & HasData (90 bản ghi mẫu)
│   ├── Migrations/                     # Lịch sử EF Core Migrations (Initial -> SyncSeedData)
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa (1-N với Product)
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   ├── Order.cs                    # Thực thể Hóa đơn
│   │   ├── OrderDetail.cs              # Thực thể Chi tiết hóa đơn
│   │   ├── Product.cs                  # Thực thể Sản phẩm
│   │   └── User.cs                     # Thực thể Tài khoản nhân viên
│   ├── appsettings.json                # Cấu hình DefaultConnection (MySQL) & JwtSettings
│   └── Program.cs                      # Đăng ký DbContext, JWT, Swagger & MigrateAsync()
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│   ├── FormLogin.cs                    # Giao diện Đăng nhập hệ thống
│   ├── FormMainShell.cs                # Khung giao diện chính Single-Form Shell (Sidebar + Header + Workspace)
│   ├── FormPOS.cs                      # Giao diện Quầy bán hàng & Thu ngân (POS)
│   ├── FormProductManagement.cs        # Giao diện Quản lý Sản phẩm & Kho hàng
│   ├── FormQuickReport.cs              # Giao diện Báo cáo Doanh thu nhanh (Admin)
│   ├── FormUserManagement.cs           # Giao diện Quản trị Tài khoản & Phân quyền (Admin)
│   └── SessionManager.cs               # Lưu trữ JwtToken, CurrentUsername, CurrentRole & ApiClientService
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
### Cách chạy đồng thời cả 2 Project trên Visual Studio
1. Bật **MySQL** trong **XAMPP Control Panel** (port `3306`, database `NhatHuy_SweetLand_POS`).
2. Mở tệp `.sln` bằng Visual Studio.
3. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties**.
4. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
5. Thiết lập cột Action cho cả 2 project thành **Start**:
   - `MiniSupermarket.API` → `Start`
   - `MiniSupermarket.WinForms` → `Start`
6. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

*Lưu ý:* Đảm bảo cổng trong `BaseAddress` (`https://localhost:7122/api/`) ở các Form WinForms trùng khớp với cổng HTTPS đang chạy của `MiniSupermarket.API` trong `launchSettings.json`.

---

## 👨‍💻 5. Tác giả
* **Họ tên sinh viên:** Nguyễn Võ Nhật Huy
* **Mã sinh viên:** 2124110215
* **Lớp học phần:** CCQ2411G

---

## 🔐 Buổi 2: Bảo mật JWT, Phân quyền & Validation

### 1. Backend (`MiniSupermarket.API`)
- **Xác thực JWT (`AuthController`):** Endpoint `POST /api/auth/login` kiểm tra tài khoản trong bảng `Users` bằng `PasswordHasher<User>` và cấp phát JWT Token (HS256, thời hạn 2 giờ). Một số tài khoản mẫu trong `HasData`:
  - `admin` / `SweetLand@123` (Quyền `Admin`)
  - `cashier01` / `SweetLand@123` (Quyền `Cashier`)
  - `warehouse01` / `SweetLand@123` (Quyền `Warehouse`)
- **Bảo vệ & Phân quyền API (`[Authorize]`):**
  - `CategoriesController`: Yêu cầu đăng nhập; `POST`/`PUT`/`DELETE` và `admin-dashboard` chỉ dành cho `Admin`; `staff-pos` cho `Admin, Cashier`.
  - `CustomersController`: Cho phép `Admin, Cashier` xem/tìm kiếm (`GET`, `search`); chỉ `Admin` được phép thêm/sửa/xóa (`POST`, `PUT`, `DELETE`).
- **Validation (Data Annotations):** Ràng buộc dữ liệu đầu vào cho `Customer`, `Category`, `Product`, `User`, `Order`, `OrderDetail`.

### 2. WinForms Client (`MiniSupermarket.WinForms`)
- **`FormLogin`:** Màn hình đăng nhập hệ thống, gọi API `/api/auth/login` để lấy JWT Token.
- **`SessionManager`:** Lưu trữ `JwtToken` và `CurrentRole` dùng chung cho toàn ứng dụng.
- **Đính kèm Bearer Token & Phân quyền giao diện:** `FormCategoryManagement` và `FormCustomerManagement` gửi kèm `Authorization: Bearer <token>` khi gọi API; tự động khóa nút Thêm/Sửa/Xóa khi đăng nhập không phải quyền `Admin`.

---

## 🗄️ Buổi 3: Entity Framework Core Code-First, Migrations & Phân hệ Customers

### 1. Cơ sở dữ liệu & Entity Framework Core (`MiniSupermarket.API`)
- **Kết nối MySQL:** Cấu hình `DefaultConnection` trong `appsettings.json` và đăng ký `AddDbContext<SupermarketDbContext>` với `UseMySql(...)` trong `Program.cs`.
- **DbContext & Data Seeding (`SupermarketDbContext.cs`):**
  - Quản lý 6 bảng cốt lõi: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails` kèm đầy đủ ràng buộc khóa chính, khóa ngoại và chỉ mục duy nhất (`Username`, `CategoryName`, `Barcode`, `PhoneNumber`, `OrderCode`).
  - Khai báo toàn bộ dữ liệu mẫu (15 bản ghi/bảng, tổng 90 bản ghi) trực tiếp trong `OnModelCreating` thông qua `HasData()`.
- **EF Core Migrations:**
  1. `20261212065437_InitialCreateDatabase`
  2. `20261212070538_UpdateSweetLandCategories`
  3. `20261212074808_AddCustomersTable`
  4. `20261212085050_AddRemainingTablesAndUpdateProducts`
  5. `20261218154925_SyncSeedData`
- **Tự động cập nhật DB khi khởi động:** `Program.cs` gọi `await context.Database.MigrateAsync();` để đảm bảo CSDL luôn đồng bộ.

### 2. Backend & WinForms Client
- **`CategoriesController` & `CustomersController`:** Truy vấn bất đồng bộ (`async/await`) trực tiếp với MySQL qua `SupermarketDbContext` (`AsNoTracking()`, `ToListAsync()`, `FindAsync()`, `SaveChangesAsync()`, `AnyAsync()`).
- **`FormCategoryManagement` & `FormCustomerManagement`:** Dữ liệu thêm/sửa/xóa trên WinForms được lưu bền vững vào MySQL và giữ nguyên sau khi tắt mở lại ứng dụng.

---

## 🧩 Buổi 4: Kiến trúc WinForms Single-Form Shell & Phân quyền RBAC

### 1. Kiến trúc `FormMainShell` (Single-Form Architecture)
- **Bố cục chuẩn:** `panelSidebar` bên trái (230px), `panelTopHeader` phía trên (`lblTitle` & `lblUserInfo`), `panelMainContent` ở trung tâm (`Dock = Fill`), `panelUserFooter` (`btnLogout`).
- **Nhúng Form con động (`OpenChildForm`):** Đóng form cũ (`_activeForm.Close()`), thiết lập `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`, đồng bộ tiêu đề và làm nổi bật nút đang chọn (`HighlightActiveButton`).
- **Danh sách Form con động:**
  - `FormPOS`: Quét mã vạch, giỏ hàng, tra cứu khách hàng tích điểm, tính tiền thừa, thanh toán `POST /api/orders/checkout`.
  - `FormProductManagement`: Quản lý sản phẩm & tồn kho, lọc theo danh mục, tìm theo mã vạch.
  - `FormCategoryManagement`: Quản lý nhóm hàng hóa.
  - `FormCustomerManagement`: Quản lý khách hàng thân thiết.
  - `FormQuickReport`: Báo cáo doanh thu nhanh theo ngày (Tổng hóa đơn, Doanh thu, Mặt hàng bán chạy nhất) kèm bảo vệ phân quyền 2 lớp.
  - `FormUserManagement`: Tạo tài khoản, đặt lại mật khẩu và khóa/mở khóa tài khoản.

### 2. Bảng phân quyền 3 vai trò (`Admin / Cashier / Warehouse`)
| Vai trò | Form mở mặc định | Các màn hình được phép truy cập | Quyền hạn bị chặn |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | Toàn bộ 6 màn hình (`POS`, `Category`, `Product`, `Customer`, `QuickReport`, `UserManage`) | Không bị chặn (Toàn quyền) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý kho, Danh mục, Sản phẩm, Báo cáo doanh thu, Quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Khách hàng, Báo cáo doanh thu, Quản trị tài khoản |
