using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr7trpo.ValidationRules
{
    public class DateValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is DateTime date)
            {
                if (date > DateTime.Now)
                {
                    return new ValidationResult(false, "Дата не может быть больше текущей");
                }

                if (date < new DateTime(1900, 1, 1))
                {
                    return new ValidationResult(false, "Слишком ранняя дата");
                }

                return ValidationResult.ValidResult;
            }

            return new ValidationResult(false, "Неверный формат даты");
        }
    }
}
