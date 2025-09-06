    using System;
    using System.Collections.ObjectModel;
    using System.Threading.Tasks;
    using System.Windows;
    using System.Windows.Input;
    using WpfAppL4_5.Models;
    using WpfAppL4_5.Repositories;
    using WpfAppL4_5.Services;
    namespace WpfAppL4_5

    {
        public class MainViewModel : ViewModelBase
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IDialogService _dialog;
            private readonly INavigationService _nav;

            public MainViewModel(
                    IUnitOfWork uow,
                    IDialogService dialog,
                    INavigationService nav,
                    bool isAdmin)
            {
                _unitOfWork = uow;
                _dialog = dialog;
                _nav = nav;
                IsAdmin = isAdmin;
                GoToGameCommand = new RelayCommand(p => _nav.ShowGameDetail((Game)p));
                ToAllCommand = new RelayCommand(_ => _nav.ShowAllGames());
                ToFavoritesCommand = new RelayCommand(_ => _nav.ShowFavorites());
                ToProfileCommand = new RelayCommand(_ => ExecuteProfile());
                ToAdminCommand = new RelayCommand(_ => _nav.ShowAdminPanel(), _ => IsAdmin);
                ToggleThemeCommand = new RelayCommand(_ => _nav.ToggleTheme());
                ChangeLanguageCommand = new RelayCommand(p => _nav.ChangeLanguage((string)p));
                SearchCommand = new RelayCommand(async _ => await SearchGamesAsync());

                _ = LoadPopularGamesAsync();
            }

            private ObservableCollection<Game> _games;
            public ObservableCollection<Game> Games
            {
                get => _games;
                set => SetProperty(ref _games, value);
            }

            private string _searchText;
            public string SearchText
            {
                get => _searchText;
                set => SetProperty(ref _searchText, value);
            }

            private bool _isAdmin;
            public bool IsAdmin
            {
                get => _isAdmin;
                set
                {
                    if (SetProperty(ref _isAdmin, value))
                        ((RelayCommand)ToAdminCommand).RaiseCanExecuteChanged();
                }
            }

            public ICommand GoToGameCommand { get; }
            public ICommand ToAllCommand { get; }
            public ICommand ToFavoritesCommand { get; }
            public ICommand ToProfileCommand { get; }
            public ICommand ToAdminCommand { get; }
            public ICommand ToggleThemeCommand { get; }
            public ICommand ChangeLanguageCommand { get; }
            public ICommand SearchCommand { get; }

            private async Task LoadPopularGamesAsync()
            {
                try
                {
                    Games = await _unitOfWork.Games.GetPopularGames();
                }
                catch (Exception ex)
                {
                    _dialog.ShowMessage($"Ошибка загрузки популярных: {ex.Message}", "Ошибка");
                }
            }

            private async Task SearchGamesAsync()
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(SearchText))
                        Games = await _unitOfWork.Games.GetGamesAsync();
                    else
                        Games = await _unitOfWork.Games.SearchGamesAsync(SearchText);
                }
                catch (Exception ex)
                {
                    _dialog.ShowMessage($"Ошибка поиска: {ex.Message}", "Ошибка");
                }
            }
            private void ExecuteProfile()
            {
                if (AuthWindow.UserID() == -1)
                {
                    _nav.ShowAuth();     
                    bool nowLogged = AuthWindow.UserID() != -1;
                    IsAdmin = AuthWindow.CheckAdmin() == 1;
                    if (nowLogged)
                        _nav.ShowProfile();
                }
                else
                {
                    _nav.ShowProfile();
                }
            }
        }

        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();

                var dialog = new DialogService();
                var navigation = new NavigationService();
                var uow = new UnitOfWork(
                    "Data Source=localhost;Initial Catalog=GameStoreWPF;TrustServerCertificate=True;Integrated Security=True;MultipleActiveResultSets=True;");

                bool isAdmin = AuthWindow.CheckAdmin() == 1;
                var vm = new MainViewModel(uow, dialog, navigation, isAdmin);

                DataContext = vm;
            }
        }

    }

    //private async Task<ObservableCollection<Game>> GetGamesAsync()
    //{
    //    var games = new ObservableCollection<Game>();

    //    using (var connection = new SqlConnection(connectionString))
    //    {
    //        await connection.OpenAsync();
    //        string query = "BEGIN SELECT * FROM All_Games END;";
    //        using (var command = new SqlCommand(query, connection))
    //        {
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

    //private async Task<ObservableCollection<Game>> GetPopularGames()
    //{
    //    var games = new ObservableCollection<Game>();
    //    using (var connection = new SqlConnection(connectionString))
    //    {
    //        await connection.OpenAsync();
    //        string query = "BEGIN select top 4 * from All_Games order by NumberOfPurchases desc, Rating asc; END;";
    //        using (var command = new SqlCommand(query, connection))
    //        {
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