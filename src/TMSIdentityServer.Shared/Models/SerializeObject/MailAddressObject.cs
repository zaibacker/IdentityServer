using System;
using Newtonsoft.Json;

namespace TMSIdentityServer.Shared.Models.SerializeObject
{
    //todo update this class depending on your needs
    // following the openid spec here http://openid.net/specs/openid-connect-basic-1_0-32.html#AddressClaim 
    public class MailAddressObject
    {
        [JsonProperty("formatted")]
        [JsonIgnore]
        public string FormattedAddress
               => $"〒{PostalCode}{Environment.NewLine}{Prefecture}{City}{StreetAddress}";
        //Full mailing address, formatted for display or use on a mailing label.
        //This field MAY contain multiple lines, separated by newlines.
        //Newlines can be represented either as a carriage return/line feed pair ("\r\n") or as a single line feed character("\n"). 

        [JsonProperty("street_address")]
        [JsonIgnore]
        public string StreetAddress { get; set; }
        //Full street address component, which MAY include house number, street name,
        //Post Office Box, and multi-line extended street address information.
        //This field MAY contain multiple lines, separated by newlines.
        //Newlines can be represented either as a carriage return/line feed pair ("\r\n") or as a single line feed character("\n"). 

        [JsonProperty("locality")]
        public string City { get; set; }
        //City or locality component.

        [JsonProperty("region")]
        public string Prefecture { get; set; }
        //State, province, prefecture, or region component.

        [JsonProperty("postal_code")]
        [JsonIgnore]
        public string PostalCode { get; set; }
        //Zip code or postal code component. 

        [JsonProperty("country")]
        [JsonIgnore]
        public string Country { get; set; }
        //Country name component. 

        public static MailAddressObject GetMailAddressObject(string city,
            string prefecture,
            string streetAddress,
            string postalCode,
            string country)
            => new MailAddressObject
            {
                City = city,
                Prefecture = prefecture,
                StreetAddress = streetAddress,
                PostalCode = postalCode,
                Country = country
            };
    }
}