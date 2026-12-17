using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.BLL.Services
{
    public class BrandService
    {
        private readonly BrandRepository _repo = new();

        public DataTable GetAll(string? vehicleType = null) => _repo.GetAll(vehicleType);

        public void SaveBrand(int brandId, string brandName, string vehicleType)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Only Super Admin can manage brands.");
            if (!Validator.IsNonEmpty(brandName))
                throw new ArgumentException("Brand name is required.");
            if (vehicleType != "Car" && vehicleType != "Bike")
                throw new ArgumentException("Vehicle type must be Car or Bike.");

            if (brandId == 0)
                _repo.Insert(brandName, vehicleType);
            else
                _repo.Update(brandId, brandName, vehicleType);
        }
    }
}
