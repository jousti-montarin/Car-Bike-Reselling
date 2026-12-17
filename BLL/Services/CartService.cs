using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.BLL.Services
{
    public class CartService
    {
        private readonly CartRepository _repo = new();

        public bool AddToCart(int vehicleId, out string message)
        {
            if (Session.CurrentUser?.Role != "Customer")
            {
                message = "Only customers can add vehicles to cart.";
                return false;
            }

            return _repo.AddToCart(Session.CurrentUser.UserId, vehicleId, out message);
        }

        public DataTable GetMyCart()
        {
            if (Session.CurrentUser?.Role != "Customer")
                throw new UnauthorizedAccessException("Only customers have a cart.");

            return _repo.GetCartItems(Session.CurrentUser.UserId);
        }

        public void RemoveItem(int cartItemId)
        {
            if (Session.CurrentUser?.Role != "Customer")
                throw new UnauthorizedAccessException("Access denied.");

            _repo.RemoveCartItem(cartItemId, Session.CurrentUser.UserId);
        }

        public void RemoveUnavailable()
        {
            if (Session.CurrentUser?.Role != "Customer") return;
            _repo.RemoveUnavailableItems(Session.CurrentUser.UserId);
        }
    }
}
