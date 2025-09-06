using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using WpfAppL4_5.Models;

namespace WpfAppL4_5.Repositories
{
    public interface IGameRepository
    {
        Task<ObservableCollection<Game>> GetGamesAsync();
        Task<ObservableCollection<Game>> GetGamesAsync(string category, string country, string sortOrder);
        Task<ObservableCollection<Game>> GetFavoriteGamesAsync(int userI);
        Task<ObservableCollection<Game>> GetPopularGames();
        Task<ObservableCollection<Game>> SearchGamesAsync(string searchPattern);
    }
}
