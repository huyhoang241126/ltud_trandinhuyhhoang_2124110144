# SafeFood – Hệ thống Quản lý Bán hàng Siêu thị Mini Thịt sạch & Trứng tươi

Đề tài: **Xây dựng Hệ thống Quản lý Bán hàng kết hợp Cơ sở dữ liệu Entity Framework Core – Siêu thị Mini Thịt sạch & Trứng tươi SafeFood**
Môn: Lập trình Ứng dụng .NET Core (229162) – Sinh viên: Trần Đình Huy Hoàng – MSSV 2124110144

## Công nghệ
- ASP.NET Core Web API (.NET 8) + Swagger
- Entity Framework Core 8 **Code-First** + Migrations + Data Seeding
- Microsoft SQL Server (CSDL `SafeFoodMiniSupermarketDb`)
- WinForms Client gọi API bằng `HttpClient`

## Cấu trúc
```
MiniSupermarket.API/        Models (6 thực thể), Data (DbContext + SeedData), Controllers
MiniSupermarket.WinForms/   FormLogin, FormMainShell (khung chính), FormPOS, FormCategoryManagement,
                            FormProductManagement, FormCustomerManagement, FormQuickReport, FormUserManagement
```

## 6 bảng (3NF)
Users (15 tài khoản), Categories, Products, Customers, Orders, OrderDetails – các bảng nghiệp vụ có tối thiểu 15 dòng dữ liệu mẫu (Products 28, OrderDetails 39).
Dữ liệu hóa đơn khớp nhau: `TotalItems` = tổng `Quantity`, `FinalAmount` = tổng `LineTotal`.

## Tích hợp SQL Server & EF Core (Buổi 3)
1. Cài NuGet: `EntityFrameworkCore.SqlServer`, `.Tools`, `.Design`.
2. Cấu hình `ConnectionStrings:DefaultConnection` trong `appsettings.json`, đăng ký `AddDbContext` trong `Program.cs`.
3. Package Manager Console (Default project = MiniSupermarket.API):
   ```
   Add-Migration InitSafeFoodDatabase
   Update-Database
   ```
4. Controller dùng `async/await`, LINQ, `AsNoTracking()`.

## Phân hệ
- **Categories**: CRUD + tìm kiếm `GET /api/categories/search?keyword=`
- **Customers**: CRUD + tìm theo tên/SĐT `GET /api/customers/search?keyword=`
- **Products** (mở rộng): `with-category` (Eager Loading), `barcode/{code}`, `by-category/{id}`, `low-stock`; thuộc tính `IsLowStock` (tồn ≤ 20)

## Đăng nhập, đăng xuất và phân quyền (JWT)
- `POST /api/auth/login` trả JWT kèm vai trò; `POST /api/auth/logout`; `GET /api/auth/me`.
- Vai trò: **Admin** (toàn quyền, được xóa) · **Warehouse** (POS, Nhóm hàng, Sản phẩm) · **Cashier** (POS, Nhóm hàng, Sản phẩm, Khách hàng).
- WinForms: `FormLogin` → `FormMainShell` (menu bật/tắt theo vai trò, nút Đăng xuất quay về đăng nhập).
- 15 tài khoản mẫu, mật khẩu đều là `123456`: admin01, admin02, admin_backup, supervisor (Admin) · cashier01–06 (Cashier) · ware01–05 (Warehouse).
- Swagger: bấm **Authorize**, dán token lấy từ `/api/auth/login`.

## Buổi 4 – Giao diện Shell (Sidebar & Main Workspace) và điều hướng phân quyền

### Kiến trúc `FormMainShell` (Single-Form Architecture)
```
┌────────────────────┬───────────────────────────────────────────┐
│ panelSidebar (230) │ panelTopHeader: tiêu đề màn hình + user   │
│  Logo SafeFood POS ├───────────────────────────────────────────┤
│  btnPOS            │ panelMainContent (Dock = Fill)            │
│  btnCategory       │   nhúng động Form con:                    │
│  btnProduct        │   TopLevel = false, FormBorderStyle.None, │
│  btnCustomer       │   Dock = Fill                             │
│  btnReports        │                                           │
│  btnUserManage     │                                           │
│  [Đăng xuất]       │                                           │
└────────────────────┴───────────────────────────────────────────┘
```
- `OpenChildForm()` đóng Form con cũ (giải phóng bộ nhớ), nhúng Form mới vào `panelMainContent`, đồng bộ tiêu đề và tô sáng nút đang chọn (`HighlightActiveButton`).
- Một nguồn phiên duy nhất: lớp `Session` (token, tên, vai trò). `SessionManager` / `ApiClientService` chỉ là tên gọi theo đề, trỏ về `Session` và `ApiClient.Http`.

