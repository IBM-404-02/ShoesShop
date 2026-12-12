using System;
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
        public event EventHandler ReturnToLogin;

        public CatalogWindow(AppUser user)
        {
            InitializeComponent();

            UserName.Text = user?.FullName ?? "Гость";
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

            ProductsList.ItemsSource = products.Select(product => new ProductCard(product)).ToList();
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

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            ReturnToLogin?.Invoke(this, EventArgs.Empty);
        }
    }
}
