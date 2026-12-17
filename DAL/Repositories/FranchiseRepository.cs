using System.Data;
using Car___Bike_Reselling.Models;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class FranchiseRepository
    {
        public DataTable GetAll(bool activeOnly = false)
        {
            string sql = @"
                SELECT FranchiseId, Name, City, Address, Phone, LicenseNo, CommissionPct, IsActive, CreatedAt
                FROM dbo.Franchises " +
                (activeOnly ? "WHERE IsActive = 1 " : "") +
                "ORDER BY Name;";

            return DbHelper.ExecuteDataTable(sql);
        }

        public Franchise? GetById(int franchiseId)
        {
            const string sql = @"
                SELECT FranchiseId, Name, City, Address, Phone, LicenseNo, CommissionPct, IsActive, CreatedAt
                FROM dbo.Franchises
                WHERE FranchiseId = @FranchiseId;";

            DataTable dt = DbHelper.ExecuteDataTable(sql, new SqlParameter("@FranchiseId", franchiseId));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new Franchise
            {
                FranchiseId = Convert.ToInt32(r["FranchiseId"]),
                Name = r["Name"].ToString() ?? string.Empty,
                City = r["City"].ToString() ?? string.Empty,
                Address = r["Address"].ToString() ?? string.Empty,
                Phone = r["Phone"].ToString() ?? string.Empty,
                LicenseNo = r["LicenseNo"].ToString() ?? string.Empty,
                CommissionPct = Convert.ToDecimal(r["CommissionPct"]),
                IsActive = Convert.ToBoolean(r["IsActive"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }

        public int Insert(Franchise f)
        {
            const string sql = @"
                INSERT INTO dbo.Franchises (Name, City, Address, Phone, LicenseNo, CommissionPct, IsActive)
                VALUES (@Name, @City, @Address, @Phone, @LicenseNo, @CommissionPct, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object? id = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@Name", f.Name.Trim()),
                new SqlParameter("@City", f.City.Trim()),
                new SqlParameter("@Address", f.Address.Trim()),
                new SqlParameter("@Phone", f.Phone.Trim()),
                new SqlParameter("@LicenseNo", f.LicenseNo.Trim()),
                new SqlParameter("@CommissionPct", f.CommissionPct),
                new SqlParameter("@IsActive", f.IsActive));

            return Convert.ToInt32(id);
        }

        public void Update(Franchise f)
        {
            const string sql = @"
                UPDATE dbo.Franchises
                SET Name = @Name,
                    City = @City,
                    Address = @Address,
                    Phone = @Phone,
                    LicenseNo = @LicenseNo,
                    CommissionPct = @CommissionPct
                WHERE FranchiseId = @FranchiseId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FranchiseId", f.FranchiseId),
                new SqlParameter("@Name", f.Name.Trim()),
                new SqlParameter("@City", f.City.Trim()),
                new SqlParameter("@Address", f.Address.Trim()),
                new SqlParameter("@Phone", f.Phone.Trim()),
                new SqlParameter("@LicenseNo", f.LicenseNo.Trim()),
                new SqlParameter("@CommissionPct", f.CommissionPct));
        }

        public void SetActive(int franchiseId, bool isActive)
        {
            const string sql = "UPDATE dbo.Franchises SET IsActive = @IsActive WHERE FranchiseId = @FranchiseId;";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@IsActive", isActive),
                new SqlParameter("@FranchiseId", franchiseId));
        }
    }
}
