using System;
using System.Linq;
using System.Windows;

namespace pr7trpo
{
    static class ThemeHelper
    {
        private static readonly string[] _themePatсh = {"DefaultColors.xaml","DarkTheme.xaml"
        };
        public static string Current
        {
            get
            {
                var savedPath = Properties.Settings.Default.themePatch;
                return string.IsNullOrEmpty(savedPath) ? _themePatсh[0] : savedPath;
            }
            set
            {
                Properties.Settings.Default.themePatch = value;
                Properties.Settings.Default.Save();
            }
        }
        public static void Apply(string themePatch)
        {
            try
            {
                if (string.IsNullOrEmpty(themePatch))
                    themePatch = _themePatсh[0];

                var newTheme = new ResourceDictionary
                {
                    Source = new Uri(themePatch, UriKind.Relative)
                };

                var appResources = Application.Current.Resources;
                var colorDictionary = appResources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null && (d.Source.OriginalString.Contains("DefaultColors.xaml") || d.Source.OriginalString.Contains("DarkTheme.xaml")));
                if (colorDictionary != null)
                {
                    int index = appResources.MergedDictionaries.IndexOf(colorDictionary);
                    appResources.MergedDictionaries[index] = newTheme;
                }
                else
                {
                    appResources.MergedDictionaries.Insert(0, newTheme);
                }
                Current = themePatch;
            }
            catch (Exception)
            {
                MessageBox.Show($"Ошибка при загрузке темы");
            }
        }
        public static void ApplySaved()
        {
            Apply(Current);
        }
        public static void Toggle()
        {
            var current = Current;
            var newTheme = current.Contains("DefaultColors") ? _themePatсh[1] : _themePatсh[0];
            Apply(newTheme);
        }
    }
}