using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;
using Microsoft.Data.SqlClient;

namespace Car___Bike_Reselling.BLL.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepo = new();
        private readonly CartRepository _cartRepo = new();

        public List<int> CheckoutAllCartFranchises(string shippingAddress, string paymentMethod)
        {
            if (Session.CurrentUser?.Role != "Customer")
                throw new UnauthorizedAccessException("Only customers can place orders.");
            if (!Validator.IsNonEmpty(shippingAddress))
                throw new ArgumentException("Shipping address is required.");

            int customerId = Session.CurrentUser.UserId;
            DataTable cartItems = _cartRepo.GetCartItems(customerId);
            if (cartItems.Rows.Count == 0)
                throw new InvalidOperationException("Your cart is empty.");

            var franchiseIds = cartItems.AsEnumerable()
                .Select(r => Convert.ToInt32(r["FranchiseId"]))
                .Distinct()
                .ToList();

            var createdOrderIds = new List<int>();
            try
            {
                foreach (int franchiseId in franchiseIds)
                {
                    int orderId = _orderRepo.CheckoutFranchise(customerId, franchiseId, shippingAddress, paymentMethod);
                    createdOrderIds.Add(orderId);
                }
            }
            catch (SqlException ex) when (ex.Number == 50001)
            {
                _cartRepo.RemoveUnavailableItems(customerId);
                throw new InvalidOperationException(
                    "One or more vehicles in your cart were just sold and have been removed from your cart. Please review your cart.");
            }

            return createdOrderIds;
        }

        public DataTable GetMyOrders()
        {
            if (Session.CurrentUser?.Role != "Customer")
                throw new UnauthorizedAccessException("Access denied.");
            return _orderRepo.GetCustomerOrders(Session.CurrentUser.UserId);
        }

        public DataTable GetManageableOrders()
        {
            if (Session.CurrentUser == null)
                throw new UnauthorizedAccessException("Not logged in.");

            return Session.CurrentUser.Role switch
            {
                "SuperAdmin" => _orderRepo.GetFranchiseOrders(null),
                "Admin" => _orderRepo.GetFranchiseOrders(Session.CurrentUser.FranchiseId),
                _ => throw new UnauthorizedAccessException("Access denied.")
            };
        }

        public DataTable GetOrderItems(int orderId) => _orderRepo.GetOrderItems(orderId);

        public void UpdateStatus(int orderId, string newStatus)
        {
            if (Session.CurrentUser?.Role != "Admin" && Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Only Admin or Super Admin can update order status.");

            int? franchiseScope = Session.CurrentUser.Role == "Admin" ? Session.CurrentUser.FranchiseId : null;
            _orderRepo.UpdateOrderStatus(orderId, newStatus, franchiseScope);
        }
    }
}
