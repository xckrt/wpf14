using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;
using wpf12newest.Services;

namespace wpf12newest.Validation
{
    public class EmailValidationRule : ValidationRule
    {
        public UserService Service = new UserService();
        public int? IgnoreId { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string email = value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return new ValidationResult(false, "Неверный формат email");

            if (!Service.IsEmailUnique(email, IgnoreId))
                return new ValidationResult(false, "Email уже существует");

            return ValidationResult.ValidResult;
        }
    }

}