### Các Form con
| Form | Chức năng | API sử dụng |
|---|---|---|
| `FormPOS` | Quét mã vạch → giỏ hàng, tra cứu khách theo SĐT, tính tiền thối, thanh toán | `GET products/barcode/{code}`, `GET customers/search`, `POST orders/checkout` |
| `FormProductManagement` | Danh sách/lọc/tìm, thêm-sửa-xóa sản phẩm, tô đỏ hàng sắp hết (tồn ≤ 20) | `GET products/with-category`, `POST/PUT/DELETE products` |
| `FormUserManagement` | Danh sách tài khoản, thêm mới, đặt lại mật khẩu, khóa/mở khóa | `GET/POST users`, `PUT users/{id}/reset-password`, `PUT users/{id}/toggle-lock` |
| `FormQuickReport` | Báo cáo theo ngày: số hóa đơn, doanh thu, mặt hàng bán chạy nhất | `GET reports/daily?date=` |
| `FormCategoryManagement`, `FormCustomerManagement` | Giữ từ Buổi 3, nay nhúng trong Shell | `categories`, `customers` |

### Bảng phân quyền (RBAC)
| Vai trò | Form mặc định | Form được mở | Bị chặn |
|---|---|---|---|
| **Admin** | FormCategoryManagement | Tất cả 6 màn hình | Không |
| **Cashier** | FormPOS | FormPOS, FormCategoryManagement, FormProductManagement, FormCustomerManagement | Báo cáo, tài khoản |
| **Warehouse** | FormProductManagement | FormPOS, FormProductManagement, FormCategoryManagement | Doanh thu, tài khoản, quản lý khách hàng |

### Bảo vệ nhiều lớp (Defense-in-Depth)
1. **Giao diện**: `ApplyRolePermissions` ẩn các nút không thuộc vai trò.
2. **Action**: mỗi sự kiện bấm nút trong `FormMainShell` kiểm tra lại quyền bằng `Session.Can...` trước khi mở Form.
3. **API**: `[Authorize(Roles = ...)]` trên controller – `/api/users` và `/api/reports` chỉ Admin, `/api/orders` cho Admin + Cashier + Warehouse.

### Thanh toán POS (`POST /api/orders/checkout`)
- Giá và tên thu ngân lấy từ máy chủ (CSDL, JWT) – client chỉ gửi mã sản phẩm + số lượng.
- Chạy trong **một transaction**: kiểm tra tồn kho → trừ kho → tạo `Orders` + `OrderDetails` (mã `HDyyyyMMdd-NNN`) → cộng điểm (10.000đ = 1 điểm) và cập nhật hạng thành viên (≥100 Bạc, ≥300 Vàng, ≥500 Bạch Kim). Lỗi ở bất kỳ bước nào thì rollback toàn bộ.
- Không nhập SĐT = khách vãng lai (tự tạo khách `0000000000` ở lần đầu).

### Kiểm thử nhanh
- `admin01` → thấy đủ 6 nút; `cashier01` → POS + Danh mục + Sản phẩm + Khách hàng; `ware01` → POS + Danh mục + Sản phẩm.
- Dữ liệu mẫu có hóa đơn từ 01/10/2026 – chọn ngày này trong `FormQuickReport` để xem số liệu.
- Mở Swagger, đăng nhập `cashier01` rồi gọi `GET /api/reports/daily` → phải trả **403**.

## Chạy thử
1. Chạy `MiniSupermarket.API` (F5) → Swagger tại `https://localhost:7123/swagger`.
2. Chạy `MiniSupermarket.WinForms` → đăng nhập, dùng sidebar để mở các màn hình theo vai trò (Nhóm hàng, Sản phẩm, Khách hàng, POS, Báo cáo, Tài khoản).
3. Tắt cả hai, mở lại → dữ liệu vẫn còn trong SQL Server.
