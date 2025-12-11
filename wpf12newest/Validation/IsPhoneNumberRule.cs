using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace wpf12newest.Validation
{
    public class IsPhoneNumberRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Поле не может быть пустым");

            string digitsOnly = new string(input.Where(char.IsDigit).ToArray());

            if (digitsOnly.Length != 11)
                return new ValidationResult(false, "В номере телефона должно быть 11 цифр");

            if (digitsOnly[0] != '7' && digitsOnly[0] != '8')
                return new ValidationResult(false, "Номер должен начинаться с 7 или 8");

            return ValidationResult.ValidResult;
        }
    }
}
