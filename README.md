# 🌱 HỆ THỐNG QUẢN LÝ CỬA HÀNG BÁN LẺ - SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

> **Tên đề tài:** Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Rau sạch Đà Lạt Farm  
> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Lộ trình Thực hành Đồ án:**  
> - **Buổi 1:** Xây dựng RESTful Web API & Kết nối WinForms Client (CRUD)  
> - **Buổi 2:** Bảo mật & Phân quyền JWT (JSON Web Token), Validation với Data Annotations  
> - **Buổi 3:** Tích hợp Microsoft SQL Server, Entity Framework Core Code-First, Migrations & Quản lý Khách hàng (`Customers`)  
> - **Buổi 4:** Thiết kế Kiến trúc Giao diện WinForms Shell (Sidebar & Main Workspace), Điều hướng Form động & Phân quyền 3 Vai trò (`Admin` / `Cashier` / `Warehouse`)

---

## 🏗️ 1. Kiến trúc Hệ thống & Giao diện WinForms Single-Form Shell (Buổi 4)

Hệ thống được hoàn thiện theo mô hình **3 tầng chuẩn doanh nghiệp (WinForms Shell Client ↔ ASP.NET Core Web API ↔ SQL Server 6 bảng cốt lõi)**:

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                                FormMainShell (1280 x 720)                   │
├────────────────────┬────────────────────────────────────────────────────────┤
│  panelSidebar      │  panelTopHeader (Tiêu đề nghiệp vụ & Phiên nhân viên)  │
│  (Width = 230)     ├────────────────────────────────────────────────────────┤
│  🛒 MiniMart POS   │                                                        │
│  - btnPOS          │  panelMainContent (Dock = Fill)                        │
│  - btnCategory     │                                                        │
│  - btnProduct      │  [Vùng nhúng động các Form con: TopLevel = false]      │
│  - btnCustomer     │  - FormPOS (Quầy bán hàng & Quét Barcode, F9)          │
│  - btnReports      │  - FormCategoryManagement (Danh mục nhóm hàng)         │
│  - btnUserManage   │  - FormProductManagement (Sản phẩm & Tồn kho)          │
│  ────────────────  │  - FormCustomerManagement (Khách hàng & Tích điểm)     │
│  🚪 btnLogout      │  - FormQuickReport (Báo cáo doanh thu 3 thẻ KPI)       │
│                    │  - FormUserManagement (Quản trị 15+ tài khoản RBAC)    │
└────────────────────┴────────────────────────────────────────────────────────┘
```

* **Nhúng động Form con (`OpenChildForm`):** Sử dụng `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`, tự động giải phóng Form cũ trước khi nạp Form mới, đồng bộ tiêu đề trên `lblTitle` và làm nổi bật nút menu đang chọn (`HighlightActiveButton`).
* **Phân quyền hai lớp (Defense-in-Depth):**
  1. **Lớp Hiển thị (UI Sidebar):** `ApplyRolePermissions()` tự động ẩn/hiện menu theo đúng vai trò và mở ngay màn hình chuyên môn mặc định (`OpenDefaultScreenByRole()`).
  2. **Lớp Hành động & API (Action & Backend Guard):** Kiểm tra trực tiếp `SessionManager.CurrentRole` tại các sự kiện click (đặc biệt trên `FormQuickReport` / `btnReports_Click`) kết hợp `[Authorize(Roles = "...")]` tại Web API.

---

## 🔐 2. Bảng Phân quyền 3 Vai trò (RBAC) & Bộ 15 Tài khoản Kiểm thử

### 2.1. Ma trận Phân quyền Nghiệp vụ
| Vai trò (`Role`) | Form mở mặc định | Các Form con được cấp phép | Chức năng bị chặn tuyệt đối |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | Tất cả 6 Form (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`) | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** *(Thu ngân)* | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý danh mục/kho hàng, Xem báo cáo doanh thu, Quản trị tài khoản |
| **Warehouse** *(Thủ kho)* | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý khách hàng, Xem báo cáo doanh thu, Quản trị tài khoản |

