using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfAppL4_5.Models;

namespace WpfAppL4_5.Services
{
    public class NavigationService : INavigationService
    {
        public void ShowGameDetail(Game game) => new GameWindow(game).ShowDialog();
        public void ShowAllGames() => new AllGames().Show();
        public void ShowFavorites() => new Favorite().Show();
        public void ShowProfile() => new Profile().ShowDialog();
        public void ShowAuth() => new AuthWindow().ShowDialog();
        public void ShowAdminPanel() => new AdminPanel().Show();
        public void ToggleTheme() => Themes.ThemeManager.ApplyTheme("Themes/DarkTheme.xaml");
        public void ChangeLanguage(string culture)
        {
            var langUri = new Uri($"/Resources/{culture}.xaml", UriKind.Relative);

            var existing = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d =>
                    d.Source != null &&
                    (d.Source.OriginalString.EndsWith("English.xaml") ||
                     d.Source.OriginalString.EndsWith("Russian.xaml"))
                );

            if (existing != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(existing);
            }

            Application.Current.Resources.MergedDictionaries.Add(
                new ResourceDictionary { Source = langUri }
            );
        }

    }
}
