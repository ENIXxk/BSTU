using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Security.Policy;
using System.ComponentModel;
using WpfAppL4_5.Themes;
using WpfAppL4_5.Repositories;
using WpfAppL4_5.Repositories;

namespace WpfAppL4_5
{
    public partial class Profile : Window
    {
        private bool _isEditing = false;
        private ProfileModel model;
        private int userId = AuthWindow.UserID();
        private string connectionString;

        public string ConnectionString
        {
            get { return connectionString; }
            set { connectionString = value; }
        }

        private async void Profile_Loaded(object sender, RoutedEventArgs e)
        {
            await model.LoadInfo();
        }
        public Profile()
        {
            InitializeComponent();
            connectionString = "Data Source=localhost;Initial Catalog=GameStoreWPF;TrustServerCertificate=True;Integrated Security=True;";

            var unitOfWork = new UnitOfWork(connectionString);
            model = new ProfileModel(unitOfWork, userId);

            DataContext = model;
            Loaded += Profile_Loaded;
            CommandBindings.Add(new CommandBinding(AppCommands.SaveProfile, ExecuteSaveProfile));
        }


        private void ExecuteSaveProfile(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Профиль сохранён через команду!");
            _ = model.SaveInfo(); 
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string cultureCode = selectedItem.Tag.ToString();
                Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureCode);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);
                var dict = new ResourceDictionary();
                switch (cultureCode)
                {
                    case "en-US":
                        dict.Source = new Uri("Resources/English.xaml", UriKind.Relative);
                        break;
                    case "ru-RU":
                        dict.Source = new Uri("Resources/Russian.xaml", UriKind.Relative);
                        break;
                }
                var oldDict = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.StartsWith("Resources/StringResources."));
                if (oldDict != null)
                    Application.Current.Resources.MergedDictionaries.Remove(oldDict);
                Application.Current.Resources.MergedDictionaries.Add(dict);
            }
        }
        private async void ExitButtn_Click(object sebder, RoutedEventArgs e)
        {
            AuthWindow.SetUserID(-1);
            this.Close();
        }
        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            model.IsEditing = !model.IsEditing;
            if (_isEditing)
            {
                await model.SaveInfo();
                model.IsEditing = false;
                MessageBox.Show("Изменения сохранены!");
            }
            else
            {
                model.SaveStateForUndo();
                model.IsEditing = true;
                MessageBox.Show("Режим редактирования активирован");
            }
            DataContext = null;
            DataContext = model;
        }
        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            model.Undo();
        }

        private void Redo_Click(object sender, RoutedEventArgs e)
        {
            model.Redo();
        }

        private async void ToSaveInfo(object sender, RoutedEventArgs e)
        {
            await model.SaveInfo();
        }
        public void OnThemeChanged()
        {
            if (ThemeSelector.SelectedItem is ComboBoxItem selectedItem)
            {
                string themeTag = selectedItem.Tag?.ToString();
                switch (themeTag)
                {
                    case "DarkTheme":
                        ThemeManager.ApplyTheme("Themes/DarkTheme.xaml");
                        break;
                    case "LightTheme":
                        ThemeManager.ApplyTheme("Themes/LightTheme.xaml");
                        break;
                    case "RedTheme":
                        ThemeManager.ApplyTheme("Themes/RedTheme.xaml");
                        break;
                    case "BrightTheme":
                        ThemeManager.ApplyTheme("Themes/BrightTheme.xaml");
                        break;
                }
            }
        }

    }

    public class ProfileModel : INotifyPropertyChanged
    {
        private Stack<UserSnapshot> undoStack = new Stack<UserSnapshot>();
        private Stack<UserSnapshot> redoStack = new Stack<UserSnapshot>();
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string connectionString;
        private bool isEditing;
        public bool IsEditing { get => isEditing; set {isEditing = value; OnPropertyChanged(nameof(IsEditing));} }
        private int userId;
        private string email;
        public string Email { get => email; set{ email = value; OnPropertyChanged(nameof(Email)); } }
        private string name;
        public string Name { get => name; set { name = value; OnPropertyChanged(nameof(Name)); } }
        private string surname;
        public string Surname { get => surname; set { surname = value; OnPropertyChanged(nameof(Surname)); } }
        private string phonenumber;
        public string PhoneNumber { get => phonenumber; set { phonenumber = value; OnPropertyChanged(nameof(PhoneNumber)); } }
        public event PropertyChangedEventHandler PropertyChanged;
        private readonly IUnitOfWork unitOfWork;

        public ProfileModel(IUnitOfWork unitOfWork, int userId)
        {
            this.unitOfWork = unitOfWork;
            this.userId = userId;
        }

        public async Task LoadInfo()
        {
            var user = await unitOfWork.Users.GetUserProfileAsync(userId);
            Email = user.Email;
            Name = user.Name;
            Surname = user.Surname;
            PhoneNumber = user.PhoneNumber;
        }

        public async Task SaveInfo()
        {
            var user = new UserSnapshot
            {
                Email = this.Email,
                Name = this.Name,
                Surname = this.Surname,
                PhoneNumber = this.PhoneNumber
            };

            await unitOfWork.Users.SaveUserProfileAsync(userId, user);
            IsEditing = false;
            unitOfWork.CompleteAsync();
        }
        public void SaveStateForUndo()
        {
            var snapshot = new UserSnapshot
            {
                Email = this.Email,
                Name = this.Name,
                Surname = this.Surname,
                PhoneNumber = this.PhoneNumber

            };
            undoStack.Push(snapshot);
            redoStack.Clear();
        }
        public void Undo()
        {
            if (undoStack.Count > 0)
            {
                var current = new UserSnapshot
                {
                    Email = this.Email,
                    Name = this.Name,
                    Surname = this.Surname,
                    PhoneNumber = this.PhoneNumber
                };
                redoStack.Push(current);

                var prev = undoStack.Pop();
                this.Email = prev.Email;
                this.Name = prev.Name;
                this.Surname = prev.Surname;
                this.PhoneNumber = prev.PhoneNumber;
            }
        }

        public void Redo()
        {
            if (redoStack.Count > 0)
            {
                var current = new UserSnapshot
                {
                    Email = this.Email,
                    Name = this.Name,
                    Surname = this.Surname,
                    PhoneNumber = this.PhoneNumber
                };
                undoStack.Push(current);

                var next = redoStack.Pop();
                this.Email = next.Email;
                this.Name = next.Name;
                this.Surname = next.Surname;
                this.PhoneNumber = next.PhoneNumber;
            }
        }



    }

    public class UserSnapshot
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }

        public UserSnapshot Clone()
        {
            return new UserSnapshot
            {
                Email = this.Email,
                Name = this.Name,
                Surname = this.Surname,
                PhoneNumber = this.PhoneNumber
            };
        }
    }
    


}

