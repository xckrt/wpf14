using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;

namespace wpf12newest.Validation
{
    public class RoleSelectedRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            // 1. Из-за ValidationStep="UpdatedValue" сюда приходит BindingExpression,
            // а не само значение. Нам нужно "достать" значение из источника.
            if (value is BindingExpression bindingExpression)
            {
                // Получаем объект, к которому идет привязка (наш User)
                object dataItem = bindingExpression.DataItem;

                // Получаем имя свойства (RoleId)
                string propertyName = bindingExpression.ParentBinding.Path.Path;

                // Читаем реальное значение свойства RoleId у юзера
                var propertyValue = dataItem.GetType().GetProperty(propertyName)?.GetValue(dataItem, null);

                // Теперь проверяем само значение (оно должно быть int)
                if (propertyValue is int roleId)
                {
                    if (roleId <= 0)
                    {
                        return new ValidationResult(false, "Выберите роль");
                    }
                    return ValidationResult.ValidResult;
                }
            }

            // Резервная проверка (на случай, если Step не сработал или пришло null)
            return new ValidationResult(false, "Выберите роль");
        }
    }
}
