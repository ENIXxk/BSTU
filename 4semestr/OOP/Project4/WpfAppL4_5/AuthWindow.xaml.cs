using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfAppL4_5
{
    public partial class AuthWindow : Window
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=GameStoreWPF;TrustServerCertificate=True;Integrated Security=True;";
        public static int CurrentUserId { get; private set; } = -1;
       
        public static event Action AdminStatusChanged;
        public AuthWindow()
        {
            InitializeComponent();
        }


        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
        private async void ToCloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }    
        private async void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
                {
                    ErrorMessage.Text = "Введите email";
                    ErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                if (string.IsNullOrWhiteSpace(PasswordBox.Password))
                {
                    ErrorMessage.Text = "Введите пароль";
                    ErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    if (IsRegistrationMode.IsChecked == true)
                    {
                        string query = "SELECT COUNT(*) FROM Users WHERE MailAddr = @MailAddr";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@MailAddr", EmailTextBox.Text);
                            var count = await command.ExecuteScalarAsync();

                            if ((int)count > 0)
                            {
                                ErrorMessage.Text = "Пользователь уже существует";
                                ErrorMessage.Visibility = Visibility.Visible;
                                return;
                            }

                            query = "BEGIN INSERT INTO Users (MailAddr, Passw) VALUES (@MailAddr, @Passw) END;";
                            command.CommandText = query;
                            command.Parameters.AddWithValue("@Passw", HashPassword(PasswordBox.Password));
                            await command.ExecuteNonQueryAsync();
                            ErrorMessage.Text = "Регистрация успешна";
                            ErrorMessage.Foreground = (SolidColorBrush)Application.Current.Resources["AccentColor"];

                            IsRegistrationMode.IsChecked = false;
                            AuthButton.Content = "Войти";
                            PasswordBox.Clear();
                        }
                    }
                    else
                    {
                        string query = "SELECT IdU FROM Users WHERE MailAddr = @MailAddr AND Passw = @Passw";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@MailAddr", EmailTextBox.Text);
                            command.Parameters.AddWithValue("@Passw", HashPassword(PasswordBox.Password));
                            var result = await command.ExecuteScalarAsync();

                            if (result == null)
                            {
                                ErrorMessage.Text = "Неверный email или пароль";
                                ErrorMessage.Visibility = Visibility.Visible;
                                return;
                            }

                            CurrentUserId = Convert.ToInt32(result);
                            ErrorMessage.Text = "Вход успешен";
                            ErrorMessage.Foreground = (SolidColorBrush)Application.Current.Resources["AccentColor"];

                            this.DialogResult = true;
                            CheckAdmin(); 
                            AdminStatusChanged?.Invoke();
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = "Ошибка: " + ex.Message;
                ErrorMessage.Visibility = Visibility.Visible;
            }
        }
        public static int CheckAdmin()
        {
            return CurrentUserId == 1002 ? 1 : 0;
        }
        public static void SetUserID(int id)
        {
            CurrentUserId = id;
        }
        public static int UserID()
        {
            return CurrentUserId;
        }
        private void IsRegistrationMode_Checked(object sender, RoutedEventArgs e)
        {
            AuthButton.Content = "Зарегистрироваться";
            ErrorMessage.Visibility = Visibility.Collapsed;
        }

        private void IsRegistrationMode_Unchecked(object sender, RoutedEventArgs e)
        {
            AuthButton.Content = "Войти";
            ErrorMessage.Visibility = Visibility.Collapsed;
        }
    }
}