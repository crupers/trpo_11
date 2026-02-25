using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using _12pract;

namespace _12pract.Katalog
{
    public class ThemeHelper
    {
        private static readonly string[] _themePath = {
"/Katalog/LightTheme.xaml",
"/Katalog/DarkTheme.xaml"
};
        public static string Current
        {
            get => _12pract.Properties.Settings.Default.ThemePath == ""
                ? _themePath[0]
                : _12pract.Properties.Settings.Default.ThemePath;
            set
            {
                _12pract.Properties.Settings.Default.ThemePath = value;
                _12pract.Properties.Settings.Default.Save();
            }
        }
        public static void Apply(string themePath)
        {
            var newTheme = new ResourceDictionary
            {
                Source = new Uri(themePath, UriKind.Relative)
            };
            var oldTheme = Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => _themePath.Any(path =>
            d.Source != null && d.Source.OriginalString.EndsWith(path,
            StringComparison.OrdinalIgnoreCase)));
            if (oldTheme != null)
            {
                int index =
                Application.Current.Resources.MergedDictionaries.IndexOf(oldTheme);
                Application.Current.Resources.MergedDictionaries[index] =
                newTheme;
            }
            else
            {
                Application.Current.Resources.MergedDictionaries.Add(newTheme);
            }
            Current = themePath;
        }
        public static void ApplySaved()
        {
            var theme = Current;
            Apply(theme);
        }
        public static void Toggle()
        {
            var newTheme = Current == _themePath[0]
            ? _themePath[1]
            : _themePath[0];
            Apply(newTheme);
        }

        public static void sLightTheme()
        {
            Apply(_themePath[0]);
        }

        public static void sDarkTheme()
        {
            Apply(_themePath[1]); 
        }

      
        public static bool IsDarkTheme => Current == _themePath[1];
        public static bool IsLightTheme => Current == _themePath[0];
    }
}
