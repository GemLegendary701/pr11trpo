using System;
using System.Globalization;
using System.Windows.Data;

namespace pr7trpo.Converters
{
    public class PhoneNumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return string.Empty;
            }
            if (value is long phone && phone != 0)
            {
                string phoneStr = phone.ToString("D11");
                if (phoneStr.Length == 11)
                {
                    char firstDigit = phoneStr[0];
                    if (firstDigit == '8')
                    {
                        return $"8 ({phoneStr.Substring(1, 3)}) {phoneStr.Substring(4, 3)}-{phoneStr.Substring(7, 2)}-{phoneStr.Substring(9, 2)}";
                    }
                    else
                    {
                        return $"Номер должен начинаться с 8";
                    }
                }
                return phone.ToString();
            }
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                string digitsOnly = "";
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsDigit(str[i]))
                    {
                        digitsOnly += str[i];
                    }
                }
                if (digitsOnly.Length > 11)
                {
                    digitsOnly = digitsOnly.Substring(digitsOnly.Length - 11);
                }
                if (digitsOnly.Length == 11)
                {
                    char firstDigit = digitsOnly[0];
                    if (firstDigit == '8')
                    {
                        if (long.TryParse(digitsOnly, out long result))
                            return result;
                    }
                }
            }
            return (long)0;
        }
    }
}