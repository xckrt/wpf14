using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace wpf12newest.Themes
{
    public static class ThemeHelper
    {
        private static readonly string[] _themePaths = {
            "/Styles/Themes/LightTheme/colors.xaml",
            "/Styles/Themes/DarkTheme/colors.xaml"
        };

        public static string CurrentThemePath { get; private set; } = _themePaths[0];
        public static bool IsDarkTheme => CurrentThemePath == _themePaths[1];

        public static void ApplyTheme(string themePath)
        {
            try
            {
                var newTheme = new ResourceDictionary
                {
                    Source = new Uri(themePath, UriKind.Relative)
                };
                var app = Application.Current;
                var themesToRemove = app.Resources.MergedDictionaries
                    .Where(d => d.Source != null &&
                           _themePaths.Any(path => d.Source.OriginalString.EndsWith(path)))
                    .ToList();

                foreach (var theme in themesToRemove)
                {
                    app.Resources.MergedDictionaries.Remove(theme);
                }
                app.Resources.MergedDictionaries.Add(newTheme);
                CurrentThemePath = themePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки темы {themePath}: {ex.Message}");
            }
        }

        public static void ToggleTheme()
        {
            var newTheme = IsDarkTheme ? _themePaths[0] : _themePaths[1];
            ApplyTheme(newTheme);
        }

        public static void SetLightTheme() => ApplyTheme(_themePaths[0]);
        public static void SetDarkTheme() => ApplyTheme(_themePaths[1]);
    }
}
