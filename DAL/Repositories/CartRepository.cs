using System.Data;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class CartRepository
    {
        public int GetOrCreateCartId(int customerId)
        {
            const string findSql = "SELECT CartId FROM dbo.Carts WHERE CustomerId = @CustomerId;";
            object? existing = DbHelper.ExecuteScalar(findSql, new SqlParameter("@CustomerId", customerId));
            if (existing != null && existing != DBNull.Value)
                return Convert.ToInt32(existing);

            const string insertSql = @"
                INSERT INTO dbo.Carts (CustomerId) VALUES (@CustomerId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            object? created = DbHelper.ExecuteScalar(insertSql, new SqlParameter("@CustomerId", customerId));
            return Convert.ToInt32(created);
        }

        public bool AddToCart(int customerId, int vehicleId, out string message)
        {
            int cartId = GetOrCreateCartId(customerId);

            const string checkExistingSql = "SELECT COUNT(*) FROM dbo.CartItems WHERE CartId = @CartId AND VehicleId = @VehicleId;";
            int alreadyInCart = Convert.ToInt32(DbHelper.ExecuteScalar(checkExistingSql,
                new SqlParameter("@CartId", cartId),
                new SqlParameter("@VehicleId", vehicleId)));

            if (alreadyInCart > 0)
            {
                message = "This vehicle is already in your cart.";
                return false;
            }

            const string insertSql = @"
                INSERT INTO dbo.CartItems (CartId, VehicleId)
                SELECT @CartId, VehicleId
                FROM dbo.Vehicles
                WHERE VehicleId = @VehicleId AND Status = N'Available' AND IsActive = 1;";

            int rows = DbHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@CartId", cartId),
                new SqlParameter("@VehicleId", vehicleId));

            if (rows > 0)
            {
                message = "Vehicle added to cart.";
                return true;
            }

            message = "Vehicle is no longer available.";
            return false;
        }

        public void RemoveCartItem(int cartItemId, int customerId)
        {
            const string sql = @"
                DELETE ci
                FROM dbo.CartItems ci
                JOIN dbo.Carts c ON c.CartId = ci.CartId
                WHERE ci.CartItemId = @CartItemId AND c.CustomerId = @CustomerId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@CartItemId", cartItemId),
                new SqlParameter("@CustomerId", customerId));
        }

        public void RemoveUnavailableItems(int customerId)
        {
            const string sql = @"
                DELETE ci
                FROM dbo.CartItems ci
                JOIN dbo.Carts c ON c.CartId = ci.CartId
                JOIN dbo.Vehicles v ON v.VehicleId = ci.VehicleId
                WHERE c.CustomerId = @CustomerId AND (v.Status <> N'Available' OR v.IsActive = 0);";

            DbHelper.ExecuteNonQuery(sql, new SqlParameter("@CustomerId", customerId));
        }

        public DataTable GetCartItems(int customerId)
        {
            const string sql = @"
                SELECT ci.CartItemId, v.VehicleId, v.FranchiseId, f.Name AS FranchiseName,
                       v.VehicleType, b.BrandName, v.Model, v.ManufactureYear, v.Price, v.Status
                FROM dbo.CartItems ci
                JOIN dbo.Carts c ON c.CartId = ci.CartId
                JOIN dbo.Vehicles v ON v.VehicleId = ci.VehicleId
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                WHERE c.CustomerId = @CustomerId
                ORDER BY ci.AddedAt DESC;";

            return DbHelper.ExecuteDataTable(sql, new SqlParameter("@CustomerId", customerId));
        }
    }
}
