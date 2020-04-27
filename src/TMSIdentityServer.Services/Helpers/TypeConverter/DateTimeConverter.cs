using System;
using System.ComponentModel;
using System.Globalization;
using TMSIdentityServer.Shared;

namespace TMSIdentityServer.Services.Helpers.TypeConverter
{
    public class DateTimeConverter : System.ComponentModel.TypeConverter
    {
        // Overrides the CanConvertFrom method of TypeConverter.
        // The ITypeDescriptorContext interface provides the context for the
        // conversion. Typically, this interface is used at design time to 
        // provide information about the design-time container.
        public override bool CanConvertFrom(ITypeDescriptorContext context,
            Type sourceType)
        {

            if (sourceType == typeof(string))
            {
                return true;
            }
            return base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context,
            CultureInfo culture, object value)
        {
            if (value is string s)
            {
                if (DateTime.TryParse(s, GlobalSettings.DefaultCulture, DateTimeStyles.None, out DateTime date))
                    return date;
            }
            return base.ConvertFrom(context, culture, value);
        }
    }
}
