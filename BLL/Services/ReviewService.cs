using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.BLL.Services
{
    public class ReviewService
    {
        private readonly ReviewRepository _repo = new();

        public bool CanCustomerReview(int vehicleId)
        {
            if (Session.CurrentUser?.Role != "Customer") return false;
            return _repo.HasDeliveredOrderForVehicle(Session.CurrentUser.UserId, vehicleId);
        }

        public DataRow? GetMyReview(int vehicleId)
        {
            if (Session.CurrentUser?.Role != "Customer") return null;
            return _repo.GetOwnReview(Session.CurrentUser.UserId, vehicleId);
        }

        public void SaveReview(int vehicleId, byte rating, string? comment)
        {
            if (Session.CurrentUser?.Role != "Customer")
                throw new UnauthorizedAccessException("Only customers can submit reviews.");
            if (!CanCustomerReview(vehicleId))
                throw new InvalidOperationException("You can only review a vehicle after its order is Delivered.");
            if (!Validator.IsValidRating(rating))
                throw new ArgumentException("Rating must be between 1 and 5.");
            if (comment != null && comment.Length > 500)
                throw new ArgumentException("Comment cannot exceed 500 characters.");

            _repo.UpsertReview(vehicleId, Session.CurrentUser.UserId, rating, comment);
        }

        public void DeleteMyReview(int reviewId)
        {
            if (Session.CurrentUser?.Role != "Customer")
                throw new UnauthorizedAccessException("Access denied.");
            _repo.DeleteOwnReview(reviewId, Session.CurrentUser.UserId);
        }

        public DataTable GetVehicleReviews(int vehicleId) => _repo.GetVehicleReviews(vehicleId);

        public DataTable GetModerationReviews()
        {
            if (Session.CurrentUser == null)
                throw new UnauthorizedAccessException("Not logged in.");

            return Session.CurrentUser.Role switch
            {
                "SuperAdmin" => _repo.GetAllReviews(null),
                "Admin" => _repo.GetAllReviews(Session.CurrentUser.FranchiseId),
                _ => throw new UnauthorizedAccessException("Access denied.")
            };
        }

        public void SetVisibility(int reviewId, bool isVisible)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin" && Session.CurrentUser?.Role != "Admin")
                throw new UnauthorizedAccessException("Access denied.");
            _repo.SetVisibility(reviewId, isVisible);
        }

        public void ReplyToReview(int reviewId, string reply)
        {
            if (Session.CurrentUser?.Role != "Admin" && Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Access denied.");
            if (!Validator.IsNonEmpty(reply))
                throw new ArgumentException("Reply cannot be empty.");
            _repo.SetAdminReply(reviewId, reply);
        }
    }
}
