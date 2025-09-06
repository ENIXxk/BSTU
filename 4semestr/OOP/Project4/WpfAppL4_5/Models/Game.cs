using System;
using System.Windows.Media.Imaging;

namespace WpfAppL4_5.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public float? Rating { get; set; }
        public string Category { get; set; }
        public string Size { get; set; }
        public string CountryOfOrigin { get; set; }
        public float? Discount { get; set; }
        public bool IsAvailable { get; set; }
        public string[] ImageUrls { get; set; }
        public string[] RelatedProducts { get; set; }
        public int NumberOfPurchases { get; set; }

        public string ImageUrl => (ImageUrls != null && ImageUrls.Length > 0) ? ImageUrls[0] : null;

        public BitmapImage ImageSource
        {
            get
            {
                if (!string.IsNullOrEmpty(ImageUrl))
                {
                    try
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(ImageUrl, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        return bitmap;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
                        return null;
                    }
                }
                return null;
            }
        }
    }
}
