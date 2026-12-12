# Mini-SuperMarket-trandinhhuyhoang

**Hệ thống Quản lý Bán hàng kết hợp Cơ sở dữ liệu Entity Framework Core – Siêu thị Mini Thịt sạch & Trứng tươi SafeFood**

Bài thực hành Buổi 1 + Buổi 2 + Buổi 3 – Lập trình Ứng dụng .NET Core (Backend Web API + WinForms Client).

- **Buổi 1:** CRUD Nhóm hàng / Khách hàng (Web API + WinForms).
- **Buổi 2:** Bảo mật **JWT** & phân quyền Admin / Cashier, Data Annotations.
- **Buổi 3:** Thay dữ liệu In-Memory bằng **SQL Server + Entity Framework Core Code-First**, **Migrations**, truy vấn **LINQ async/await**.

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8, Controllers + Swagger, JWT Bearer, **EF Core + SQL Server**) |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8) gọi API bằng `HttpClient` + `System.Net.Http.Json` |

Thư mục chính trong `MiniSupermarket.API`:

| Thư mục / tệp | Nội dung |
|---|---|
| `Models/` | `Category.cs`, `Product.cs`, `Customer.cs` – thực thể ánh xạ bảng SQL Server |
| `Data/SupermarketDbContext.cs` | `DbContext`, cấu hình Fluent API và Data Seeding |
| `Migrations/` | Mã Migration do EF Core sinh ra (tạo bằng `Add-Migration`) |
| `Controllers/` | `AuthController`, `CategoriesController`, `CustomersController` |
| `appsettings.json` | Chuỗi kết nối `DefaultConnection` và khóa JWT |

## Cơ sở dữ liệu SQL Server (Buổi 3)

CSDL: **`TranDinhHuyHoangMiniSupermarketDb`** – tạo bằng EF Core Code-First, gồm 3 bảng (thuộc mô hình 6 bảng của đồ án: Users, Categories, Products, Customers, Orders, OrderDetails; các bảng còn lại làm ở các buổi sau).

| Bảng | Cột chính | Ghi chú |
|---|---|---|
| `Categories` | `CategoryId` (PK, Identity), `CategoryName` NVARCHAR(100), `Description` NVARCHAR(255) | Nạp sẵn **5 nhóm hàng** SafeFood |
| `Products` | `ProductId` (PK, Identity), `Barcode` NVARCHAR(50) **duy nhất**, `ProductName` NVARCHAR(150), `Price` DECIMAL(18,2), `StockQuantity` INT, `CategoryId` (FK → Categories) | Quan hệ 1 – N với `Categories`; không cho xóa nhóm hàng còn sản phẩm |
| `Customers` | `CustomerId` (PK, Identity), `CustomerName` NVARCHAR(100), `PhoneNumber` VARCHAR(15) **duy nhất**, `Address` NVARCHAR(200) null, `RewardPoints` INT mặc định 0, `MembershipRank` NVARCHAR(50) mặc định `N'Chuẩn'` | Nạp sẵn **3 khách hàng** mẫu |

**Dữ liệu mồi (Data Seeding) – 5 nhóm hàng SafeFood:**

| Id | Nhóm hàng | Mô tả |
|---|---|---|
| 1 | Thịt heo sạch | Ba rọi, nạc vai, sườn non, chân giò, thịt xay |
| 2 | Thịt bò sạch | Thăn bò, bắp bò, nạm, gầu, bò xay |
| 3 | Thịt gà & Gia cầm | Gà ta, gà công nghiệp, vịt, ngan, nội tạng gia cầm |
| 4 | Trứng tươi | Trứng gà ta, trứng gà công nghiệp, trứng vịt, trứng cút |
| 5 | Gia vị & Thực phẩm chế biến | Nước mắm, hạt nêm, dầu ăn, xúc xích, giò chả |

**Khách hàng mẫu:** Nguyễn Văn A (0901122334, Vàng, 150 điểm) · Trần Thị B (0918877665, Bạc, 50 điểm) · Lê Văn C (0983344556, Chuẩn, 10 điểm).

### Gói NuGet (project `MiniSupermarket.API`)

`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design` (cùng phiên bản 8.0.x với .NET 8). Nếu cài gói bị lỗi cache: `dotnet nuget locals all --clear`.

### Chuỗi kết nối (`appsettings.json`)

Mặc định (Windows Authentication, SQL Server cài mặc định):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TranDinhHuyHoangMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

