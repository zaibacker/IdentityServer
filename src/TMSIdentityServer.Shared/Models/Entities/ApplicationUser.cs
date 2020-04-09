using System;
using System.Globalization;
using Microsoft.AspNetCore.Identity;

namespace TMSIdentityServer.Shared.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public string Gender { get; set; }

        public DateTime? BirthDate { get; set; }
        
        public DateTime RegistrationDate { get; set; }

        public DateTime LastUpdateDate { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public bool IsEnable { get; set; }

        public bool AcceptedTerms { get; set; }

        public void SetAsDeleted()
        {
            UserName = $"DeletedOn{DateTime.UtcNow.ToString("dd.MMMM.yyyy.HH.mm.ss", CultureInfo.InvariantCulture)}";
            NormalizedUserName = $"DeletedOn{DateTime.UtcNow.ToString("dd.MMMM.yyyy.HH.mm.ss", CultureInfo.InvariantCulture)}".ToUpper();
            Email = "Deleted";
            NormalizedEmail = "Deleted".ToUpper();
            EmailConfirmed = false;
            PhoneNumber = "0000000000";
            PasswordHash = "Deleted";
            GivenName = "Deleted";
            FamilyName = "Deleted";
            BirthDate = null;
            Gender = "Deleted";
            IsEnable = false;
        }
    }
}
