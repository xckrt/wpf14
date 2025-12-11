using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace wpf12newest.Validation
{
    public class CreatedAtValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
                return new ValidationResult(false, "Введите дату");

            DateTime dt;

            if (!DateTime.TryParse(value.ToString(), out dt))
                return new ValidationResult(false, "Неверная дата");

            if (dt < DateTime.Now.Date)
                return new ValidationResult(false, "Дата не может быть в прошлом");

            return ValidationResult.ValidResult;
        }
    }
}