| Tình huống | Giá trị `Server` / xác thực |
|---|---|
| SQL Server Express | `Server=.\SQLEXPRESS;...;Trusted_Connection=True;...` |
| LocalDB (đi kèm Visual Studio) | `Server=(localdb)\MSSQLLocalDB;...;Trusted_Connection=True;...` |
| Máy phòng thực hành (tài khoản `sa`) | `Server=.;Database=TranDinhHuyHoangMiniSupermarketDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` |

Máy phòng thực hành: mở SSMS → **New Query** → chạy `ALTER LOGIN sa WITH PASSWORD = '123456';` trước khi dùng tài khoản `sa`.

### Tạo CSDL bằng EF Core Migrations

Mở **Tools → NuGet Package Manager → Package Manager Console**, đặt **Default project = `MiniSupermarket.API`**, chạy lần lượt:

```powershell
Add-Migration InitialCreateDatabase
Update-Database
```

- `Add-Migration` quét các Model và sinh mã tạo bảng vào thư mục `Migrations/`.
- `Update-Database` kết nối SQL Server, tạo CSDL cùng 3 bảng và nạp 5 nhóm hàng + 3 khách hàng mẫu.
- Nếu Solution đang để nhiều Startup Project và Console báo lỗi, thêm tham số: `Add-Migration InitialCreateDatabase -StartupProject MiniSupermarket.API` (tương tự với `Update-Database`).
- Mở **SSMS** → CSDL `TranDinhHuyHoangMiniSupermarketDb` → bảng `dbo.Categories`, `dbo.Products`, `dbo.Customers` để đối soát dữ liệu.

Nhớ **commit cả thư mục `Migrations/`** lên GitHub.

## Chức năng

- **Nhóm hàng (Categories):** `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?keyword=`, `POST`, `PUT /{id}`, `DELETE /{id}` – truy vấn LINQ bất đồng bộ (`ToListAsync`, `FindAsync`, `SaveChangesAsync`, `AsNoTracking`) trực tiếp trên SQL Server. Xóa nhóm hàng còn sản phẩm trả về `409 Conflict`.
- **Khách hàng (Customers):** tương tự, tìm kiếm theo **Tên hoặc Số điện thoại**; thêm/sửa trùng SĐT trả về `409 Conflict`.
- **WinForms:** `FormLogin`, `FormMain` (menu), `FormCategoryManagement`, `FormCustomerManagement` – đầy đủ Thêm / Sửa / Xóa / Tìm kiếm / Tải lại. Dữ liệu được lưu **vĩnh viễn** trong SQL Server: tắt API và WinForms rồi mở lại vẫn còn nguyên.

## Bảo mật JWT & Phân quyền (Buổi 2)

- **`AuthController`**: `POST /api/auth/login` kiểm tra tài khoản và cấp JWT Token (HS256, hạn 2 giờ, chứa claim Name + Role).
- **Cấu hình JWT** trong `Program.cs` (`AddAuthentication` + `AddJwtBearer`, `UseAuthentication()` trước `UseAuthorization()`); khóa bí mật đọc từ `JwtSettings:Secret` trong `appsettings.json`. Swagger UI có nút **Authorize** để dán `Bearer {token}`.
- **`CategoriesController`**: gắn `[Authorize]`; `GET /api/categories/admin-dashboard` (chỉ Admin) và `GET /api/categories/staff-pos` (Admin, Cashier).
- **`CustomersController`**: `[Authorize(Roles = "Admin,Cashier")]` cho toàn bộ lớp, riêng `DELETE` chỉ **Admin**.
- **Data Annotations** trên `Customer`: `[Required]`, `[StringLength]`, `[RegularExpression]` (SĐT 10 số, bắt đầu bằng 0), `[Range]` (điểm tích lũy ≥ 0) → dữ liệu sai trả về `400 BadRequest`.
- **WinForms**: `SessionManager` (lưu Token + Role), `ApiClientService`, `FormLogin` (màn hình khởi chạy đầu tiên), mọi lời gọi API trong `FormCategoryManagement` / `FormCustomerManagement` đều gắn `Authorization: Bearer ...` qua `GetAuthenticatedClient()`; `FormCustomerManagement` khóa nút **Xóa** khi đăng nhập bằng Cashier.

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin (toàn quyền) |
| `cashier` | `123456` | Cashier (không được xóa khách hàng, không vào `admin-dashboard`) |

## Kịch bản kiểm thử

