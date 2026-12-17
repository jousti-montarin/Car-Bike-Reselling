using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.Helpers
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}
