using System.Data;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class ReportRepository
    {
        public DataRow GetDashboardKpis(int? franchiseId = null)
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Franchises WHERE IsActive = 1
                        AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId)) AS ActiveFranchises,
                    (SELECT COUNT(*) FROM dbo.Vehicles WHERE Status = N'Available' AND IsActive = 1
                        AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId)) AS StockCount,
                    (SELECT COUNT(*) FROM dbo.Orders WHERE Status <> N'Cancelled'
                        AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId)) AS TotalOrders,
                    (SELECT COUNT(*) FROM dbo.Orders WHERE Status = N'Pending'
                        AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId)) AS PendingOrders,
                    (SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Orders WHERE Status <> N'Cancelled'
                        AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId)) AS Revenue,
                    (SELECT ISNULL(AVG(CAST(r.Rating AS FLOAT)), 0)
                     FROM dbo.Reviews r
                     JOIN dbo.Vehicles v ON v.VehicleId = r.VehicleId
                     WHERE r.IsVisible = 1
                       AND (@FranchiseId IS NULL OR v.FranchiseId = @FranchiseId)) AS AvgRating;";

            DataTable dt = DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
            return dt.Rows[0];
        }

        public DataTable GetMonthlySales(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT FORMAT(OrderDate, 'yyyy-MM') AS Month,
                       COUNT(*) AS Orders,
                       SUM(TotalAmount) AS Sales
                FROM dbo.Orders
                WHERE Status <> N'Cancelled'
                  AND OrderDate BETWEEN @From AND @To
                  AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId)
                GROUP BY FORMAT(OrderDate, 'yyyy-MM')
                ORDER BY Month;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetFranchisePerformance(DateTime from, DateTime to)
        {
            const string sql = @"
                SELECT f.Name AS Franchise, f.City, f.CommissionPct,
                       COUNT(o.OrderId) AS Orders,
                       ISNULL(SUM(o.TotalAmount), 0) AS Sales,
                       ISNULL(SUM(o.TotalAmount * f.CommissionPct / 100.0), 0) AS RoyaltyDue
                FROM dbo.Franchises f
                LEFT JOIN dbo.Orders o
                    ON o.FranchiseId = f.FranchiseId
                   AND o.Status <> N'Cancelled'
                   AND o.OrderDate BETWEEN @From AND @To
                GROUP BY f.Name, f.City, f.CommissionPct
                ORDER BY Sales DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to));
        }

        public DataTable GetCarVsBikeShare(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT v.VehicleType, COUNT(*) AS SoldCount, SUM(oi.UnitPrice) AS TotalSales
                FROM dbo.OrderItems oi
                JOIN dbo.Vehicles v ON v.VehicleId = oi.VehicleId
                JOIN dbo.Orders o ON o.OrderId = oi.OrderId
                WHERE o.Status <> N'Cancelled'
                  AND o.OrderDate BETWEEN @From AND @To
                  AND (@FranchiseId IS NULL OR o.FranchiseId = @FranchiseId)
                GROUP BY v.VehicleType;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetTopBrands(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT TOP 5 b.BrandName, v.VehicleType, COUNT(*) AS SoldUnits, SUM(oi.UnitPrice) AS TotalSales
                FROM dbo.OrderItems oi
                JOIN dbo.Vehicles v ON v.VehicleId = oi.VehicleId
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Orders o ON o.OrderId = oi.OrderId
                WHERE o.Status <> N'Cancelled'
                  AND o.OrderDate BETWEEN @From AND @To
                  AND (@FranchiseId IS NULL OR o.FranchiseId = @FranchiseId)
                GROUP BY b.BrandName, v.VehicleType
                ORDER BY SoldUnits DESC, TotalSales DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetSalesReport(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT o.OrderId, o.OrderDate, f.Name AS Franchise, u.FullName AS Customer,
                       b.BrandName + N' ' + v.Model AS Vehicle, v.VehicleType, oi.UnitPrice, o.Status
                FROM dbo.Orders o
                JOIN dbo.OrderItems oi ON oi.OrderId = o.OrderId
                JOIN dbo.Vehicles v ON v.VehicleId = oi.VehicleId
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = o.FranchiseId
                JOIN dbo.Users u ON u.UserId = o.CustomerId
                WHERE o.OrderDate BETWEEN @From AND @To
                  AND (@FranchiseId IS NULL OR o.FranchiseId = @FranchiseId)
                ORDER BY o.OrderDate DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetInventoryReport(int? franchiseId = null)
        {
            const string sql = @"
                SELECT f.Name AS Franchise, v.VehicleType, v.Status, COUNT(*) AS Units,
                       SUM(v.Price) AS StockValue
                FROM dbo.Vehicles v
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                WHERE v.IsActive = 1
                  AND (@FranchiseId IS NULL OR v.FranchiseId = @FranchiseId)
                GROUP BY f.Name, v.VehicleType, v.Status
                ORDER BY f.Name, v.VehicleType, v.Status;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetOrderReport(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT o.OrderId, o.OrderDate, f.Name AS Franchise, u.FullName AS Customer,
                       o.TotalAmount, o.Status, p.Method AS PaymentMethod, p.Status AS PaymentStatus
                FROM dbo.Orders o
                JOIN dbo.Franchises f ON f.FranchiseId = o.FranchiseId
                JOIN dbo.Users u ON u.UserId = o.CustomerId
                LEFT JOIN dbo.Payments p ON p.OrderId = o.OrderId
                WHERE o.OrderDate BETWEEN @From AND @To
                  AND (@FranchiseId IS NULL OR o.FranchiseId = @FranchiseId)
                ORDER BY o.OrderDate DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetCustomerReport(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT u.UserId, u.FullName, u.Email, u.Phone,
                       COUNT(o.OrderId) AS TotalOrders,
                       ISNULL(SUM(CASE WHEN o.Status <> N'Cancelled' THEN o.TotalAmount ELSE 0 END), 0) AS TotalSpent
                FROM dbo.Users u
                LEFT JOIN dbo.Orders o
                    ON o.CustomerId = u.UserId
                   AND o.OrderDate BETWEEN @From AND @To
                   AND (@FranchiseId IS NULL OR o.FranchiseId = @FranchiseId)
                WHERE u.Role = N'Customer'
                GROUP BY u.UserId, u.FullName, u.Email, u.Phone
                ORDER BY TotalSpent DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetReviewReport(DateTime from, DateTime to, int? franchiseId = null)
        {
            const string sql = @"
                SELECT r.ReviewId, f.Name AS Franchise, b.BrandName + N' ' + v.Model AS Vehicle,
                       u.FullName AS Customer, r.Rating, r.Comment, r.IsVisible, r.CreatedAt
                FROM dbo.Reviews r
                JOIN dbo.Vehicles v ON v.VehicleId = r.VehicleId
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                JOIN dbo.Users u ON u.UserId = r.CustomerId
                WHERE r.CreatedAt BETWEEN @From AND @To
                  AND (@FranchiseId IS NULL OR v.FranchiseId = @FranchiseId)
                ORDER BY r.CreatedAt DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@From", from),
                new SqlParameter("@To", to),
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }
    }
}
