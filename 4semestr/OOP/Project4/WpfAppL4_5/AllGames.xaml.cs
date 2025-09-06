using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System;
using System.Windows.Input;
using WpfAppL4_5.Models;
using WpfAppL4_5.Repositories;
using WpfAppL4_5.Repositories;

namespace WpfAppL4_5
{
    public class AllGamesViewModel : INotifyPropertyChanged
    {
        public ICommand GoToGameCommand { get; }
        public ICommand ApplyFilterCommand { get; }

        private readonly IUnitOfWork _unitOfWork;

        public AllGamesViewModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            GoToGameCommand = new RelayCommand(ExecuteGoToGame);
            ApplyFilterCommand = new RelayCommand(async _ => await LoadAllGames());

            Categories = new ObservableCollection<string> { "All", "Action", "Adventure", "Sandbox", "RPG", "Sports", "Battle Royale" };
            Countries = new ObservableCollection<string> { "All", "USA", "Poland", "Sweden", "Germany", "Canada" };
            SortOrders = new ObservableCollection<string>
        {
            "Без сортировки",
            "Цена (по возрастанию)",
            "Цена (по убыванию)",
            "Рейтинг (по возрастанию)",
            "Рейтинг (по убыванию)"
        };

            SelectedCategory = "All";
            SelectedCountry = "All";
            SortOrder = "Без сортировки";
        }

        private void ExecuteGoToGame(object parameter)
        {
            if (parameter is Game game)
            {
                new GameWindow(game).ShowDialog();
            }
        }

        private ObservableCollection<Game> _games;
        public ObservableCollection<Game> Games
        {
            get => _games;
            set { _games = value; OnPropertyChanged(nameof(Games)); }
        }

        public ObservableCollection<string> Categories { get; }
        public ObservableCollection<string> Countries { get; }
        public ObservableCollection<string> SortOrders { get; }

        private string _selectedCategory;
        public string SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(nameof(SelectedCategory)); }
        }

        private string _selectedCountry;
        public string SelectedCountry
        {
            get => _selectedCountry;
            set { _selectedCountry = value; OnPropertyChanged(nameof(SelectedCountry)); }
        }

        private string _sortOrder;
        public string SortOrder
        {
            get => _sortOrder;
            set { _sortOrder = value; OnPropertyChanged(nameof(SortOrder));
            }
        }

        public async Task LoadAllGames()
        {
            try
            {
                Games = await _unitOfWork.Games
                    .GetGamesAsync(SelectedCategory, SelectedCountry, SortOrder);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task SearchGames(string searchText)
        {
            try
            {
                Games = await _unitOfWork.Games.SearchGamesAsync(searchText);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }




    public partial class AllGames : Window
    {
        private AllGamesViewModel _viewModel;
        private IUnitOfWork _unitOfWork;

        public AllGames()
        {
            InitializeComponent();

            var connStr = "Data Source=localhost;Initial Catalog=GameStoreWPF;" +
                          "TrustServerCertificate=True;Integrated Security=True;MultipleActiveResultSets=True;";

            IUnitOfWork uow = new UnitOfWork(connStr);
            _viewModel = new AllGamesViewModel(uow);
            DataContext = _viewModel;

            Loaded += AllGames_Loaded;
        }

        private async void AllGames_Loaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadAllGames();
        }
        private async void ToHomeButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
        }
        private async void ToFavoriteButton_Click(object sender, RoutedEventArgs e)
        {
            Favorite window = new Favorite();
            window.Show();
        }
        private async void ToSearchButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var searchText = SearchText.Text.Trim();
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    await _viewModel.LoadAllGames();
                    return;
                }
                await _viewModel.SearchGames(searchText);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}