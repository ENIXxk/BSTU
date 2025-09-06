using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfAppL4_5.Models;
namespace WpfAppL4_5.Services
{
    public interface INavigationService
    {
        void ShowGameDetail(Game game);
        void ShowAllGames();
        void ShowFavorites();
        void ShowAuth();
        void ShowProfile();
        void ShowAdminPanel();
        void ToggleTheme();
        void ChangeLanguage(string culture);
    }


}
