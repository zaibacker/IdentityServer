namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class UpdateUserEmailResponse
    {
        public string UserName { get; set; }

        public string Code { get; set; }

        public static UpdateUserEmailResponse GetObject(string userName, string code)
            => new UpdateUserEmailResponse
            {
                Code = code,
                UserName = userName
            };
    }
}