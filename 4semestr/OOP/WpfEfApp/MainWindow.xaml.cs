using System.Windows;
using WpfEfApp.Data;
using WpfEfApp.Models;
using WpfEfApp.Services;

namespace WpfEfApp
{
    public partial class MainWindow : Window
    {
        private readonly ProductService _svc;
        public MainWindow()
        {
            InitializeComponent();
            var ctx = new AppDbContext();
            _svc = new ProductService(ctx);
            Loaded += MainWindow_Loaded;

            using (var context = new AppDbContext())
            {
                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(
                        new Category { Name = "Electronics" },
                        new Category { Name = "Books" },
                        new Category { Name = "Clothing" }
                    );
                    context.SaveChanges();
                }
            }
        }
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadData(); 
        }

        private async Task LoadData(string filter = null)
        {
            DataGridProducts.ItemsSource = await _svc.GetAsync(filter);
        }
        private async void Search_Click(object s, RoutedEventArgs e)
        {
            await LoadData(SearchBox.Text);
        }
        private async void Add_Click(object s, RoutedEventArgs e)
        {
            var dlg = new EditProductWindow();
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    await _svc.AddAsync(dlg.EditedProduct);
                    await LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении продукта: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private async void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridProducts.SelectedItem is Product selectedProduct)
            {
                var editWindow = new EditProductWindow(selectedProduct);
                if (editWindow.ShowDialog() == true)
                {
                    await _svc.UpdateAsync(editWindow.EditedProduct);
                    await LoadData();
                }
            }
        }




        private async void Delete_Click(object obj, RoutedEventArgs e)
        {
            if (DataGridProducts.SelectedItem is Product productToDelete)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить продукт: {productToDelete.Name}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _svc.DeleteAsync(productToDelete.ProductId);
                        await LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении продукта: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}