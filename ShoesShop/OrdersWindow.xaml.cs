using System.Data.Entity;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WSUniversalLib;

namespace ShoesShop
{
    public partial class OrdersWindow : Window
    {
        private readonly bool isAdmin;

        public OrdersWindow(AppUser user)
        {
            if (!CanViewOrders(user))
                throw new System.InvalidOperationException("Просматривать заказы могут менеджер и администратор.");

            InitializeComponent();
            isAdmin = user.UserRole.Name == "Администратор";
            UserName.Text = user.FullName;
            AdminActions.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            Loaded += (sender, args) => ReloadOrders();
        }

        public static bool CanViewOrders(AppUser user)
        {
            string role = user?.UserRole?.Name;
            return role == "Менеджер" || role == "Администратор";
        }

        private void ReloadOrders()
        {
            PurchaseResult.Visibility = Visibility.Collapsed;
            ShopMessages.Try(this, () =>
            {
                OrdersList.ItemsSource = Core.Context.CustomerOrder.AsNoTracking()
                    .Include(o => o.OrderStatus).Include(o => o.AppUser).Include(o => o.PickupPoint)
                    .Include(o => o.OrderItem.Select(item => item.Product))
                    .OrderBy(o => o.OrderId).ToList();
            });
        }

        private void CalculatePurchase_Click(object sender, RoutedEventArgs e)
        {
            var order = (CustomerOrder)((Button)sender).DataContext;
            var calculation = new Calculation();
            var lines = new List<string> { $"Заказ № {order.OrderId}. Расчёт закупки" };
            long total = 0;
            bool hasError = false;

            foreach (OrderItem position in order.OrderItem.OrderBy(item => item.Article))
            {
                Product product = position.Product;
                int quantity = calculation.GetQuantityForOrder(product.CategoryId, product.SupplierId,
                    position.Quantity, (float)product.Price, product.Discount);
                if (quantity < 0)
                {
                    lines.Add($"{position.Article} — расчёт недоступен для этих данных.");
                    hasError = true;
                    continue;
                }

                lines.Add($"{position.Article} — {quantity:N0}");
                total += quantity;
            }

            lines.Add(hasError ? "Итого: не рассчитано." : $"Итого: {total:N0}");
            PurchaseResult.Text = string.Join(System.Environment.NewLine, lines);
            PurchaseResult.Visibility = Visibility.Visible;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        private void Order_Click(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject source &&
                ItemsControl.ContainerFromElement(OrdersList, source) is ListBoxItem item &&
                item.Content is CustomerOrder order)
                OpenEditor(order.OrderId);
        }

        private void Order_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && OrdersList.SelectedItem is CustomerOrder order)
            {
                e.Handled = isAdmin;
                OpenEditor(order.OrderId);
            }
        }

        private void OpenEditor(int? orderId)
        {
            if (!isAdmin)
                return;

            bool saved = false;
            bool opened = ShopMessages.Try(this, () =>
            {
                var editor = new OrderEditor(orderId) { Owner = this };
                saved = editor.ShowDialog() == true;
            });
            if (opened && saved)
                ReloadOrders();
        }
    }
}
