using System.Text.RegularExpressions;
using MyApp.Services;

namespace MyApp.Services


{
    public class ValidationService : IValidationService
    {
        public bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 8)
                return false;

            if (!Regex.IsMatch(password, @"\d"))
                return false;

            if (!Regex.IsMatch(password, "[A-Z]"))
                return false;

            return true;
        }

        public List<string> GetPasswordErrors(string password)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add("Password cannot be empty.");
                return errors;
            }

            if (password.Length < 8)
                errors.Add("Password must be at least 8 characters long.");

            if (!Regex.IsMatch(password, @"\d"))
                errors.Add("Password must contain at least one number.");

            if (!Regex.IsMatch(password, "[A-Z]"))
                errors.Add("Password must contain at least one uppercase letter.");

            return errors;
        }
    }
}
