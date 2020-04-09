using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.WebApi.ResponseObject
{
    public class UserSearchInfos
    {
        [JsonProperty("InternalUserId")]
        public string Id { get; protected set; }

        [JsonProperty("LogonName")]
        public string UserName { get; protected set; }

        [JsonProperty("GivenName")]
        public string GivenName { get; protected set; }

        [JsonProperty("FamilyName")]
        public string FamilyName { get; protected set; }

        [JsonProperty("Phone")]
        public string Phone { get; protected set; }

        [JsonProperty("Email")]
        public string Email { get; protected set; }

        [JsonProperty("Role")]
        public IEnumerable<string> UserRoles { get; protected set; }

        [JsonProperty("RegistrationDate")]
        public DateTime? RegistrationDate { get; protected set; }

        public static UserSearchInfos Create(string internalUserId, string userName, string givenName, string familyName,
                                             string email, string phoneNumber, string role, DateTime? registrationDate)
        {
            return new UserSearchInfos
            {
                Id = internalUserId,
                UserName = userName, GivenName = givenName,
                FamilyName = familyName, Email = email,
                Phone = phoneNumber, UserRoles = role.Split(';'),
                RegistrationDate = registrationDate
            };
        }

        public static UserSearchInfos RoleManagementCreate(string userName, string userId, string email, string phoneNumber)
        {
            return new UserSearchInfos
            {
                UserName = userName,
                Id = userId,
                Email = email,
                Phone = phoneNumber
            };
        }
    }
}
