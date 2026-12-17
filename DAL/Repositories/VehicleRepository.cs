using System.Data;
using Car___Bike_Reselling.Models;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class VehicleRepository
    {
        public DataTable SearchAvailable(
            string? vehicleType,
            int? brandId,
            decimal? minPrice,
            decimal? maxPrice,
            int? minYear,
            string? fuelType,
            string? transmission,
            string? condition,
            string? city,
            decimal? minRating,
            string? keyword,
            string sortBy)
        {
            string orderByClause = sortBy switch
            {
                "Price: Low to High" => "ORDER BY v.Price ASC",
                "Price: High to Low" => "ORDER BY v.Price DESC",
                "Year: Newest" => "ORDER BY v.ManufactureYear DESC",
                "Mileage: Lowest" => "ORDER BY v.Mileage ASC",
                "Rating: Highest" => "ORDER BY AvgRating DESC, ReviewCount DESC",
                _ => "ORDER BY v.CreatedAt DESC"
            };

            string sql = $@"
                SELECT v.VehicleId, v.FranchiseId, v.BrandId, v.VehicleType, b.BrandName,
                       v.Model, v.ManufactureYear, v.Price, v.Mileage, v.FuelType,
                       v.Transmission, v.Color, v.Condition, v.RegistrationNo,
                       f.Name AS FranchiseName, f.City,
                       ISNULL(AVG(CAST(r.Rating AS DECIMAL(3,2))), 0) AS AvgRating,
                       COUNT(r.ReviewId) AS ReviewCount
                FROM dbo.Vehicles v
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                LEFT JOIN dbo.Reviews r ON r.VehicleId = v.VehicleId AND r.IsVisible = 1
                WHERE v.IsActive = 1 AND v.Status = N'Available' AND f.IsActive = 1
                  AND (@VehicleType IS NULL OR v.VehicleType = @VehicleType)
                  AND (@BrandId IS NULL OR v.BrandId = @BrandId)
                  AND (@MinPrice IS NULL OR v.Price >= @MinPrice)
                  AND (@MaxPrice IS NULL OR v.Price <= @MaxPrice)
                  AND (@MinYear IS NULL OR v.ManufactureYear >= @MinYear)
                  AND (@FuelType IS NULL OR v.FuelType = @FuelType)
                  AND (@Transmission IS NULL OR v.Transmission = @Transmission)
                  AND (@Condition IS NULL OR v.Condition = @Condition)
                  AND (@City IS NULL OR f.City = @City)
                  AND (@Keyword IS NULL OR v.Model LIKE N'%' + @Keyword + N'%' OR b.BrandName LIKE N'%' + @Keyword + N'%')
                GROUP BY v.VehicleId, v.FranchiseId, v.BrandId, v.VehicleType, b.BrandName,
                         v.Model, v.ManufactureYear, v.Price, v.Mileage, v.FuelType,
                         v.Transmission, v.Color, v.Condition, v.RegistrationNo,
                         f.Name, f.City, v.CreatedAt
                HAVING (@MinRating IS NULL OR ISNULL(AVG(CAST(r.Rating AS DECIMAL(3,2))), 0) >= @MinRating)
                {orderByClause};";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@VehicleType", (object?)vehicleType ?? DBNull.Value),
                new SqlParameter("@BrandId", (object?)brandId ?? DBNull.Value),
                new SqlParameter("@MinPrice", (object?)minPrice ?? DBNull.Value),
                new SqlParameter("@MaxPrice", (object?)maxPrice ?? DBNull.Value),
                new SqlParameter("@MinYear", (object?)minYear ?? DBNull.Value),
                new SqlParameter("@FuelType", (object?)fuelType ?? DBNull.Value),
                new SqlParameter("@Transmission", (object?)transmission ?? DBNull.Value),
                new SqlParameter("@Condition", (object?)condition ?? DBNull.Value),
                new SqlParameter("@City", (object?)city ?? DBNull.Value),
                new SqlParameter("@MinRating", (object?)minRating ?? DBNull.Value),
                new SqlParameter("@Keyword", string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : keyword.Trim()));
        }

        public DataTable GetByFranchise(int? franchiseId)
        {
            const string sql = @"
                SELECT v.VehicleId, v.FranchiseId, f.Name AS FranchiseName, v.BrandId, b.BrandName,
                       v.VehicleType, v.Model, v.ManufactureYear, v.Price, v.Mileage,
                       v.FuelType, v.Transmission, v.Color, v.Condition, v.RegistrationNo,
                       v.Description, v.ImageUrl, v.Status, v.CreatedAt
                FROM dbo.Vehicles v
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                WHERE v.IsActive = 1
                  AND (@FranchiseId IS NULL OR v.FranchiseId = @FranchiseId)
                ORDER BY v.VehicleId DESC;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@FranchiseId", (object?)franchiseId ?? DBNull.Value));
        }

        public DataTable GetDetailsById(int vehicleId)
        {
            const string sql = @"
                SELECT v.*, b.BrandName, f.Name AS FranchiseName, f.City, f.Address AS FranchiseAddress, f.Phone AS FranchisePhone,
                       ISNULL((SELECT AVG(CAST(r.Rating AS DECIMAL(3,2))) FROM dbo.Reviews r WHERE r.VehicleId = v.VehicleId AND r.IsVisible = 1), 0) AS AvgRating,
                       (SELECT COUNT(*) FROM dbo.Reviews r WHERE r.VehicleId = v.VehicleId AND r.IsVisible = 1) AS ReviewCount
                FROM dbo.Vehicles v
                JOIN dbo.Brands b ON b.BrandId = v.BrandId
                JOIN dbo.Franchises f ON f.FranchiseId = v.FranchiseId
                WHERE v.VehicleId = @VehicleId;";

            return DbHelper.ExecuteDataTable(sql, new SqlParameter("@VehicleId", vehicleId));
        }

        public int Insert(Vehicle v)
        {
            const string sql = @"
                INSERT INTO dbo.Vehicles
                    (FranchiseId, BrandId, VehicleType, Model, ManufactureYear, Price, Mileage,
                     FuelType, Transmission, Color, Condition, RegistrationNo, Description, ImageUrl, Status, IsActive)
                VALUES
                    (@FranchiseId, @BrandId, @VehicleType, @Model, @ManufactureYear, @Price, @Mileage,
                     @FuelType, @Transmission, @Color, @Condition, @RegistrationNo, @Description, @ImageUrl, @Status, 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object? id = DbHelper.ExecuteScalar(sql, BuildVehicleParameters(v));
            return Convert.ToInt32(id);
        }

        public void Update(Vehicle v)
        {
            const string sql = @"
                UPDATE dbo.Vehicles
                SET BrandId = @BrandId,
                    VehicleType = @VehicleType,
                    Model = @Model,
                    ManufactureYear = @ManufactureYear,
                    Price = @Price,
                    Mileage = @Mileage,
                    FuelType = @FuelType,
                    Transmission = @Transmission,
                    Color = @Color,
                    Condition = @Condition,
                    RegistrationNo = @RegistrationNo,
                    Description = @Description,
                    ImageUrl = @ImageUrl,
                    Status = @Status
                WHERE VehicleId = @VehicleId AND FranchiseId = @FranchiseId;";

            var parameters = new List<SqlParameter>(BuildVehicleParameters(v))
            {
                new("@VehicleId", v.VehicleId)
            };
            DbHelper.ExecuteNonQuery(sql, parameters.ToArray());
        }

        public void SoftDelete(int vehicleId, int franchiseId)
        {
            const string sql = @"
                UPDATE dbo.Vehicles
                SET IsActive = 0
                WHERE VehicleId = @VehicleId AND FranchiseId = @FranchiseId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@VehicleId", vehicleId),
                new SqlParameter("@FranchiseId", franchiseId));
        }

        public void UpdateStatus(int vehicleId, string status, int franchiseId)
        {
            const string sql = @"
                UPDATE dbo.Vehicles
                SET Status = @Status
                WHERE VehicleId = @VehicleId AND FranchiseId = @FranchiseId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@VehicleId", vehicleId),
                new SqlParameter("@Status", status),
                new SqlParameter("@FranchiseId", franchiseId));
        }

        private static SqlParameter[] BuildVehicleParameters(Vehicle v)
        {
            return new[]
            {
                new SqlParameter("@FranchiseId", v.FranchiseId),
                new SqlParameter("@BrandId", v.BrandId),
                new SqlParameter("@VehicleType", v.VehicleType),
                new SqlParameter("@Model", v.Model.Trim()),
                new SqlParameter("@ManufactureYear", v.ManufactureYear),
                new SqlParameter("@Price", v.Price),
                new SqlParameter("@Mileage", v.Mileage),
                new SqlParameter("@FuelType", v.FuelType),
                new SqlParameter("@Transmission", v.Transmission),
                new SqlParameter("@Color", v.Color.Trim()),
                new SqlParameter("@Condition", v.Condition),
                new SqlParameter("@RegistrationNo", v.RegistrationNo.Trim()),
                new SqlParameter("@Description", (object?)v.Description ?? DBNull.Value),
                new SqlParameter("@ImageUrl", (object?)v.ImageUrl ?? DBNull.Value),
                new SqlParameter("@Status", v.Status)
            };
        }
    }
}
