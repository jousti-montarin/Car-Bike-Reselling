using System.Text.RegularExpressions;

namespace Car___Bike_Reselling.Helpers
{
    public static class Validator
    {
        private static readonly Regex EmailRegex = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static bool IsNonEmpty(string? value)
            => !string.IsNullOrWhiteSpace(value);

        public static bool IsValidEmail(string? email)
            => !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());

        public static bool IsPositiveDecimal(decimal value)
            => value > 0m;

        public static bool IsValidRating(int rating)
            => rating >= 1 && rating <= 5;
    }
}
