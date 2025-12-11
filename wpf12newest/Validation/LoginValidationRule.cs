using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;
using wpf12newest.Services;

namespace wpf12newest.Validation
{
    public class LoginValidationRule : ValidationRule
    {
        public UserService Service = new UserService();
        public int? IgnoreId { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string login = value?.ToString() ?? "";

            if (login.Length < 5)
                return new ValidationResult(false, "Логин должен быть минимум 5 символов");

            if (!Service.IsLoginUnique(login, IgnoreId))
                return new ValidationResult(false, "Такой логин уже существует");

            return ValidationResult.ValidResult;
        }
    }
}
