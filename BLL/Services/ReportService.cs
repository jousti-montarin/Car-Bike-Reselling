using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.BLL.Services
{
    public class ReportService
    {
        private readonly ReportRepository _repo = new();

        private int? GetScopeFranchiseId()
        {
            if (Session.CurrentUser == null)
                throw new UnauthorizedAccessException("Not logged in.");
            return Session.CurrentUser.Role == "Admin" ? Session.CurrentUser.FranchiseId : null;
        }

        public DataRow GetDashboardKpis() => _repo.GetDashboardKpis(GetScopeFranchiseId());

        public DataTable GetMonthlySales(DateTime from, DateTime to) =>
            _repo.GetMonthlySales(from, to, GetScopeFranchiseId());

        public DataTable GetFranchisePerformance(DateTime from, DateTime to)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Only Super Admin can compare all franchises.");
            return _repo.GetFranchisePerformance(from, to);
        }

        public DataTable GetCarVsBikeShare(DateTime from, DateTime to) =>
            _repo.GetCarVsBikeShare(from, to, GetScopeFranchiseId());

        public DataTable GetTopBrands(DateTime from, DateTime to) =>
            _repo.GetTopBrands(from, to, GetScopeFranchiseId());

        public DataTable GetReport(string reportType, DateTime from, DateTime to)
        {
            int? franchiseId = GetScopeFranchiseId();
            return reportType switch
            {
                "Sales Report" => _repo.GetSalesReport(from, to, franchiseId),
                "Inventory Report" => _repo.GetInventoryReport(franchiseId),
                "Order Report" => _repo.GetOrderReport(from, to, franchiseId),
                "Customer Report" => _repo.GetCustomerReport(from, to, franchiseId),
                "Review Report" => _repo.GetReviewReport(from, to, franchiseId),
                "Franchise Performance Report" => Session.CurrentUser?.Role == "SuperAdmin"
                    ? _repo.GetFranchisePerformance(from, to)
                    : throw new UnauthorizedAccessException("Only Super Admin can view Franchise Performance Report."),
                _ => throw new ArgumentException("Unknown report type.")
            };
        }
    }
}
