using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;
using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.BLL.Services
{
    public class FranchiseService
    {
        private readonly FranchiseRepository _repo = new();

        public DataTable GetAll(bool activeOnly = false) => _repo.GetAll(activeOnly);

        public Franchise? GetOwnFranchise()
        {
            if (Session.CurrentUser?.FranchiseId == null) return null;
            return _repo.GetById(Session.CurrentUser.FranchiseId.Value);
        }

        public void SaveFranchise(Franchise f)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Only Super Admin can manage franchises.");
            if (!Validator.IsNonEmpty(f.Name) || !Validator.IsNonEmpty(f.City) || !Validator.IsNonEmpty(f.LicenseNo))
                throw new ArgumentException("Name, City, and License No are required.");
            if (f.CommissionPct < 0 || f.CommissionPct > 100)
                throw new ArgumentException("Commission % must be between 0 and 100.");

            if (f.FranchiseId == 0)
                _repo.Insert(f);
            else
                _repo.Update(f);
        }

        public void SetActive(int franchiseId, bool isActive)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Only Super Admin can activate/deactivate franchises.");
            _repo.SetActive(franchiseId, isActive);
        }
    }
}
