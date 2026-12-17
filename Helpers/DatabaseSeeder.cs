using System.Data;
using Car___Bike_Reselling.DAL;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Models;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.Helpers
{
    /// <summary>
    /// Seeds realistic Bangladeshi demo users, sample delivered orders, payments,
    /// and customer reviews so every dashboard, report, and workflow works out of the box.
    /// </summary>
    public static class DatabaseSeeder
    {
        public static void EnsureDemoUsersSeeded()
        {
            try
            {
                var userRepo = new UserRepository();
                var franchiseRepo = new FranchiseRepository();
                var franchises = franchiseRepo.GetAll(activeOnly: false);

                int? f1 = franchises.Rows.Count > 0 ? Convert.ToInt32(franchises.Rows[0]["FranchiseId"]) : null;
                int? f2 = franchises.Rows.Count > 1 ? Convert.ToInt32(franchises.Rows[1]["FranchiseId"]) : f1;
                int? f3 = franchises.Rows.Count > 2 ? Convert.ToInt32(franchises.Rows[2]["FranchiseId"]) : f1;

                SeedUserIfMissing(userRepo, "Tanvir Ahmed (CEO)", "ceo@autohub.com", "Admin@123", "01711-000001", "SuperAdmin", null);

                if (f1.HasValue)
                    SeedUserIfMissing(userRepo, "Karim Hossain", "karim@autohub.com", "Admin@123", "01711-000002", "Admin", f1.Value);

                if (f2.HasValue)
                    SeedUserIfMissing(userRepo, "Salam Uddin", "salam@autohub.com", "Admin@123", "01811-000003", "Admin", f2.Value);

                if (f3.HasValue)
                    SeedUserIfMissing(userRepo, "Mahmudul Hasan", "mahmud@autohub.com", "Admin@123", "01911-000004", "Admin", f3.Value);

                SeedUserIfMissing(userRepo, "Nusrat Jahan", "nusrat@mail.com", "Customer@123", "01712-556677", "Customer", null);
                SeedUserIfMissing(userRepo, "Rafiqul Islam", "rafiq@mail.com", "Customer@123", "01812-667788", "Customer", null);

                SeedSampleOrdersAndReviews(userRepo, f1, f2);
            }
            catch
            {
                // Ignore seeding errors on startup if DB is not yet configured;
                // Login / DatabaseTestForm will show clear connection diagnostics.
            }
        }

        private static void SeedUserIfMissing(
            UserRepository repo,
            string fullName,
            string email,
            string password,
            string phone,
            string role,
            int? franchiseId)
        {
            User? existing = repo.GetByEmail(email);
            if (existing == null)
            {
                repo.CreateUser(new User
                {
                    FullName = fullName,
                    Email = email,
                    PasswordHash = PasswordHasher.HashPassword(password),
                    Phone = phone,
                    Role = role,
                    FranchiseId = franchiseId,
                    IsActive = true
                });
            }
        }

        private static void SeedSampleOrdersAndReviews(UserRepository userRepo, int? f1, int? f2)
        {
            int orderCount = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Orders;"));
            if (orderCount > 0 || !f1.HasValue || !f2.HasValue)
                return;

            User? nusrat = userRepo.GetByEmail("nusrat@mail.com");
            User? rafiq = userRepo.GetByEmail("rafiq@mail.com");
            if (nusrat == null || rafiq == null)
                return;

            object? toyotaObj = DbHelper.ExecuteScalar("SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Toyota' AND VehicleType = N'Car';");
            object? yamahaObj = DbHelper.ExecuteScalar("SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Yamaha' AND VehicleType = N'Bike';");
            if (toyotaObj == null || yamahaObj == null)
                return;

            int toyotaId = Convert.ToInt32(toyotaObj);
            int yamahaId = Convert.ToInt32(yamahaObj);

            // Insert 2 historical Sold vehicles + Delivered Orders + bKash/BankTransfer Payments + Reviews
            int vSold1 = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                INSERT INTO dbo.Vehicles
                    (FranchiseId, BrandId, VehicleType, Model, ManufactureYear, Price, Mileage, FuelType, Transmission, Color, Condition, RegistrationNo, Description, Status, IsActive)
                VALUES
                    (@F1, @BrandId, N'Car', N'Allion A15', 2017, 2450000.00, 49000, N'Octane', N'Automatic', N'Pearl White', N'Like New', N'DHAKA-METRO-GA-12-7001',
                     N'Sold unit - Dhaka Metro registered, excellent engine condition.', N'Sold', 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@F1", f1.Value),
                new SqlParameter("@BrandId", toyotaId)));

            int order1 = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                INSERT INTO dbo.Orders (CustomerId, FranchiseId, OrderDate, TotalAmount, Status, ShippingAddress)
                VALUES (@CustomerId, @FranchiseId, DATEADD(DAY, -15, SYSDATETIME()), 2450000.00, N'Delivered', N'House 18, Road 7, Dhanmondi, Dhaka 1205');
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@CustomerId", nusrat.UserId),
                new SqlParameter("@FranchiseId", f1.Value)));

            DbHelper.ExecuteNonQuery(
                "INSERT INTO dbo.OrderItems (OrderId, VehicleId, UnitPrice) VALUES (@OrderId, @VehicleId, 2450000.00);",
                new SqlParameter("@OrderId", order1),
                new SqlParameter("@VehicleId", vSold1));

            DbHelper.ExecuteNonQuery(
                "INSERT INTO dbo.Payments (OrderId, Method, Amount, Status, PaidAt) VALUES (@OrderId, N'BankTransfer', 2450000.00, N'Paid', DATEADD(DAY, -15, SYSDATETIME()));",
                new SqlParameter("@OrderId", order1));

            DbHelper.ExecuteNonQuery(
                "INSERT INTO dbo.Reviews (VehicleId, CustomerId, Rating, Comment, IsVisible) VALUES (@VehicleId, @CustomerId, 5, N'Alhamdulillah, smooth handover from AutoHub Dhaka. All BRTA papers were verified!', 1);",
                new SqlParameter("@VehicleId", vSold1),
                new SqlParameter("@CustomerId", nusrat.UserId));

            int vSold2 = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                INSERT INTO dbo.Vehicles
                    (FranchiseId, BrandId, VehicleType, Model, ManufactureYear, Price, Mileage, FuelType, Transmission, Color, Condition, RegistrationNo, Description, Status, IsActive)
                VALUES
                    (@F2, @BrandId, N'Bike', N'FZ-S V3 ABS', 2021, 215000.00, 14000, N'Petrol', N'Manual', N'Dark Knight', N'Good', N'CHATTO-METRO-LA-13-8002',
                     N'Sold unit - Chattogram BRTA registered commuter bike.', N'Sold', 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@F2", f2.Value),
                new SqlParameter("@BrandId", yamahaId)));

            int order2 = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                INSERT INTO dbo.Orders (CustomerId, FranchiseId, OrderDate, TotalAmount, Status, ShippingAddress)
                VALUES (@CustomerId, @FranchiseId, DATEADD(DAY, -6, SYSDATETIME()), 215000.00, N'Delivered', N'Nasirabad Housing Society, Chattogram 4203');
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@CustomerId", rafiq.UserId),
                new SqlParameter("@FranchiseId", f2.Value)));

            DbHelper.ExecuteNonQuery(
                "INSERT INTO dbo.OrderItems (OrderId, VehicleId, UnitPrice) VALUES (@OrderId, @VehicleId, 215000.00);",
                new SqlParameter("@OrderId", order2),
                new SqlParameter("@VehicleId", vSold2));

            DbHelper.ExecuteNonQuery(
                "INSERT INTO dbo.Payments (OrderId, Method, Amount, Status, PaidAt) VALUES (@OrderId, N'bKash', 215000.00, N'Paid', DATEADD(DAY, -6, SYSDATETIME()));",
                new SqlParameter("@OrderId", order2));

            DbHelper.ExecuteNonQuery(
                "INSERT INTO dbo.Reviews (VehicleId, CustomerId, Rating, Comment, IsVisible) VALUES (@VehicleId, @CustomerId, 4, N'Good mileage and quick bKash payment confirmation.', 1);",
                new SqlParameter("@VehicleId", vSold2),
                new SqlParameter("@CustomerId", rafiq.UserId));
        }
    }
}
