using System;
using System.IO;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Windows;

namespace ShoesShop
{
    internal static class ShopMessages
    {
        internal static void Warn(Window owner, string text)
        {
            MessageBox.Show(owner, text, owner.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        internal static bool Confirm(Window owner, string text)
        {
            return MessageBox.Show(owner, text, owner.Title, MessageBoxButton.YesNo,
                MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }


        internal static bool Try(Window owner, Action action)
        {
            return Try(owner, () =>
            {
                action();
                return true;
            });
        }

        internal static bool Try(Window owner, Func<bool> action)
        {
            try
            {
                return action();
            }
            catch (Exception error) when (error is EntityException || error is SqlException ||
                error is DbUpdateException || error is InvalidOperationException ||
                error is IOException || error is UnauthorizedAccessException || error is FormatException ||
                error is NotSupportedException)
            {
                MessageBox.Show(owner, "Операция не выполнена. Проверьте подключение и данные, затем повторите попытку.",
                    owner.Title, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}
