using System;
using System.Globalization;
using System.Windows.Data;

namespace MekoPersonel
{
    public class TimeSpanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            TimeSpan ts = TimeSpan.Zero;

            if (value is TimeSpan timeSpanValue)
            {
                ts = timeSpanValue;
            }
            else if (value is double farkSn)
            {
                ts = TimeSpan.FromSeconds(farkSn);
            }
            else if (value is string strValue && TimeSpan.TryParse(strValue, out var parsedTs))
            {
                ts = parsedTs;
            }
            else
            {
                return "00:00:00";
            }

            return $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}"; // Saat:Dakika:Saniye (örneğin "02:23:23")
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
