using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ShoesShop
{
    public partial class ProductEditor : Window
    {
        private readonly string article;
        private readonly ObservableCollection<StockRow> rows = new ObservableCollection<StockRow>();
        private BitmapSource chosenPhoto;

        public ProductEditor(string article)
        {
            InitializeComponent();
            this.article = article;
            Title = article == null ? "Добавление товара" : "Редактирование товара";
            IdRow.Visibility = article == null ? Visibility.Collapsed : Visibility.Visible;
            ArticleBox.IsReadOnly = article != null;
            DeleteButton.Visibility = article == null ? Visibility.Collapsed : Visibility.Visible;
            StocksGrid.ItemsSource = rows;

            using (var db = new ShoesShopExamEntities())
            {
                CategoryBox.ItemsSource = db.Category.OrderBy(x => x.Name).ToList();
                ManufacturerBox.ItemsSource = db.Manufacturer.OrderBy(x => x.Name).ToList();
                SupplierBox.ItemsSource = db.Supplier.OrderBy(x => x.Name).ToList();
                UnitBox.ItemsSource = db.Unit.OrderBy(x => x.Name).ToList();

                var product = article == null ? new Product() :
                    db.Product.Include(x => x.ProductStock).Single(x => x.Article == article);
                ProductIdBox.Text = product.ProductId.ToString();
                ArticleBox.Text = product.Article;
                NameBox.Text = product.Name;
                DescriptionBox.Text = product.Description;
                PriceBox.Text = product.Price.ToString("0.00");
                DiscountBox.Text = product.Discount.ToString();
                SizeRangeBox.Text = product.SizeRange;
                CategoryBox.SelectedValue = product.CategoryId;
                ManufacturerBox.SelectedValue = product.ManufacturerId;
                SupplierBox.SelectedValue = product.SupplierId;
                UnitBox.SelectedValue = product.UnitId;
                PhotoPreview.Source = ProductCard.ReadImage(product.Photo);
                foreach (var stock in product.ProductStock.OrderBy(x => x.ShoeSize))
                    rows.Add(new StockRow { Size = stock.ShoeSize.ToString(), Quantity = stock.Quantity.ToString() });
            }
        }

        private void Photo_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
            if (dialog.ShowDialog(this) != true)
                return;

            ShopMessages.Try(this, () => LoadPhoto(dialog.FileName));
        }

        private void LoadPhoto(string path)
        {
            var photo = ProductCard.ReadBitmap(path);
            double scale = Math.Min(1, Math.Min(300d / photo.PixelWidth, 200d / photo.PixelHeight));
            chosenPhoto = scale < 1 ? new TransformedBitmap(photo, new ScaleTransform(scale, scale)) : photo;
            PhotoPreview.Source = chosenPhoto;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!StocksGrid.CommitEdit(DataGridEditingUnit.Cell, true) ||
                !StocksGrid.CommitEdit(DataGridEditingUnit.Row, true))
            {
                ShopMessages.Warn(this, "Завершите редактирование остатка.");
                return;
            }
            string newArticle = ArticleBox.Text.Trim();
            string name = NameBox.Text.Trim();
            string sizeRange = SizeRangeBox.Text.Trim();
            if (newArticle.Length == 0 || name.Length == 0 || sizeRange.Length == 0 ||
                CategoryBox.SelectedItem == null || ManufacturerBox.SelectedItem == null ||
                SupplierBox.SelectedItem == null || UnitBox.SelectedItem == null)
            {
                ShopMessages.Warn(this, "Заполните артикул, наименование, размерный ряд и выберите значения в списках.");
                return;
            }

            const NumberStyles priceFormat = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
            bool validPrice = decimal.TryParse(PriceBox.Text, priceFormat, CultureInfo.CurrentCulture, out decimal price) ||
                decimal.TryParse(PriceBox.Text, priceFormat, CultureInfo.InvariantCulture, out price);

            if (!validPrice || price < 0 || price > 9999999999.99m ||
                decimal.Round(price, 2) != price ||
                !int.TryParse(DiscountBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                ShopMessages.Warn(this, "Введите неотрицательную цену с точностью до копеек и целую скидку от 0 до 100.");
                return;
            }

            var stock = new Dictionary<int, int>();
            foreach (var row in rows)
            {
                if (!int.TryParse(row.Size, out int size) || size <= 0 ||
                    !int.TryParse(row.Quantity, out int quantity) || quantity < 0 || stock.ContainsKey(size))
                {
                    ShopMessages.Warn(this, "Для каждого остатка укажите уникальный положительный размер и целое количество от нуля.");
                    return;
                }

                stock.Add(size, quantity);
            }

            string previousPhoto = null;
            string newPhoto = null;
            bool saved = ShopMessages.Try(this, () =>
            {
                using (var db = new ShoesShopExamEntities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    if (article == null && db.Product.Any(p => p.Article == newArticle))
                    {
                        ShopMessages.Warn(this, "Такой артикул уже есть. Введите уникальный артикул.");
                        return false;
                    }

                    Product product = article == null ? new Product { Article = newArticle } :
                        db.Product.Include(p => p.ProductStock).Single(p => p.Article == article);
                    if (article == null)
                    {
                        product.ProductId = (db.Product.Max(p => (int?)p.ProductId) ?? 0) + 1;
                        db.Product.Add(product);
                    }

                    product.Name = name;
                    product.SizeRange = sizeRange;
                    product.Description = DescriptionBox.Text.Trim();
                    product.Price = price;
                    product.Discount = discount;
                    product.CategoryId = (int)CategoryBox.SelectedValue;
                    product.ManufacturerId = (int)ManufacturerBox.SelectedValue;
                    product.SupplierId = (int)SupplierBox.SelectedValue;
                    product.UnitId = (int)UnitBox.SelectedValue;

                    foreach (var old in product.ProductStock.ToList())
                    {
                        if (stock.TryGetValue(old.ShoeSize, out int quantity))
                        {
                            old.Quantity = quantity;
                            stock.Remove(old.ShoeSize);
                        }
                        else
                        {
                            db.ProductStock.Remove(old);
                        }
                    }

                    foreach (var pair in stock)
                        product.ProductStock.Add(new ProductStock { ShoeSize = pair.Key, Quantity = pair.Value });

                    if (chosenPhoto != null)
                    {
                        previousPhoto = product.Photo;
                        newPhoto = Guid.NewGuid().ToString("N") + ".png";
                        Directory.CreateDirectory(Path.GetDirectoryName(ProductCard.PhotoPath(newPhoto)));
                        using (var stream = File.Create(ProductCard.PhotoPath(newPhoto)))
                        {
                            var encoder = new PngBitmapEncoder();
                            encoder.Frames.Add(BitmapFrame.Create(chosenPhoto));
                            encoder.Save(stream);
                        }

                        product.Photo = newPhoto;
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
            });

            if (!saved)
            {
                RemoveUnusedPhoto(newPhoto);
                return;
            }

            RemoveUnusedPhoto(previousPhoto);
            DialogResult = true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (article == null)
                return;

            if (ShopMessages.Try(this, () =>
            {
                using (var db = new ShoesShopExamEntities())
                {
                    if (IsInOrder(db, article))
                    {
                        ShopMessages.Warn(this, "Товар есть в заказе. Удаление запрещено.");
                        return false;
                    }

                    var product = db.Product.Include(p => p.ProductStock).Single(p => p.Article == article);
                    if (!ShopMessages.Confirm(this, "Удалить товар «" + product.Name + "» и его остатки?"))
                        return false;

                    DeleteProduct(db, product);
                    RemoveUnusedPhoto(product.Photo);
                    return true;
                }
            }))
                DialogResult = true;
        }

        private static bool IsInOrder(ShoesShopExamEntities db, string article)
        {
            return db.OrderItem.Any(item => item.Article == article);
        }

        private static void DeleteProduct(ShoesShopExamEntities db, Product product)
        {
            db.ProductStock.RemoveRange(product.ProductStock.ToList());
            db.Product.Remove(product);
            db.SaveChanges();
        }

        private void RemoveUnusedPhoto(string photo)
        {
            if (string.IsNullOrWhiteSpace(photo) || string.Equals(photo, "picture.png", StringComparison.OrdinalIgnoreCase))
                return;

            ShopMessages.Try(this, () =>
            {
                using (var db = new ShoesShopExamEntities())
                {
                    if (!db.Product.Any(product => product.Photo == photo))
                        File.Delete(ProductCard.PhotoPath(photo));
                }
            });
        }

        public sealed class StockRow
        {
            public string Size { get; set; }
            public string Quantity { get; set; }
        }
    }
}