### 2.2. Bộ 15 Tài khoản Mẫu đã Seed sẵn trong SQL Server (Mật khẩu chung: `123456`)
| Nhóm vai trò | Danh sách `Username` (Mật khẩu: `123456`) |
| :--- | :--- |
| **Admin** (4 TK) | `admin01` *(Nguyễn Quản Trị)*, `admin02` *(Trần Giám Đốc)*, `admin_backup` *(Đặng Hỗ Trợ)*, `supervisor` *(Mai Giám Sát)* |
| **Cashier** (6 TK) | `cashier01` *(Lê Thu Ngân)*, `cashier02` *(Phạm Bán Hàng)*, `cashier03` *(Hoàng Thu Ngân)*, `cashier04` *(Vũ Thị Quầy)*, `cashier05` *(Đỗ Bán Lẻ)*, `cashier06` *(Hồ Ca Chiều)* |
| **Warehouse** (5 TK) | `ware01` *(Ngô Quản Kho)*, `ware02` *(Bùi Kiểm Kê)*, `ware03` *(Dương Thủ Kho)*, `ware04` *(Lý Nhập Hàng)*, `ware05` *(Trương Vận Chuyển)* |

---

## 🗄️ 3. Cơ sở dữ liệu SQL Server (Đủ 6 Bảng Cốt lõi Đồ án & EF Core Migrations)

