using System.Data;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class BrandRepository
    {
        public DataTable GetAll(string? vehicleType = null)
        {
            const string sql = @"
                SELECT BrandId, BrandName, VehicleType
                FROM dbo.Brands
                WHERE (@VehicleType IS NULL OR VehicleType = @VehicleType)
                ORDER BY VehicleType, BrandName;";

            return DbHelper.ExecuteDataTable(sql,
                new SqlParameter("@VehicleType", (object?)vehicleType ?? DBNull.Value));
        }

        public int Insert(string brandName, string vehicleType)
        {
            const string sql = @"
                INSERT INTO dbo.Brands (BrandName, VehicleType)
                VALUES (@BrandName, @VehicleType);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object? id = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@BrandName", brandName.Trim()),
                new SqlParameter("@VehicleType", vehicleType));

            return Convert.ToInt32(id);
        }

        public void Update(int brandId, string brandName, string vehicleType)
        {
            const string sql = @"
                UPDATE dbo.Brands
                SET BrandName = @BrandName,
                    VehicleType = @VehicleType
                WHERE BrandId = @BrandId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@BrandId", brandId),
                new SqlParameter("@BrandName", brandName.Trim()),
                new SqlParameter("@VehicleType", vehicleType));
        }
    }
}
