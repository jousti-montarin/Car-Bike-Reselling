using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;
using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.BLL.Services
{
    public class VehicleService
    {
        private readonly VehicleRepository _repo = new();

        public DataTable SearchAvailable(
            string? vehicleType, int? brandId, decimal? minPrice, decimal? maxPrice,
            int? minYear, string? fuelType, string? transmission, string? condition,
            string? city, decimal? minRating, string? keyword, string sortBy)
        {
            return _repo.SearchAvailable(
                vehicleType, brandId, minPrice, maxPrice, minYear,
                fuelType, transmission, condition, city, minRating, keyword, sortBy);
        }

        public DataTable GetDetails(int vehicleId) => _repo.GetDetailsById(vehicleId);

        public DataTable GetManageableVehicles()
        {
            if (Session.CurrentUser == null)
                throw new UnauthorizedAccessException("Not logged in.");

            return Session.CurrentUser.Role switch
            {
                "SuperAdmin" => _repo.GetByFranchise(null),
                "Admin" => _repo.GetByFranchise(Session.CurrentUser.FranchiseId),
                _ => throw new UnauthorizedAccessException("Access denied.")
            };
        }

        public void SaveVehicle(Vehicle v)
        {
            if (Session.CurrentUser?.Role != "Admin" || !Session.CurrentUser.FranchiseId.HasValue)
                throw new UnauthorizedAccessException("Only a Franchise Admin can add or edit vehicles.");

            v.FranchiseId = Session.CurrentUser.FranchiseId.Value;

            if (!Validator.IsNonEmpty(v.Model) || !Validator.IsNonEmpty(v.RegistrationNo))
                throw new ArgumentException("Model and Registration No are required.");
            if (!Validator.IsPositiveDecimal(v.Price))
                throw new ArgumentException("Price must be greater than 0.");

            if (v.VehicleId == 0)
                _repo.Insert(v);
            else
                _repo.Update(v);
        }

        public void DeleteVehicle(int vehicleId)
        {
            if (Session.CurrentUser?.Role != "Admin" || !Session.CurrentUser.FranchiseId.HasValue)
                throw new UnauthorizedAccessException("Only a Franchise Admin can delete own vehicles.");

            _repo.SoftDelete(vehicleId, Session.CurrentUser.FranchiseId.Value);
        }

        public void UpdateStatus(int vehicleId, string status)
        {
            if (Session.CurrentUser?.Role != "Admin" || !Session.CurrentUser.FranchiseId.HasValue)
                throw new UnauthorizedAccessException("Only a Franchise Admin can update vehicle status.");

            _repo.UpdateStatus(vehicleId, status, Session.CurrentUser.FranchiseId.Value);
        }
    }
}
