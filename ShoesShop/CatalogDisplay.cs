using System;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ShoesShop
{
    public sealed class ProductCard
    {
        private readonly Lazy<ImageSource> image;

        public ProductCard(Product product)
        {
            Product = product;
            Stock = product.ProductStock.Sum(row => (long)row.Quantity);
            image = new Lazy<ImageSource>(() => ReadImage(product.Photo));
        }

        public Product Product { get; }
        public long Stock { get; }
        public ImageSource Image => image.Value;
        public string Title => Product.Category.Name + " | " + Product.Name;
        public bool OutOfStock => Stock == 0;
        public bool HasDiscount => Product.Discount > 0;
        public bool LargeDiscount => Product.Discount > 15;
        public decimal DiscountPrice => Product.Price * (100 - Product.Discount) / 100m;

        private static ImageSource ReadImage(string photo)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(photo))
                {
                    var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "image", Path.GetFileName(photo));
                    if (File.Exists(path))
                    {
                        using (var stream = File.OpenRead(path))
                            return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                    }
                }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                error is FormatException || error is NotSupportedException || error is ArgumentException)
            {
                // Если файл изображения недоступен или повреждён, показываем заглушку.
            }

            return new BitmapImage(new Uri("pack://application:,,,/ShoesShop;component/image/picture.png"));
        }
    }
}
