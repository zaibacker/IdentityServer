using System;

namespace TMSIdentityServer.Shared.Models.StoredProcessResult
{
    public class SearchUserResult
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string UserRoles { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public string KanaGivenName { get; set; }

        public string KanaFamilyName { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public bool DoContains(string valueToCheckOn)
            => (!string.IsNullOrEmpty(Email) && Email.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(UserName) && UserName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(GivenName) && GivenName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(FamilyName) && FamilyName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(KanaGivenName) && KanaGivenName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(KanaFamilyName) && KanaFamilyName.Contains(valueToCheckOn)
               || !string.IsNullOrEmpty(PhoneNumber) && PhoneNumber.Contains(valueToCheckOn))
               && !string.IsNullOrEmpty(UserRoles) && UserRoles.Contains(ConstantValues.SuperAdminAccount) == false;
    }
}