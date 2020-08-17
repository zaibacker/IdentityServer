using System;
using System.Globalization;
using Microsoft.AspNetCore.Identity;

namespace TMSIdentityServer.Shared.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string PostalCode { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string StoreId { get; set; }

        public DateTime? BirthDate { get; set; }
        
        public DateTime RegistrationDate { get; set; }

        public DateTime LastUpdateDate { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public bool IsEnable { get; set; }

        public string Url { get; set; }

        public string PokePayUserId { get; set; }

        public bool AcceptedTerms { get; set; }

        public void SetAsDeleted()
        {
            UserName = $"DeletedOn{DateTime.UtcNow.ToString("dd.MMMM.yyyy.HH.mm.ss", CultureInfo.InvariantCulture)}";
            NormalizedUserName = $"DeletedOn{DateTime.UtcNow.ToString("dd.MMMM.yyyy.HH.mm.ss", CultureInfo.InvariantCulture)}".ToUpper();
            Email = "Deleted";
            NormalizedEmail = "Deleted".ToUpper();
            EmailConfirmed = false;
            PasswordHash = "Deleted";
            BirthDate = null;
            PostalCode = "Deleted";
            StoreId = "Deleted";
            IsEnable = false;
            Url = "Deleted";
            PokePayUserId = "Deleted";
        }
    }
}
