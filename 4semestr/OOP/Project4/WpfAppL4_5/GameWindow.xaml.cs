using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfAppL4_5.Models;

namespace WpfAppL4_5
{
    public partial class GameWindow : Window
    {
        private Game currentGame;
        private string connectionString = "Data Source=localhost;Initial Catalog=GameStoreWPF;TrustServerCertificate=True;Integrated Security=True;";
        public GameWindow(Game game)
        {
            InitializeComponent();
            DataContext = game;
            currentGame = game;
        }
        private async void AddToFavButton_Click(object sender, RoutedEventArgs e)
        {
            int userId = AuthWindow.CurrentUserId; 

            if (userId == -1)
            {
                MessageBox.Show("Войдите в систему, чтобы добавить в избранное!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string checkQuery = "SELECT COUNT(*) FROM FavoriteGames WHERE UserID = @UserId AND GameId = @GameId";
                    using (var checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@UserId", userId);
                        checkCommand.Parameters.AddWithValue("@GameId", currentGame.Id);
                        int count = (int)await checkCommand.ExecuteScalarAsync();

                        if (count > 0)
                        {
                            MessageBox.Show("Эта игра уже в вашем избранном!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO FavoriteGames (UserID, GameId) VALUES (@UserId, @GameId)";
                    using (var command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@GameId", currentGame.Id);
                        await command.ExecuteNonQueryAsync();
                    }

                    MessageBox.Show("Игра добавлена в избранное!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении в избранное: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
        private async void ToFavButton_Click(object sender, RoutedEventArgs e)
        {
            Favorite window = new Favorite();
            window.Show();
        }
        private async void ToProfileButton_Click(object sender, RoutedEventArgs e)
        {
            AuthWindow window = new AuthWindow();
            window.ShowDialog();
        }

    }
}
