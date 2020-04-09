using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace TMSIdentityServer.Shared.Helpers.CustomValidation
{
    public class EnsureAllValueAreUrlsAttribute : ValidationAttribute
    {
        public EnsureAllValueAreUrlsAttribute()
            : base(errorMessage: "One or more values are not valid fully-qualified http, https, or ftp URLs.")
        { }
        
        public override bool IsValid(object value)
        {
            if (value is IList list)
            {
                foreach (var url in list)
                {
                    if(url == null)
                        return false;

                    if (url is string valueAsString &&
                        (valueAsString.StartsWith("http://")
                         || valueAsString.StartsWith("https://")
                         || valueAsString.StartsWith("ftp://")) == false)
                        return false;
                }
            }

            return true;
        }
    }
}