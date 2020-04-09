using System.Text.RegularExpressions;

namespace TMSIdentityServer.Shared.Helpers.CustomValidation
{
    public static class PhoneNumberValidator
    {
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return false;

            phoneNumber = phoneNumber.Replace(" ", string.Empty);

            var cleaned = IsPhoneNumber(phoneNumber);

            return (phoneNumber.Length < 20 && cleaned);
        }

        private static bool IsPhoneNumber(string phone)
            => Regex.IsMatch(phone, @"^[+0-9(][0-9()-]+$");
    }
}