### Swagger UI – bảo mật & phân quyền (Buổi 2)

| Kịch bản | Kết quả mong đợi |
|---|---|
| `GET /api/categories` khi chưa có Token | `401 Unauthorized` |
| Đăng nhập `cashier`, `GET /api/categories/staff-pos` | `200 OK` |
| Đăng nhập `cashier`, `GET /api/categories/admin-dashboard` | `403 Forbidden` |
| Đăng nhập `admin`, `GET /api/categories/admin-dashboard` | `200 OK` |
| `GET /api/customers` khi chưa có Token | `401 Unauthorized` |
| `POST /api/customers` với SĐT `12345` hoặc `RewardPoints = -10` | `400 BadRequest` kèm thông báo lỗi |
| `cashier` gọi `DELETE /api/customers/1` | `403 Forbidden` |
| `admin` gọi `DELETE /api/customers/1` | `204 No Content` |

### Swagger UI & SQL Server – EF Core (Buổi 3)

| Kịch bản | Kết quả mong đợi |
|---|---|
| `GET /api/categories` (có Token) | `200 OK`, trả về 5 nhóm hàng SafeFood lấy từ SQL Server |
| `POST /api/categories` tạo nhóm mới | `201 Created`, `categoryId` do SQL Server tự tăng (Identity); bảng `dbo.Categories` trong SSMS có thêm dòng mới |
| `GET /api/customers` (có Token) | `200 OK`, trả về 3 khách hàng mẫu |
| `POST /api/customers` trùng SĐT đã có | `409 Conflict` |
| `GET /api/customers/search?keyword=0901` hoặc `keyword=Trần` | Trả về đúng khách hàng khớp theo SĐT / tên |
| `PUT` / `DELETE` bản ghi vừa tạo | `204 No Content`, SSMS phản ánh đúng thay đổi |

### WinForms

1. Đăng nhập `cashier` / `123456` → tải được danh sách khách hàng, Thêm / Sửa / Tìm kiếm được, nút **Xóa** bị khóa.
2. Đăng nhập `admin` / `123456` → đủ quyền Thêm, Sửa, Xóa, Tìm kiếm.
3. Thêm / Sửa / Xóa một nhóm hàng và một khách hàng → **tắt hẳn** WinForms lẫn API, chạy lại → dữ liệu vẫn còn nguyên (đã nằm trong SQL Server).

## Yêu cầu

- Visual Studio 2022 (workload *ASP.NET and web development* và *.NET desktop development*)
- .NET 8 SDK, hệ điều hành Windows (WinForms)
- Microsoft SQL Server (Express / LocalDB / Developer) và SQL Server Management Studio (SSMS)

## Cách chạy

1. Mở file `Mini-SuperMarket-trandinhhuyhoang.sln` bằng Visual Studio 2022.
2. Chỉnh chuỗi kết nối trong `MiniSupermarket.API/appsettings.json` cho khớp SQL Server trên máy, rồi chạy `Add-Migration InitialCreateDatabase` và `Update-Database` (xem mục *Tạo CSDL bằng EF Core Migrations*; nếu thư mục `Migrations/` đã có sẵn thì chỉ cần `Update-Database`).
3. Chuột phải Solution → **Configure Startup Projects…** → chọn **Multiple startup projects**, đặt `MiniSupermarket.API` (Start) và `MiniSupermarket.WinForms` (Start), API ở trên WinForms.
   - Hoặc chạy lần lượt: đặt `MiniSupermarket.API` làm Startup → **F5** (mở Swagger UI), sau đó chạy `MiniSupermarket.WinForms`.
4. Kiểm thử trên Swagger UI: `https://localhost:7123/swagger`.
5. API chạy ở `https://localhost:7123`. Nếu Visual Studio cấp port khác, sửa hằng `BaseUrl` trong `SessionManager.cs` (lớp `ApiClientService`).

## Định hướng các buổi tiếp theo

- **Buổi 4:** `ProductsController` (CRUD sản phẩm thịt sạch / trứng tươi, khóa ngoại tới nhóm hàng, tra cứu theo Barcode, Eager Loading `.Include(...)`).
- Các buổi sau: bảng `Users`, `Orders`, `OrderDetails` – nghiệp vụ bán hàng tại quầy POS.

## Thông tin sinh viên

- Họ tên sinh viên: Trần Đinh Huy Hoàng
- Mã sinh viên: 2124110144
- Lớp học phần: CCQ2411E
