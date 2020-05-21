namespace TMSIdentityServer.Shared
{
    public static class ConstantValues
    {
        public const int NumberPerPage = 20;

        public const int UserPerPage = 10;
        
        public const string UserPageUrl = "api/v1/Admin/Users/List?pageNumber=";

        public const string OidConnectRedirectUrl = "/signin-oidc";

        public const string OidConnectPostLogoutUrl = "/signout-callback-oidc";

        public const string IsRequiredField = "この項目は必須です";
    }

    public static class SystemRoles
    {
        public const string SuperAdminAccount = "SuperAdmin";

        public const string AdminAccount = "Admin";

        public const string StoreManager = "StoreManager";
        
        public const string CustomerAccount = "Customer";
    }
}