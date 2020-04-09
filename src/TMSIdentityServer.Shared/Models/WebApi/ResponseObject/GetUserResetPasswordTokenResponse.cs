namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class GetUserResetPasswordTokenResponse
    {
        public string UserName { get; set; }

        public string Code { get; set; }

        public static GetUserResetPasswordTokenResponse GetObject(string userName, string code)
            => new GetUserResetPasswordTokenResponse
            {
                Code = code,
                UserName = userName
            };
    }
}