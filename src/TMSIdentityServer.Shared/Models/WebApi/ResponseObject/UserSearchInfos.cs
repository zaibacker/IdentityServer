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
        
        [JsonProperty("FirstName")]
        public string FirstName { get; protected set; }

        [JsonProperty("LastName")]
        public string LastName { get; protected set; }

        [JsonProperty("Email")]
        public string Email { get; protected set; }

        [JsonProperty("PostalCode")]
        public string PostalCode { get; protected set; }

        [JsonProperty("IsEnable")]
        public bool IsEnable { get; protected set; }

        [JsonProperty("Role")]
        public IEnumerable<string> UserRoles { get; protected set; }

        [JsonProperty("RegistrationDate")]
        public DateTime? RegistrationDate { get; protected set; }

        [JsonProperty("StoreId")]
        public string StoreId { get; protected set; }

        [JsonProperty("PhoneNumber")]
        public string PhoneNumber { get; protected set; }

        public static UserSearchInfos Create(string internalUserId,
            string userName,
            string email,
            string firstName,
            string lastName,
            string storeId,
            string role,
            string postalCode,
            bool   isEnable,
            string phoneNumber,
            DateTime? registrationDate)
        {
            return new UserSearchInfos
            {
                Id = internalUserId,
                UserName = userName, 
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                StoreId = storeId,
                UserRoles = role.Split(';'),
                RegistrationDate = registrationDate,
                PostalCode = postalCode,
                IsEnable = isEnable,
                PhoneNumber = phoneNumber
            };
        }

        public static UserSearchInfos RoleManagementCreate(string userName, string userId, string email)
        {
            return new UserSearchInfos
            {
                UserName = userName,
                Id = userId,
                Email = email
            };
        }
    }
}
