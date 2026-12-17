using System.Data;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class ReviewRepository
    {
        public bool HasDeliveredOrderForVehicle(int customerId, int vehicleId)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.Orders o
                JOIN dbo.OrderItems oi ON oi.OrderId = o.OrderId
                WHERE o.CustomerId = @CustomerId
                  AND oi.VehicleId = @VehicleId
                  AND o.Status = N'Delivered';";

            int count = Convert.ToInt32(DbHelper.ExecuteScalar(sql,
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@VehicleId", vehicleId)));

            return count > 0;
        }

        public DataRow? GetOwnReview(int customerId, int vehicleId)
        {
            const string sql = @"
                SELECT ReviewId, VehicleId, CustomerId, Rating, Comment, AdminReply, IsVisible, CreatedAt
                FROM dbo.Reviews
                WHERE CustomerId = @CustomerId AND VehicleId = @VehicleId;";

            DataTable dt = DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@VehicleId", vehicleId));

            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        public void UpsertReview(int vehicleId, int customerId, byte rating, string? comment)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.Reviews WHERE VehicleId = @VehicleId AND CustomerId = @CustomerId)
                    UPDATE dbo.Reviews
                    SET Rating = @Rating, Comment = @Comment
                    WHERE VehicleId = @VehicleId AND CustomerId = @CustomerId;
                ELSE
                    INSERT INTO dbo.Reviews (VehicleId, CustomerId, Rating, Comment)
                    VALUES (@VehicleId, @CustomerId, @Rating, @Comment);";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@VehicleId", vehicleId),
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@Rating", rating),
                new SqlParameter("@Comment", string.IsNullOrWhiteSpace(comment) ? DBNull.Value : comment.Trim()));
        }

        public void DeleteOwnReview(int reviewId, int customerId)
        {
            const string sql = "DELETE FROM dbo.Reviews WHERE ReviewId = @ReviewId AND CustomerId = @CustomerId;";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@ReviewId", reviewId),
                new SqlParameter("@CustomerId", customerId));
        }

        public DataTable GetVehicleReviews(int vehicleId)
        {
            const string sql = @"
                SELECT r.ReviewId, u.FullName AS CustomerName, r.Rating, r.Comment, r.AdminReply, r.CreatedAt
                FROM dbo.Reviews r
                JOIN dbo.Users u ON u.UserId = r.CustomerId
                WHERE r.VehicleId = @VehicleId AND r.IsVisible = 1
                ORDER BY r.CreatedAt DESC;";

            return DbHelper.ExecuteDataTable(sql, new SqlParameter("@VehicleId", vehicleId));
        }

        public DataTable GetAllReviews(int? franchiseId)
        {
            const string sql = @"
                SELECT r.ReviewId, f.Name AS FranchiseName, b.BrandName + N' ' + v.Model AS Vehicle,
                       u.FullName AS CustomerName, r.Rating, r.Comment, r.AdminReply, r.IsVisible, r.CreatedAt
                FROM dbo.Reviews r
                JOIN dbo.Vehicles v ON v.VehicleId = r.VehicleId
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                JOIN dbo.Users u ON u.UserId = r.CustomerId
                WHERE (@FranchiseId IS NULL OR v.FranchiseId = @FranchiseId)
                ORDER BY r.CreatedAt DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public void SetVisibility(int reviewId, bool isVisible)
        {
            const string sql = "UPDATE dbo.Reviews SET IsVisible = @IsVisible WHERE ReviewId = @ReviewId;";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@IsVisible", isVisible),
                new SqlParameter("@ReviewId", reviewId));
        }

        public void SetAdminReply(int reviewId, string reply)
        {
            const string sql = "UPDATE dbo.Reviews SET AdminReply = @Reply WHERE ReviewId = @ReviewId;";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Reply", reply.Trim()),
                new SqlParameter("@ReviewId", reviewId));
        }
    }
}
