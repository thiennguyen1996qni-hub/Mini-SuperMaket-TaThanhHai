# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:**  
> - **Buổi 1:** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> - **Buổi 2:** Bảo mật & Phân quyền JWT (JSON Web Token), Validation với Data Annotations cho Web API & WinForms Client

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

* **MiniSupermarket.API (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ, cấp phát và xác thực **JWT Token (Stateless Authentication)**, phân quyền theo vai trò (`Admin` / `Cashier`) và kiểm tra tính hợp lệ dữ liệu đầu vào bằng **Data Annotations**.
* **MiniSupermarket.WinForms (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, tích hợp màn hình đăng nhập (`FormLogin`), quản lý phiên đăng nhập (`SessionManager`), tự động đính kèm **Bearer Token** vào Header khi gọi API và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ, Data Annotations
* **Bảo mật & Xác thực:** `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt` (thuật toán ký HS256)
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`, `SessionManager`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore` có cấu hình nút **Authorize** hỗ trợ Bearer Token)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 🔐 3. Các chức năng Bảo mật & Phân quyền (Buổi 2)

### 3.1. Tài khoản kiểm thử (In-Memory)
| Tài khoản (`Username`) | Mật khẩu (`Password`) | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | **Admin** | Toàn quyền quản trị (bao gồm `admin-dashboard` và Xóa khách hàng) |
| `cashier` | `123456` | **Cashier** | Truy cập `staff-pos`, Xem/Tìm kiếm/Thêm/Sửa khách hàng & nhóm hàng; **không được** truy cập `admin-dashboard` và **không được** Xóa khách hàng |

### 3.2. Phân quyền Endpoint phía Backend
* **`AuthController` (`/api/auth/login`):** Xác thực tài khoản và sinh chuỗi JWT Token có thời hạn 2 giờ chứa Claims (`ClaimTypes.Name`, `ClaimTypes.Role`).
* **`CategoriesController` (`/api/categories`):**
  * Bảo vệ toàn bộ Controller bằng `[Authorize]`.
  * `GET /api/categories/admin-dashboard` → `[Authorize(Roles = "Admin")]`.
  * `GET /api/categories/staff-pos` → `[Authorize(Roles = "Admin,Cashier")]`.
* **`CustomersController` (`/api/customers`) & `Customer` Model:**
  * Kiểm tra hợp lệ dữ liệu bằng Data Annotations: `[Required]`, `[StringLength]`, `[RegularExpression(@"^0\d{9}$")]`, `[Range(0, 1000000)]` (tự động trả về `400 BadRequest` nếu dữ liệu không hợp lệ).
  * Bảo vệ Controller bằng `[Authorize(Roles = "Admin,Cashier")]`.
  * Riêng `DELETE /api/customers/{id}` chỉ cho phép `[Authorize(Roles = "Admin")]` (tài khoản `Cashier` gọi sẽ nhận mã `403 Forbidden`).

### 3.3. Tích hợp phía WinForms Client
* **`SessionManager.cs`:** Lưu trữ tĩnh `JwtToken`, `CurrentRole`, `CurrentUsername` cùng lớp tiện ích `ApiClientService`.
* **`FormLogin.cs`:** Màn hình khởi chạy đầu tiên (`Program.cs`), gửi yêu cầu đăng nhập tới `POST /api/auth/login`, lưu Token và mở `MainForm`.
* **`MainForm.cs`:** Hiển thị thông tin tài khoản/vai trò đang đăng nhập, điều hướng tới Quản lý Nhóm hàng / Quản lý Khách hàng và hỗ trợ nút **Đăng xuất / Đổi tài khoản**.
* **`FormCategoryManagement.cs` & `FormCustomerManagement.cs`:** Đính kèm `Authorization: Bearer <token>` thông qua `GetAuthenticatedClient()`. Riêng `FormCustomerManagement` tự động khóa nút Xóa (`Xóa (Chỉ Admin)`) khi đăng nhập bằng tài khoản `Cashier`.

---

## 📁 4. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng (có Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD, Tìm kiếm & Phân quyền Admin/Staff
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Phân quyền Xóa (Admin)
│   ├── appsettings.json                # Cấu hình JwtSettings:Secret
│   └── Program.cs                      # Cấu hình JwtBearer, Swagger Authorize & Middleware
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── SessionManager.cs               # Quản lý phiên đăng nhập (JWT Token & Role) & ApiClientService
│   ├── FormLogin.cs                    # Giao diện Đăng nhập hệ thống (Form khởi chạy)
│   ├── MainForm.cs                     # Bảng điều khiển chính & Đăng xuất
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (có Bearer Token)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (có Bearer Token & phân quyền nút Xóa)
│   └── Program.cs                      # Điểm khởi chạy ứng dụng (Application.Run(new FormLogin()))
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

**Cách chạy đồng thời cả 2 Project trên Visual Studio:**

1. Mở tệp `Mini-SuperMarket-tathanhhai.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties**.
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   - `MiniSupermarket.API` → **Start**
   - `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms (`FormLogin`).

**Kiểm thử nhanh trên Swagger UI:**
1. Gọi `GET /api/categories` hoặc `GET /api/customers` khi chưa có Token → nhận **401 Unauthorized**.
2. Gọi `POST /api/auth/login` với `cashier` / `123456` → copy chuỗi `token` → bấm nút **Authorize** trên Swagger UI, nhập `Bearer <token>` rồi bấm Authorize.
3. Gọi `GET /api/categories/staff-pos` → **200 OK**; gọi `GET /api/categories/admin-dashboard` hoặc `DELETE /api/customers/1` → **403 Forbidden**.
4. Gọi `POST /api/customers` với `phoneNumber: "12345"` hoặc `rewardPoints: -10` → **400 BadRequest** kèm thông báo lỗi Data Annotations.
5. Đăng nhập lại với `admin` / `123456` → gọi `GET /api/categories/admin-dashboard` (**200 OK**) và `DELETE /api/customers/1` (**204 NoContent**).

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (`https://localhost:7123/api/`) tại WinForms khớp với cổng HTTPS đang chạy của `MiniSupermarket.API`.

---

## 👨‍💻 6. Tác giả
- **Họ tên sinh viên:** Tạ Thanh Hải
- **Mã sinh viên:** 2124110246
- **Lớp học phần:** CCQ2411G
