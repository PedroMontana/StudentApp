using System;
using System.Text.RegularExpressions;

//namespace StudentApp
//{
//    public static class ValidationHelper
//    {
//        public static bool IsValidEmail(string email)
//        {
//            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
//            return Regex.IsMatch(email, pattern);
//        }

//        public static bool IsValidBirthDate(string birthDate)
//        {
//            return DateHelper.TryParseUSDate(birthDate, out _);
//        }
//        public static bool IsValidBirthDate(DateTime birthDate)
//        {
//            DateTime minDate = DateTime.Today.AddYears(-30);
//            DateTime maxDate = DateTime.Today.AddYears(-18);

//            return birthDate.Date >= minDate && birthDate.Date <= maxDate;
//        }
//    }
//}


namespace StudentApp
{
    internal static class ValidationHelper
    {
        // Email validation using a simple but effective regex
        private static readonly Regex _emailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // Phone validation (format: 000-0000)
        private static readonly Regex _phoneRegex = new Regex(
            @"^\d{3}-\d{4}$",
            RegexOptions.Compiled);

        // Name validation (letters only, optional hyphen/apostrophe, min length 2)
        private static readonly Regex _nameRegex = new Regex(
            @"^[A-Za-z][A-Za-z'\-]{1,}$",
            RegexOptions.Compiled);

        /// <summary>
        /// Validates email format.
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return _emailRegex.IsMatch(email);
        }

        /// <summary>
        /// Validates phone format (000-0000).
        /// </summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return _phoneRegex.IsMatch(phone);
        }

        /// <summary>
        /// Validates birth date (between 18 and 30 years ago).
        /// </summary>
        public static bool IsValidBirthDate(DateTime birthDate)
        {
            var minDate = DateTime.Today.AddYears(-30);
            var maxDate = DateTime.Today.AddYears(-18);
            return birthDate >= minDate && birthDate <= maxDate;
        }

        /// <summary>
        /// Validates names (letters only, optional hyphen/apostrophe, min length 2).
        /// </summary>
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return _nameRegex.IsMatch(name);
        }
    }
}
