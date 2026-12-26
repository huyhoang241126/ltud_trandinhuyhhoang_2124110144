-- Ho ten sinh vien: Tran Dinh Huy Hoang
-- Ma sinh vien: 2124110144
-- Mo ta: Stored Procedure bao cao doanh thu (Tiet 3 va bai tap 3.1, 3.2)

USE SafeFoodMiniSupermarketDb;
GO

CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CashierUsername,
           COUNT(OrderId)    AS TotalOrders,
           SUM(FinalAmount)  AS TotalRevenue,
           SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- Bai tap 3.1: tinh tron ca ngay @ToDate
CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate   DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CashierUsername,
           COUNT(OrderId)    AS TotalOrders,
           SUM(FinalAmount)  AS TotalRevenue,
           SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= CAST(@FromDate AS DATE)
      AND CreatedDate <  DATEADD(DAY, 1, CAST(@ToDate AS DATE))
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- Bai tap 3.2
CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5)
           p.ProductId,
           p.ProductName,
           SUM(d.Quantity)  AS TotalQuantity,
           SUM(d.LineTotal) AS TotalRevenue
    FROM OrderDetails d
    JOIN Products p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalQuantity DESC, TotalRevenue DESC;
END
GO
