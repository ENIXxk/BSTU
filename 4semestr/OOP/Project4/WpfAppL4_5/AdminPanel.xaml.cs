using System;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using WpfAppL4_5.Models;

namespace WpfAppL4_5
{
    public partial class AdminPanel : Window
    {
        private ObservableCollection<Game> gamesCollection;
        private readonly string connectionString = "Data Source=localhost;Initial Catalog=GameStoreWPF;Integrated Security=True;TrustServerCertificate=True;";

        public AdminPanel()
        {
            InitializeComponent();
            LoadGames();
        }
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }
        private void LoadGames()
        {
            try
            {
                gamesCollection = new ObservableCollection<Game>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT * FROM All_Games", conn);
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        gamesCollection.Add(new Game
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader["FullName"] as string,
                            Description = reader["Description"] as string,
                            Price = (decimal)reader["Price"],
                            Rating = reader["Rating"] as float?,
                            Category = reader["Category"] as string,
                            Size = reader["Size"] as string,
                            CountryOfOrigin = reader["CountryOfOrigin"] as string,
                            Discount = reader["Discount"] as float?,
                            IsAvailable = (bool)reader["IsAvailable"],
                            ImageUrls = (reader["ImageUrls"] as string)?.Split(','),
                            RelatedProducts = (reader["RelatedProducts"] as string)?.Split(','),
                            NumberOfPurchases = (int)reader["NumberOfPurchases"]
                        });
                    }
                    reader.Close();
                }

                dgGames.ItemsSource = gamesCollection;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Game selectedGame = dgGames.SelectedItem as Game;
                if (selectedGame == null)
                {
                    MessageBox.Show("Выберите игру для редактирования");
                    return;
                }

                txtFullName.Text = selectedGame.FullName;
                txtDescription.Text = selectedGame.Description ?? "";
                txtPrice.Text = selectedGame.Price.ToString();
                txtRating.Text = selectedGame.Rating?.ToString() ?? "";
                txtCategory.Text = selectedGame.Category ?? "";
                txtSize.Text = selectedGame.Size ?? "";
                txtCountryOfOrigin.Text = selectedGame.CountryOfOrigin ?? "";
                txtDiscount.Text = selectedGame.Discount?.ToString() ?? "";
                chkIsAvailable.IsChecked = selectedGame.IsAvailable;

                if (selectedGame.ImageUrls != null && selectedGame.ImageUrls.Any())
                    txtImageUrls.Text = string.Join(",", selectedGame.ImageUrls);

                if (selectedGame.RelatedProducts != null && selectedGame.RelatedProducts.Any())
                    txtRelatedProducts.Text = string.Join(",", selectedGame.RelatedProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании: {ex.Message}");
            }
        }
        
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Game selectedGame = dgGames.SelectedItem as Game;
                if (selectedGame == null)
                {
                    MessageBox.Show("Выберите игру для удаления");
                    return;
                }

                if (MessageBox.Show($"Вы действительно хотите удалить игру '{selectedGame.FullName}'?",
                                   "Подтверждение удаление",
                                   MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("DELETE FROM All_Games WHERE Id = @Id", conn);
                    cmd.Parameters.AddWithValue("@Id", selectedGame.Id);
                    cmd.ExecuteNonQuery();
                }

                gamesCollection.Remove(selectedGame);
                MessageBox.Show("Игра успешно удалена");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении игры: {ex.Message}");
            }
        }
        private void BtnOkEdit_Click(object sender, RoutedEventArgs e)
        {
            Game selectedGame = dgGames.SelectedItem as Game;
            if (selectedGame == null)
            {
                MessageBox.Show("Выберите игру для редактирования");
                return;
            }

            selectedGame.FullName = txtFullName.Text;
            selectedGame.Description = txtDescription.Text;

            float? rating = null;
            if (!string.IsNullOrWhiteSpace(txtRating.Text))
            {
                if (float.TryParse(txtRating.Text, out float r))
                    rating = r;
            }
            selectedGame.Rating = rating;

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Неверный формат цены");
                return;
            }
            selectedGame.Price = price;

            selectedGame.Category = txtCategory.Text;
            selectedGame.Size = txtSize.Text;
            selectedGame.CountryOfOrigin = txtCountryOfOrigin.Text;

            float? discount = null;
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                if (float.TryParse(txtDiscount.Text, out float d))
                    discount = d;
            }
            selectedGame.Discount = discount;

            selectedGame.IsAvailable = chkIsAvailable.IsChecked ?? false;

            if (!string.IsNullOrWhiteSpace(txtImageUrls.Text))
            {
                selectedGame.ImageUrls = txtImageUrls.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }
            else
            {
                selectedGame.ImageUrls = Array.Empty<string>();
            }

            if (!string.IsNullOrWhiteSpace(txtRelatedProducts.Text))
            {
                selectedGame.RelatedProducts = txtRelatedProducts.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            }
            else
            {
                selectedGame.RelatedProducts = Array.Empty<string>();
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    var cmd = new SqlCommand(@"
                UPDATE All_Games 
                SET FullName = @FullName,
                    Description = @Description,
                    Price = @Price,
                    Rating = @Rating,
                    Category = @Category,
                    Size = @Size,
                    CountryOfOrigin = @CountryOfOrigin,
                    Discount = @Discount,
                    IsAvailable = @IsAvailable,
                    ImageUrls = @ImageUrls,
                    RelatedProducts = @RelatedProducts
                WHERE Id = @Id", conn);

                    cmd.Parameters.AddWithValue("@FullName", selectedGame.FullName);
                    cmd.Parameters.AddWithValue("@Description", selectedGame.Description ?? "");
                    cmd.Parameters.AddWithValue("@Price", selectedGame.Price);
                    cmd.Parameters.AddWithValue("@Rating", (object)selectedGame.Rating ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Category", selectedGame.Category ?? "");
                    cmd.Parameters.AddWithValue("@Size", selectedGame.Size ?? "");
                    cmd.Parameters.AddWithValue("@CountryOfOrigin", selectedGame.CountryOfOrigin ?? "");
                    cmd.Parameters.AddWithValue("@Discount", (object)selectedGame.Discount ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsAvailable", selectedGame.IsAvailable);
                    cmd.Parameters.AddWithValue("@ImageUrls", string.Join(",", selectedGame.ImageUrls ?? new string[0]));
                    cmd.Parameters.AddWithValue("@RelatedProducts", string.Join(",", selectedGame.RelatedProducts ?? new string[0]));
                    cmd.Parameters.AddWithValue("@Id", selectedGame.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Изменения успешно сохранены");
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении игры: {ex.Message}");
            }
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                float? rating = null;
                if (float.TryParse(txtRating.Text, out float r)) rating = r;

                float? discount = null;
                if (float.TryParse(txtDiscount.Text, out float d)) discount = d;

                var game = new Game
                {
                    FullName = txtFullName.Text,
                    Description = txtDescription.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    Rating = rating,
                    Category = txtCategory.Text,
                    Size = txtSize.Text,
                    CountryOfOrigin = txtCountryOfOrigin.Text,
                    Discount = discount,
                    IsAvailable = chkIsAvailable.IsChecked ?? false,
                    ImageUrls = txtImageUrls.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
                    RelatedProducts = txtRelatedProducts.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
                    NumberOfPurchases = 0
                };

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"
                        INSERT INTO All_Games (
                            FullName, Description, Price, Rating, Category,
                            Size, CountryOfOrigin, Discount, IsAvailable,
                            ImageUrls, RelatedProducts, NumberOfPurchases
                        ) VALUES (
                            @FullName, @Description, @Price, @Rating, @Category,
                            @Size, @CountryOfOrigin, @Discount, @IsAvailable,
                            @ImageUrls, @RelatedProducts, @NumberOfPurchases
                        )", conn);

                    cmd.Parameters.AddWithValue("@FullName", game.FullName);
                    cmd.Parameters.AddWithValue("@Description", game.Description ?? "");
                    cmd.Parameters.AddWithValue("@Price", game.Price);
                    cmd.Parameters.AddWithValue("@Rating", (object)game.Rating ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Category", game.Category ?? "");
                    cmd.Parameters.AddWithValue("@Size", game.Size ?? "");
                    cmd.Parameters.AddWithValue("@CountryOfOrigin", game.CountryOfOrigin ?? "");
                    cmd.Parameters.AddWithValue("@Discount", (object)game.Discount ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsAvailable", game.IsAvailable);
                    cmd.Parameters.AddWithValue("@ImageUrls", string.Join(",", game.ImageUrls ?? new string[0]));
                    cmd.Parameters.AddWithValue("@RelatedProducts", string.Join(",", game.RelatedProducts ?? new string[0]));
                    cmd.Parameters.AddWithValue("@NumberOfPurchases", game.NumberOfPurchases);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Игра добавлена успешно.");
                ClearForm();
                LoadGames();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении игры: {ex.Message}");
            }
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtRating.Clear();
            txtCategory.Clear();
            txtSize.Clear();
            txtCountryOfOrigin.Clear();
            txtDiscount.Clear();
            chkIsAvailable.IsChecked = false;
            txtImageUrls.Clear();
            txtRelatedProducts.Clear();
        }
    }
}
