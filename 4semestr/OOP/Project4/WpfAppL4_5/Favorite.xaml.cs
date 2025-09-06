using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System;
using System.Windows.Input;
using WpfAppL4_5.Models;
using WpfAppL4_5.Repositories;

namespace WpfAppL4_5
{
    public class FavoriteViewModel : INotifyPropertyChanged
    {
        public ICommand GoToGameCommand { get; }
        private readonly IGameRepository _gameRepository;
        public FavoriteViewModel(ObservableCollection<Game> games, int userId)
        {
            GoToGameCommand = new RelayCommand(ExecuteGoToGame);
            this.games = games;
            CurrentUserId = userId;
        }



        private void ExecuteGoToGame(object parameter)
        {
            if (parameter is Game selectedGame)
            {
                var gameWindow = new GameWindow(selectedGame);
                gameWindow.ShowDialog();
            }
        }
        private ObservableCollection<Game> games;
        private int currentUserId;

        public int CurrentUserId
        {
            get => currentUserId;
            set
            {
                currentUserId = value;
                OnPropertyChanged(nameof(CurrentUserId));
            }
        }


        public ObservableCollection<Game> Games
        {
            get => games;
            set
            {
                games = value;
                OnPropertyChanged(nameof(Games));
            }
        }





        public async Task LoadAllGames()
        {

            if (CurrentUserId == -1)
            {
                MessageBox.Show("Вы не вошли в аккаунт!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                Games = await _gameRepository.GetFavoriteGamesAsync(CurrentUserId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public partial class Favorite : Window
    {
        private FavoriteViewModel viewModel;
        public Favorite()
        {
            int userId = AuthWindow.CurrentUserId;
 
            InitializeComponent();
            viewModel = new FavoriteViewModel(new ObservableCollection<Game>(), userId);
            DataContext = viewModel;
            Loaded += FavWindow_Loaded;
        }

        private async void FavWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await viewModel.LoadAllGames();
        }

        private async void ToHomeButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
        }

        private async void ToAllButton_Click(object sender, RoutedEventArgs e)
        {
            AllGames window = new AllGames();
            window.Show();
        }
    }
}

//private async Task<ObservableCollection<Game>> GetGamesAsync()
//{
//    var games = new ObservableCollection<Game>();

//    using (var connection = new SqlConnection(connectionString))
//    {
//        await connection.OpenAsync();

//        string query = @"
//        SELECT ag.* 
//        FROM All_Games ag
//        INNER JOIN FavoriteGames fg ON ag.Id = fg.GameId
//        WHERE fg.UserID = @UserId";


//        using (var command = new SqlCommand(query, connection))
//        {
//            command.Parameters.AddWithValue("@UserId", CurrentUserId);

//            using (var reader = await command.ExecuteReaderAsync())
//            {
//                while (await reader.ReadAsync())
//                {
//                    games.Add(new Game
//                    {
//                        Id = (int)reader["Id"],
//                        FullName = reader["FullName"].ToString(),
//                        Description = reader["Description"].ToString(),
//                        Price = (decimal)reader["Price"],
//                        Rating = reader["Rating"] != DBNull.Value ? (float?)Convert.ToDouble(reader["Rating"]) : null,
//                        Category = reader["Category"].ToString(),
//                        Size = reader["Size"].ToString(),
//                        CountryOfOrigin = reader["CountryOfOrigin"].ToString(),
//                        Discount = reader["Discount"] != DBNull.Value ? (float?)Convert.ToDouble(reader["Discount"]) : null,
//                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
//                        ImageUrls = reader["ImageUrls"]?.ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
//                        RelatedProducts = reader["RelatedProducts"]?.ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
//                        NumberOfPurchases = (int)reader["NumberOfPurchases"]
//                    });
//                }
//            }
//        }
//    }

//    return games;
//}