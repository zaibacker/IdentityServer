using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Shared.Helpers.CustomValidation
{
    public class MustBeTrueAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
            => value is bool b && b;
    }
}