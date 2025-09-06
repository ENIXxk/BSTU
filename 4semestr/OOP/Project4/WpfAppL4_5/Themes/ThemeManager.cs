using System;
using System.Linq;
using System.Windows;

namespace WpfAppL4_5.Themes
{
    public static class ThemeManager
    {
        public static void ApplyTheme(string themePath)
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries;

            var existingTheme = dictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme"));

            if (existingTheme != null)
                dictionaries.Remove(existingTheme);

            var newTheme = new ResourceDictionary
            {
                Source = new Uri($"/WpfAppL4_5;component/{themePath}", UriKind.RelativeOrAbsolute)
            };

            dictionaries.Add(newTheme);
        }

    }
}
