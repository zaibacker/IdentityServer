namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class GetUserConfirmationEmailTokenResponse
    {
        public string UserName { get; set; }

        public string Code { get; set; }

        public static GetUserConfirmationEmailTokenResponse GetObject(string userName, string code)
            => new GetUserConfirmationEmailTokenResponse
            {
                Code = code,
                UserName = userName
            };
    }
}