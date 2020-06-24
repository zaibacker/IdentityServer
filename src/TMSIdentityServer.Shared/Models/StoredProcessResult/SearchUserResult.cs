using System;

namespace TMSIdentityServer.Shared.Models.StoredProcessResult
{
    public class SearchUserResult
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string UserRoles { get; set; }

        public string PostalCode { get; set; }

        public bool IsEnable { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public bool DoContains(string valueToCheckOn)
            => (!string.IsNullOrEmpty(Email) && Email.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(UserName) && UserName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(FirstName) && FirstName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(LastName) && LastName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(PostalCode) && PostalCode.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(PhoneNumber) && PhoneNumber.Contains(valueToCheckOn))
               && !string.IsNullOrEmpty(UserRoles) && UserRoles.Contains(SystemRoles.SuperAdminAccount) == false;
    }
}