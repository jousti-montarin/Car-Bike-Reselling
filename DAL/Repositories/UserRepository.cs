using System.Data;
using Car___Bike_Reselling.Models;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.DAL.Repositories
{
    public class UserRepository
    {
        public User? GetByEmail(string email)
        {
            const string sql = @"
                SELECT UserId, FullName, Email, PasswordHash, Phone, Role, FranchiseId,
                       FailedLoginAttempts, LockoutEnd, IsActive, CreatedAt
                FROM dbo.Users
                WHERE Email = @Email;";

            DataTable dt = DbHelper.ExecuteDataTable(sql, new SqlParameter("@Email", email.Trim()));
            return dt.Rows.Count == 0 ? null : MapUser(dt.Rows[0]);
        }

        public User? GetById(int userId)
        {
            const string sql = @"
                SELECT UserId, FullName, Email, PasswordHash, Phone, Role, FranchiseId,
                       FailedLoginAttempts, LockoutEnd, IsActive, CreatedAt
                FROM dbo.Users
                WHERE UserId = @UserId;";

            DataTable dt = DbHelper.ExecuteDataTable(sql, new SqlParameter("@UserId", userId));
            return dt.Rows.Count == 0 ? null : MapUser(dt.Rows[0]);
        }

        public int CreateUser(User user)
        {
            const string sql = @"
                INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, Role, FranchiseId, IsActive)
                VALUES (@FullName, @Email, @PasswordHash, @Phone, @Role, @FranchiseId, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object? id = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Email", user.Email.Trim()),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@Phone", (object?)user.Phone ?? DBNull.Value),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@FranchiseId", (object?)user.FranchiseId ?? DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive));

            return Convert.ToInt32(id);
        }

        public void UpdateFailedLogin(int userId, int attempts, DateTime? lockoutEnd)
        {
            const string sql = @"
                UPDATE dbo.Users
                SET FailedLoginAttempts = @Attempts,
                    LockoutEnd = @LockoutEnd
                WHERE UserId = @UserId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Attempts", attempts),
                new SqlParameter("@LockoutEnd", (object?)lockoutEnd ?? DBNull.Value),
                new SqlParameter("@UserId", userId));
        }

        public void ResetFailedLogin(int userId)
        {
            UpdateFailedLogin(userId, 0, null);
        }

        public void UpdateProfile(int userId, string fullName, string? phone)
        {
            const string sql = @"
                UPDATE dbo.Users
                SET FullName = @FullName,
                    Phone = @Phone
                WHERE UserId = @UserId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FullName", fullName.Trim()),
                new SqlParameter("@Phone", (object?)phone ?? DBNull.Value),
                new SqlParameter("@UserId", userId));
        }

        public void UpdatePassword(int userId, string passwordHash)
        {
            const string sql = @"
                UPDATE dbo.Users
                SET PasswordHash = @PasswordHash
                WHERE UserId = @UserId;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@UserId", userId));
        }

        public DataTable GetAllAdmins()
        {
            const string sql = @"
                SELECT u.UserId, u.FullName, u.Email, u.Phone, u.FranchiseId,
                       f.Name AS FranchiseName, u.IsActive, u.CreatedAt
                FROM dbo.Users u
                LEFT JOIN dbo.Franchises f ON f.FranchiseId = u.FranchiseId
                WHERE u.Role = N'Admin'
                ORDER BY u.UserId DESC;";

            return DbHelper.ExecuteDataTable(sql);
        }

        public void SetUserActive(int userId, bool isActive)
        {
            const string sql = "UPDATE dbo.Users SET IsActive = @IsActive WHERE UserId = @UserId;";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@IsActive", isActive),
                new SqlParameter("@UserId", userId));
        }

        private static User MapUser(DataRow r)
        {
            return new User
            {
                UserId = Convert.ToInt32(r["UserId"]),
                FullName = r["FullName"].ToString() ?? string.Empty,
                Email = r["Email"].ToString() ?? string.Empty,
                PasswordHash = r["PasswordHash"].ToString() ?? string.Empty,
                Phone = r["Phone"] == DBNull.Value ? null : r["Phone"].ToString(),
                Role = r["Role"].ToString() ?? string.Empty,
                FranchiseId = r["FranchiseId"] == DBNull.Value ? null : Convert.ToInt32(r["FranchiseId"]),
                FailedLoginAttempts = Convert.ToInt32(r["FailedLoginAttempts"]),
                LockoutEnd = r["LockoutEnd"] == DBNull.Value ? null : Convert.ToDateTime(r["LockoutEnd"]),
                IsActive = Convert.ToBoolean(r["IsActive"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
