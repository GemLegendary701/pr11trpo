using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pr7trpo.ValidationRules
{
    public class PhoneValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is string str)
            {
                string digits = "";
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsDigit(str[i]))
                    {
                        digits += str[i];
                    }
                }
                if (string.IsNullOrEmpty(digits))
                {
                    return new ValidationResult(false, "Введите номер телефона");
                }
                if (digits.Length != 11)
                {
                    return new ValidationResult(false, "Номер должен содержать 11 цифр");
                }
                char firstDigit = digits[0];
                if (firstDigit != '8')
                {
                    return new ValidationResult(false, "Номер должен начинаться с 8");
                }

                return ValidationResult.ValidResult;
            }
            return new ValidationResult(false, "Введите номер телефона");
        }
    }
}
