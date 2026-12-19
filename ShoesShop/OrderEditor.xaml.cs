using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShoesShop
{
    public partial class OrderEditor : Window
    {
        private readonly int? orderId;
        private readonly ObservableCollection<ItemRow> rows = new ObservableCollection<ItemRow>();
        private readonly bool canKeepEmptyDate;
        private DatePicker invalidDate;

        public OrderEditor(int? orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            Title = orderId.HasValue ? "Редактирование заказа № " + orderId : "Добавление заказа";
            ItemsGrid.ItemsSource = rows;
            DeleteButton.Visibility = orderId.HasValue ? Visibility.Visible : Visibility.Collapsed;

            using (var db = new ShoesShopExamEntities())
            {
                CustomerBox.ItemsSource = db.AppUser.OrderBy(x => x.FullName).ToList();
                StatusBox.ItemsSource = db.OrderStatus.OrderBy(x => x.Name).ToList();
                PickupBox.ItemsSource = db.PickupPoint.OrderBy(x => x.PickupPointId).ToList();
                ArticleColumn.ItemsSource = db.Product.OrderBy(p => p.Article)
                    .Select(p => new ProductOption { Article = p.Article, Name = p.Name }).ToList();
                if (!orderId.HasValue)
                {
                    OrderDateBox.SelectedDate = DateTime.Today;
                    return;
                }

                var order = db.CustomerOrder.Include(o => o.OrderItem)
                    .Single(o => o.OrderId == orderId.Value);
                canKeepEmptyDate = !order.OrderDate.HasValue;
                CustomerBox.SelectedValue = order.UserId;
                PickupBox.SelectedValue = order.PickupPointId;
                StatusBox.SelectedValue = order.OrderStatusId;
                PickupCodeBox.Text = order.PickupCode;
                OrderDateBox.SelectedDate = order.OrderDate;
                DeliveryDateBox.SelectedDate = order.DeliveryDate;
                foreach (var item in order.OrderItem.OrderBy(i => i.Article))
                    rows.Add(new ItemRow { Article = item.Article, Quantity = item.Quantity.ToString() });
            }
        }

        private void Date_Invalid(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            invalidDate = (DatePicker)sender;
            ShopMessages.Warn(this, "Введите корректную дату или выберите её в календаре.");
        }

        private void Date_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (ReferenceEquals(sender, invalidDate))
                invalidDate = null;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (invalidDate != null)
            {
                var picker = invalidDate;
                invalidDate = null;
                picker.Focus();
                return;
            }

            if (!ItemsGrid.CommitEdit(DataGridEditingUnit.Cell, true) ||
                !ItemsGrid.CommitEdit(DataGridEditingUnit.Row, true))
            {
                ShopMessages.Warn(this, "Завершите редактирование позиции заказа.");
                return;
            }
            DateTime? orderDate = OrderDateBox.SelectedDate;
            DateTime? deliveryDate = DeliveryDateBox.SelectedDate;
            string pickupCode = PickupCodeBox.Text.Trim();
            if (CustomerBox.SelectedItem == null || PickupBox.SelectedItem == null || StatusBox.SelectedItem == null ||
                pickupCode.Length == 0 || !deliveryDate.HasValue || (!orderDate.HasValue && !canKeepEmptyDate) ||
                orderDate > deliveryDate || rows.Count == 0)
            {
                ShopMessages.Warn(this, "Заполните данные и состав заказа. Дата выдачи должна быть не раньше даты заказа.");
                return;
            }

            var items = new Dictionary<string, int>();
            foreach (var row in rows)
            {
                if (string.IsNullOrEmpty(row.Article) || items.ContainsKey(row.Article))
                {
                    ShopMessages.Warn(this, "Выберите товар в каждой строке. Каждый артикул можно указать один раз.");
                    return;
                }

                if (!int.TryParse(row.Quantity, out int count) || count <= 0)
                {
                    ShopMessages.Warn(this, "У каждой позиции должно быть положительное целое количество.");
                    return;
                }

                items.Add(row.Article, count);
            }

            if (ShopMessages.Try(this, () =>
            {
                using (var db = new ShoesShopExamEntities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var order = orderId.HasValue ? db.CustomerOrder.Include(o => o.OrderItem)
                        .Single(o => o.OrderId == orderId.Value) : new CustomerOrder();
                    if (!orderId.HasValue)
                    {
                        order.OrderId = (db.CustomerOrder.Max(o => (int?)o.OrderId) ?? 0) + 1;
                        db.CustomerOrder.Add(order);
                    }

                    order.UserId = (int)CustomerBox.SelectedValue;
                    order.OrderStatusId = (int)StatusBox.SelectedValue;
                    order.PickupPointId = (int)PickupBox.SelectedValue;
                    order.PickupCode = pickupCode;
                    order.OrderDate = orderDate;
                    order.DeliveryDate = deliveryDate.Value;

                    foreach (var item in order.OrderItem.ToList())
                    {
                        if (items.TryGetValue(item.Article, out int count))
                        {
                            item.Quantity = count;
                            items.Remove(item.Article);
                        }
                        else
                        {
                            db.OrderItem.Remove(item);
                        }
                    }

                    foreach (var pair in items)
                        order.OrderItem.Add(new OrderItem { Article = pair.Key, Quantity = pair.Value });

                    db.SaveChanges();
                    transaction.Commit();
                }
            }))
                DialogResult = true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!orderId.HasValue || !ShopMessages.Confirm(this, "Удалить заказ № " + orderId + " со всеми позициями?"))
                return;

            if (ShopMessages.Try(this, () => DeleteOrder(orderId.Value)))
                DialogResult = true;
        }

        private static void DeleteOrder(int id)
        {
            using (var db = new ShoesShopExamEntities())
            {
                var order = db.CustomerOrder.Include(item => item.OrderItem).Single(item => item.OrderId == id);
                db.OrderItem.RemoveRange(order.OrderItem.ToList());
                db.CustomerOrder.Remove(order);
                db.SaveChanges();
            }
        }

        public sealed class ItemRow
        {
            public string Article { get; set; }
            public string Quantity { get; set; } = "1";
        }

        public sealed class ProductOption
        {
            public string Article { get; set; }
            public string Name { get; set; }
            public string Label => Article + " — " + Name;
        }
    }
}
