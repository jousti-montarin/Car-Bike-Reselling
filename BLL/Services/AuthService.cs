using System.Data;
using Car___Bike_Reselling.DAL.Repositories;
using Car___Bike_Reselling.Helpers;
using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.BLL.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepo = new();

        public bool Login(string email, string password, out string message)
        {
            if (!Validator.IsValidEmail(email) || !Validator.IsNonEmpty(password))
            {
                message = "Please enter a valid email and password.";
                return false;
            }

            User? user = _userRepo.GetByEmail(email.Trim());
            if (user == null)
            {
                message = "Invalid email or password.";
                return false;
            }

            if (!user.IsActive)
            {
                message = "Your account is deactivated. Please contact the administrator.";
                return false;
            }

            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.Now)
            {
                int minsLeft = (int)Math.Ceiling((user.LockoutEnd.Value - DateTime.Now).TotalMinutes);
                message = $"Account is locked due to failed attempts. Try again in {minsLeft} minute(s).";
                return false;
            }

            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                int attempts = user.FailedLoginAttempts + 1;
                DateTime? lockoutEnd = attempts >= 5 ? DateTime.Now.AddMinutes(15) : null;
                _userRepo.UpdateFailedLogin(user.UserId, attempts, lockoutEnd);

                message = lockoutEnd.HasValue
                    ? "5 failed login attempts. Your account is locked for 15 minutes."
                    : $"Invalid email or password. ({attempts}/5 attempts)";
                return false;
            }

            _userRepo.ResetFailedLogin(user.UserId);
            Session.CurrentUser = user;
            message = $"Welcome, {user.FullName}!";
            return true;
        }

        public bool RegisterCustomer(string fullName, string email, string phone, string password, out string message)
        {
            if (!Validator.IsNonEmpty(fullName))
            {
                message = "Full name is required.";
                return false;
            }
            if (!Validator.IsValidEmail(email))
            {
                message = "Valid email is required.";
                return false;
            }
            if (password.Length < 6)
            {
                message = "Password must be at least 6 characters.";
                return false;
            }
            if (_userRepo.GetByEmail(email) != null)
            {
                message = "An account with this email already exists.";
                return false;
            }

            _userRepo.CreateUser(new User
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                PasswordHash = PasswordHasher.HashPassword(password),
                Role = "Customer",
                FranchiseId = null,
                IsActive = true
            });

            message = "Registration successful! You can now log in.";
            return true;
        }

        public bool CreateFranchiseAdmin(string fullName, string email, string phone, string password, int franchiseId, out string message)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
            {
                message = "Only Super Admin can create Franchise Admin accounts.";
                return false;
            }
            if (!Validator.IsNonEmpty(fullName) || !Validator.IsValidEmail(email) || password.Length < 6)
            {
                message = "Valid name, email, and password (min 6 chars) are required.";
                return false;
            }
            if (_userRepo.GetByEmail(email) != null)
            {
                message = "An account with this email already exists.";
                return false;
            }

            _userRepo.CreateUser(new User
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                PasswordHash = PasswordHasher.HashPassword(password),
                Role = "Admin",
                FranchiseId = franchiseId,
                IsActive = true
            });

            message = "Franchise Admin created successfully.";
            return true;
        }

        public DataTable GetAllAdmins()
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Access denied.");
            return _userRepo.GetAllAdmins();
        }

        public void SetAdminActive(int userId, bool isActive)
        {
            if (Session.CurrentUser?.Role != "SuperAdmin")
                throw new UnauthorizedAccessException("Access denied.");
            _userRepo.SetUserActive(userId, isActive);
        }

        public bool UpdateProfile(string fullName, string? phone, out string message)
        {
            if (Session.CurrentUser == null)
            {
                message = "Not logged in.";
                return false;
            }
            if (!Validator.IsNonEmpty(fullName))
            {
                message = "Full name is required.";
                return false;
            }

            _userRepo.UpdateProfile(Session.CurrentUser.UserId, fullName, phone);
            Session.CurrentUser.FullName = fullName.Trim();
            Session.CurrentUser.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
            message = "Profile updated successfully.";
            return true;
        }

        public bool ChangePassword(string currentPassword, string newPassword, out string message)
        {
            if (Session.CurrentUser == null)
            {
                message = "Not logged in.";
                return false;
            }
            if (!PasswordHasher.VerifyPassword(currentPassword, Session.CurrentUser.PasswordHash))
            {
                message = "Current password is incorrect.";
                return false;
            }
            if (newPassword.Length < 6)
            {
                message = "New password must be at least 6 characters.";
                return false;
            }

            string newHash = PasswordHasher.HashPassword(newPassword);
            _userRepo.UpdatePassword(Session.CurrentUser.UserId, newHash);
            Session.CurrentUser.PasswordHash = newHash;
            message = "Password changed successfully.";
            return true;
        }
    }
}