Cơ sở dữ liệu **`TaThanhHaiMiniSupermarketDb`** được quản lý hoàn toàn bằng **EF Core Code-First Migrations**:
1. **`Users`:** Lưu trữ 15 tài khoản nhân viên, vai trò (`Admin` / `Cashier` / `Warehouse`) và trạng thái khóa (`IsActive`).
2. **`Categories`:** 15 nhóm hàng rau sạch & nông sản Đà Lạt Farm (*Rau ăn lá hữu cơ*, *Củ quả tươi*, *Nấm tươi*, *Dâu tây & Trái cây*, *Hoa Atiso & Trà*...).
3. **`Products`:** 15 sản phẩm rau sạch & đặc sản Đà Lạt Farm có mã vạch `8938501000001` → `8938501000015` liên kết khóa ngoại với `Categories`.
4. **`Customers`:** 15 khách hàng thân thiết mẫu, hạng thẻ (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`) và tự động cộng điểm tích lũy khi thanh toán POS.
5. **`Orders` & `OrderDetails`:** Lưu hóa đơn bán hàng tại quầy POS (15 hóa đơn & 15 chi tiết hóa đơn mẫu), tự động trừ tồn kho `StockQuantity` và tổng hợp dữ liệu thời gian thực cho `FormQuickReport`.

**Lịch sử Migrations:**
* `InitialCreateDatabase`: Tạo bảng `Categories`, `Products` & seed 5 nhóm hàng ban đầu (Buổi 3).
* `AddCustomersTable`: Tạo bảng `Customers` & seed 3 khách hàng mẫu (Bài tập mở rộng Buổi 3).
* `AddBuoi4UsersOrdersAndProductsSeed`: Tạo bảng `Users`, `Orders`, `OrderDetails` & hoàn thiện seed 15 dòng dữ liệu mẫu cho `Users`, `Categories`, `Products`, `Customers` cùng 3 hóa đơn mẫu (Buổi 4).

---

## 📁 4. Cấu trúc Solution Hoàn chỉnh

```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API (.NET 8.0)
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # EF Core DbContext (6 bảng) & Data Seeding
│   ├── Migrations/                     # Lịch sử 3 bản EF Core Migrations
│   ├── Models/
│   │   ├── User.cs                     # Bảng Users (Tài khoản & Vai trò RBAC)
│   │   ├── Category.cs                 # Bảng Categories (Nhóm hàng hóa)
│   │   ├── Product.cs                  # Bảng Products (Sản phẩm & Barcode)
│   │   ├── Customer.cs                 # Bảng Customers (Khách hàng & Điểm thưởng)
│   │   ├── Order.cs                    # Bảng Orders (Hóa đơn POS)
│   │   └── OrderDetail.cs              # Bảng OrderDetails (Chi tiết hóa đơn)
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập từ SQL Server & cấp JWT Token
│   │   ├── UsersController.cs          # Quản trị tài khoản, Reset MK, Khóa/Mở khóa (Admin)
│   │   ├── CategoriesController.cs     # CRUD & Tìm kiếm Nhóm hàng
│   │   ├── ProductsController.cs       # CRUD, Tra cứu Barcode & Lọc theo Nhóm hàng
│   │   ├── CustomersController.cs      # CRUD & Tìm kiếm Khách hàng
│   │   └── OrdersController.cs         # Thanh toán POS (Checkout) & Báo cáo KPI (QuickReport)
│   ├── appsettings.json                # ConnectionStrings:DefaultConnection & JwtSettings
│   └── Program.cs                      # Cấu hình DI DbContext, JwtBearer & Swagger
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms (.NET 8.0)
│   ├── SessionManager.cs               # Lưu phiên JWT & ApiClientService.Client dùng chung
│   ├── FormLogin.cs                    # Màn hình Đăng nhập mở vào FormMainShell
│   ├── FormMainShell.cs                # Khung giao diện chính (Sidebar + Header + Main Workspace)
│   ├── FormPOS.cs                      # Quầy bán hàng POS (Quét Barcode, Tính tiền thừa, F9)
│   ├── FormProductManagement.cs        # Quản lý Sản phẩm & Kho hàng (Lọc nhóm, CRUD)
│   ├── FormCategoryManagement.cs       # Quản lý Danh mục Nhóm hàng
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng thân thiết
│   ├── FormQuickReport.cs              # Báo cáo Doanh thu nhanh (3 thẻ KPI & Lịch sử đơn)
│   ├── FormUserManagement.cs           # Quản trị Tài khoản & Phân quyền (Admin)
│   └── Program.cs                      # Điểm khởi chạy ứng dụng
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Nhanh Buổi 4

1. Mở `Mini-SuperMarket-tathanhhai.sln` bằng Visual Studio 2022 và nhấn **F5** (đã cấu hình sẵn Multiple Startup Projects khởi chạy đồng thời `MiniSupermarket.API` và `MiniSupermarket.WinForms`).
2. **Kiểm thử luồng 3 vai trò:**
   * Đăng nhập **`cashier01` / `123456`**: Tự động vào **Quầy POS**, Sidebar chỉ hiện *Bán hàng (POS)* và *Quản lý Khách hàng*. Nhập mã vạch `8938501000001` hoặc `8938501000002` nhấn `Enter`, nhập SĐT `0901122334` nhấn `Enter`, nhập tiền khách đưa và bấm **THANH TOÁN (F9)**.
   * Bấm **Đăng xuất** → Đăng nhập **`ware01` / `123456`**: Tự động vào **Quản lý Sản phẩm**, Sidebar chỉ hiện *Quản lý Danh mục* và *Quản lý Sản phẩm* (kiểm tra tồn kho vừa tự động trừ sau giao dịch POS).
   * Bấm **Đăng xuất** → Đăng nhập **`admin01` / `123456`**: Sidebar hiện đủ **6 chức năng**. Mở **Báo cáo Doanh thu** xem 3 thẻ KPI cập nhật trực tiếp hóa đơn vừa bán, và mở **Quản trị Tài khoản** xem đủ 15 tài khoản nhân viên.

---

## 👨‍💻 6. Tác giả
- **Họ tên sinh viên:** Tạ Thanh Hải
- **Mã sinh viên:** 2124110246
- **Lớp học phần:** CCQ2411G
