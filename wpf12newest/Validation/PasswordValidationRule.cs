using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace wpf12newest.Validation
{
    public class PasswordValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string pass = value?.ToString() ?? "";

            if (pass.Length < 8)
                return new ValidationResult(false, "Минимум 8 символов");

            if (!pass.Any(ch => !char.IsLetterOrDigit(ch)))
                return new ValidationResult(false, "Должен быть хотя бы один спецсимвол");

            if (!pass.Any(char.IsDigit))
                return new ValidationResult(false, "Должна быть хотя бы одна цифра");

            if (!pass.Any(char.IsUpper))
                return new ValidationResult(false, "Нужна заглавная буква");

            if (!pass.Any(char.IsLower))
                return new ValidationResult(false, "Нужна строчная буква");

            return ValidationResult.ValidResult;
        }
    }

}
