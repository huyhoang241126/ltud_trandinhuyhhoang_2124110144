# Buổi 5 – ADO.NET, Stored Procedure, SqlTransaction

Sinh viên: Trần Đình Huy Hoàng – 2124110144. CSDL: `SafeFoodMiniSupermarketDb`.

## Chuẩn bị
1. Đã tạo CSDL bằng `Update-Database`.
2. Mở `Database/Lab05_StoredProcedures.sql` trong SSMS, bấm F5.
3. Máy dùng SQL Express: đổi `Server=localhost` thành `Server=.\SQLEXPRESS`.

## Nội dung
| Tiết | Vị trí | Cách chạy |
|---|---|---|
| 1 | `Lab05_Tiet1_AdoNet` | `dotnet run --project Lab05_Tiet1_AdoNet` |
| 2 + BT 2.1, 2.2 | `AdoProductController` | `/api/ado-products/...` |
| 3 + BT 3.1, 3.2 | `ReportsController`, file SQL | `/api/reports/...` (Admin) |
| 4 | `Lab05_Tiet4_Transaction` | `dotnet run --project Lab05_Tiet4_Transaction` |
| 5 + BT hủy đơn | `CheckoutController` | `POST /api/checkout`, `DELETE /api/checkout/cancel/{id}` |

## Kiểm thử trên Swagger
Đăng nhập `POST /api/auth/login` (`admin01` / `123456`), bấm **Authorize**, dán token.

1. `GET /api/ado-products/barcode/893456700001` → 200. Mã `999999999999` → 404.
2. `GET /api/reports/revenue-by-cashier` → 200.
3. Thanh toán hợp lệ → 200:
```json
{ "customerId": 1, "items": [ { "productId": 1, "quantity": 2 }, { "productId": 13, "quantity": 3 } ] }
```
Với dữ liệu gốc: tổng 286.000đ, cộng 28 điểm.

4. Vượt tồn kho → 400, không sinh hóa đơn, kho SP 1 không đổi:
```json
{ "customerId": 1, "items": [ { "productId": 1, "quantity": 1 }, { "productId": 2, "quantity": 999 } ] }
```
5. `DELETE /api/checkout/cancel/{orderId}` với `orderId` ở bước 3 → kho và điểm được hoàn lại.

Đối soát trong SSMS:
```sql
SELECT TOP 3 * FROM Orders ORDER BY OrderId DESC;
SELECT ProductId, StockQuantity FROM Products WHERE ProductId IN (1, 2, 13);
SELECT CustomerId, RewardPoints, MembershipRank FROM Customers WHERE CustomerId = 1;
```

## Khác với bài giảng (nên biết khi vấn đáp)
- Giá và tên thu ngân lấy từ CSDL và JWT, không tin dữ liệu client gửi lên.
- Khách vãng lai là `customerId = 0` (trong đồ án, ID 15 là khách thật).
- Số lượng <= 0 bị từ chối; dùng `UPDLOCK` để hai quầy không bán quá tồn kho.
- Hủy đơn chỉ dành cho Admin.

## Kết quả mong đợi của `revenue-by-cashier` (dữ liệu gốc)
| Thu ngân | Số đơn | Doanh thu | Điểm |
|---|---|---|---|
| cashier03 | 2 | 1,306,000 | 129 |
| cashier06 | 2 | 1,249,000 | 124 |
| cashier01 | 3 | 983,000 | 97 |
| cashier02 | 2 | 915,000 | 91 |
| cashier05 | 2 | 532,000 | 52 |
| cashier04 | 2 | 503,000 | 50 |
| cashier07 | 2 | 450,000 | 44 |

Tổng: 7 thu ngân, 5,938,000đ.

Lưu ý: dữ liệu mẫu có hóa đơn của `cashier07` nhưng bảng Users không có tài khoản này.
