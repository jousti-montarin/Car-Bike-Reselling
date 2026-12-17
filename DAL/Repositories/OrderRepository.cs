using System.Data;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class OrderRepository
    {
        public int CheckoutFranchise(int customerId, int franchiseId, string address, string method)
        {
            using SqlConnection conn = DbHelper.OpenConnection();
            using var cmd = new SqlCommand("dbo.sp_Checkout", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@CustomerId", customerId));
            cmd.Parameters.Add(new SqlParameter("@FranchiseId", franchiseId));
            cmd.Parameters.Add(new SqlParameter("@Address", address.Trim()));
            cmd.Parameters.Add(new SqlParameter("@Method", method));

            var orderIdParam = new SqlParameter("@OrderId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(orderIdParam);

            cmd.ExecuteNonQuery();
            return Convert.ToInt32(orderIdParam.Value);
        }

        public DataTable GetCustomerOrders(int customerId)
        {
            const string sql = @"
                SELECT o.OrderId, o.OrderDate, f.Name AS FranchiseName, o.TotalAmount,
                       o.Status, p.Method AS PaymentMethod, p.Status AS PaymentStatus,
                       o.ShippingAddress
                FROM dbo.Orders o
                JOIN dbo.Franchises f ON f.FranchiseId = o.FranchiseId
                LEFT JOIN dbo.Payments p ON p.OrderId = o.OrderId
                WHERE o.CustomerId = @CustomerId
                ORDER BY o.OrderDate DESC;";

            return DbHelper.ExecuteDataTable(sql, new SqlParameter("@CustomerId", customerId));
        }

        public DataTable GetFranchiseOrders(int? franchiseId)
        {
            const string sql = @"
                SELECT o.OrderId, o.OrderDate, u.FullName AS CustomerName, u.Email AS CustomerEmail,
                       f.Name AS FranchiseName, o.TotalAmount, o.Status,
                       p.Method AS PaymentMethod, p.Status AS PaymentStatus, o.ShippingAddress
                FROM dbo.Orders o
                JOIN dbo.Users u ON u.UserId = o.CustomerId
                JOIN dbo.Franchises f ON f.FranchiseId = o.FranchiseId
                LEFT JOIN dbo.Payments p ON p.OrderId = o.OrderId
                WHERE (@FranchiseId IS NULL OR o.FranchiseId = @FranchiseId)
                ORDER BY o.OrderDate DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetOrderItems(int orderId)
        {
            const string sql = @"
                SELECT oi.OrderItemId, oi.VehicleId, b.BrandName, v.Model, v.ManufactureYear,
                       v.VehicleType, v.RegistrationNo, oi.UnitPrice
                FROM dbo.OrderItems oi
                JOIN dbo.Vehicles v ON v.VehicleId = oi.VehicleId
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                WHERE oi.OrderId = @OrderId;";

            return DbHelper.ExecuteDataTable(sql, new SqlParameter("@OrderId", orderId));
        }

        public void UpdateOrderStatus(int orderId, string newStatus, int? franchiseId)
        {
            using SqlConnection conn = DbHelper.OpenConnection();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                const string updateOrderSql = @"
                    UPDATE dbo.Orders
                    SET Status = @Status
                    WHERE OrderId = @OrderId
                      AND (@FranchiseId IS NULL OR FranchiseId = @FranchiseId);";

                using (var cmd = new SqlCommand(updateOrderSql, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.Parameters.AddWithValue("@FranchiseId", (object?)franchiseId ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

                if (newStatus == "Delivered")
                {
                    const string paySql = @"
                        UPDATE dbo.Payments
                        SET Status = N'Paid', PaidAt = ISNULL(PaidAt, SYSDATETIME())
                        WHERE OrderId = @OrderId;";
                    using var payCmd = new SqlCommand(paySql, conn, tx);
                    payCmd.Parameters.AddWithValue("@OrderId", orderId);
                    payCmd.ExecuteNonQuery();
                }
                else if (newStatus == "Cancelled")
                {
                    const string releaseVehiclesSql = @"
                        UPDATE v
                        SET v.Status = N'Available'
                        FROM dbo.Vehicles v
                        JOIN dbo.OrderItems oi ON oi.VehicleId = v.VehicleId
                        WHERE oi.OrderId = @OrderId;";
                    using var relCmd = new SqlCommand(releaseVehiclesSql, conn, tx);
                    relCmd.Parameters.AddWithValue("@OrderId", orderId);
                    relCmd.ExecuteNonQuery();

                    const string refundSql = @"
                        UPDATE dbo.Payments
                        SET Status = CASE WHEN Status = N'Paid' THEN N'Refunded' ELSE N'Failed' END
                        WHERE OrderId = @OrderId;";
                    using var refCmd = new SqlCommand(refundSql, conn, tx);
                    refCmd.Parameters.AddWithValue("@OrderId", orderId);
                    refCmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
