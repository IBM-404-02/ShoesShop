using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ShoesShop
{
    public partial class CatalogWindow : Window
    {
        private readonly AppUser user;
        private readonly bool isAdmin;
        private List<ProductCard> productCards;

        public event EventHandler ReturnToLogin;

        public CatalogWindow(AppUser user)
        {
            InitializeComponent();

            this.user = user;
            UserName.Text = user?.FullName ?? "Гость";
            string role = user?.UserRole?.Name;
            isAdmin = role == "Администратор";
            if (role == "Менеджер" || isAdmin)
                ProductFilters.Visibility = Visibility.Visible;

            if (isAdmin)
                AddProductButton.Visibility = Visibility.Visible;

            if (OrdersWindow.CanViewOrders(user))
                OrdersButton.Visibility = Visibility.Visible;
        }

        public void LoadProducts()
        {
            var products = Core.Context.Product.AsNoTracking()
                .Include(product => product.Category)
                .Include(product => product.Manufacturer)
                .Include(product => product.Supplier)
                .Include(product => product.Unit)
                .Include(product => product.ProductStock)
                .OrderBy(product => product.Article)
                .ToList();

            if (ProductFilters.Visibility == Visibility.Visible && SupplierFilter.ItemsSource == null)
            {
                var suppliers = Core.Context.Supplier.AsNoTracking().OrderBy(supplier => supplier.Name).ToList();
                suppliers.Insert(0, new Supplier { Name = "Все поставщики" });
                SupplierFilter.ItemsSource = suppliers;
                SupplierFilter.SelectedIndex = 0;
            }

            productCards = products.Select(product => new ProductCard(product)).ToList();
            ApplyFilters();
        }

        private void Filters_Changed(object sender, RoutedEventArgs e)
        {
            if (productCards != null)
                ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<ProductCard> result = productCards;
            var supplier = SupplierFilter.SelectedItem as Supplier;
            if (supplier != null && supplier.SupplierId != 0)
                result = result.Where(card => card.Product.SupplierId == supplier.SupplierId);

            var words = SearchBox.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            result = result.Where(card => words.All(word =>
                card.SearchText.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0));

            if (StockSort.SelectedIndex == 1)
                result = result.OrderBy(card => card.Stock);
            if (StockSort.SelectedIndex == 2)
                result = result.OrderByDescending(card => card.Stock);

            ProductsList.ItemsSource = result.ToList();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            OpenProduct(null);
        }

        private void Product_Click(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject source &&
                ItemsControl.ContainerFromElement(ProductsList, source) is ListBoxItem item &&
                item.Content is ProductCard card)
                OpenProduct(card.Product.Article);
        }

        private void Product_KeyDown(object sender, KeyEventArgs e)
        {
            if (isAdmin && e.Key == Key.Enter && ProductsList.SelectedItem is ProductCard card)
            {
                e.Handled = true;
                OpenProduct(card.Product.Article);
            }
        }

        private void OpenProduct(string article)
        {
            if (!isAdmin)
                return;

            ShopMessages.Try(this, () =>
            {
                var editor = new ProductEditor(article) { Owner = this };
                if (editor.ShowDialog() == true)
                    LoadProducts();
            });
        }

        private void List_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var viewer = FindScrollViewer(ProductsList);
            if (viewer == null)
                return;

            const double pixelsPerNotch = 48;
            viewer.ScrollToVerticalOffset(viewer.VerticalOffset - e.Delta * pixelsPerNotch / Mouse.MouseWheelDeltaForOneLine);
            e.Handled = true;
        }

        private static ScrollViewer FindScrollViewer(DependencyObject element)
        {
            if (element is ScrollViewer viewer)
                return viewer;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
            {
                var found = FindScrollViewer(VisualTreeHelper.GetChild(element, i));
                if (found != null)
                    return found;
            }

            return null;
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersWindow.CanViewOrders(user))
                new OrdersWindow(user) { Owner = this }.ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            ReturnToLogin?.Invoke(this, EventArgs.Empty);
        }
    }
}
