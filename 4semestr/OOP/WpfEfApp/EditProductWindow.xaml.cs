using System.Windows;
using WpfEfApp.Data;
using WpfEfApp.Models;

namespace WpfEfApp
{
    public partial class EditProductWindow : Window
    {
        public Product EditedProduct { get; private set; }

        public EditProductWindow(Product product = null)
        {
            InitializeComponent();

            using var context = new AppDbContext();
            CategoryComboBox.ItemsSource = context.Categories.ToList();
            CategoryComboBox.DisplayMemberPath = "Name";
            CategoryComboBox.SelectedValuePath = "CategoryId";

            if (product != null)
            {
                EditedProduct = new Product
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Price = product.Price,
                    CategoryId = product.CategoryId
                };

                NameTextBox.Text = EditedProduct.Name;
                PriceTextBox.Text = EditedProduct.Price.ToString();
                CategoryComboBox.SelectedValue = EditedProduct.CategoryId;
                Title = "Редактировать продукт";
            }
            else
            {
                EditedProduct = new Product();
                Title = "Добавить продукт";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                !decimal.TryParse(PriceTextBox.Text, out var price) ||
                CategoryComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля корректно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EditedProduct.Name = NameTextBox.Text;
            EditedProduct.Price = price;
            EditedProduct.CategoryId = (int)CategoryComboBox.SelectedValue;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
