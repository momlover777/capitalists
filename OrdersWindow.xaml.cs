using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace LibraryAuth
{
    public partial class OrdersWindow : Window
    {
        private List<BookOrder> orders;

        public OrdersWindow()
        {
            InitializeComponent();

            orders = OrderFileManager.LoadOrders();
            RefreshOrders();
        }

        private void RefreshOrders()
        {
            OrdersGrid.ItemsSource = null;
            OrdersGrid.ItemsSource = orders;
        }

        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is not BookOrder order)
            {
                MessageBox.Show("Выберите заказ для отмены.");
                return;
            }

            Book book = BooksStorage.Items.FirstOrDefault(b =>
                b.Title == order.BookTitle &&
                b.Author == order.BookAuthor &&
                b.Year == order.BookYear);

            if (book == null)
            {
                MessageBox.Show("Книга не найдена в каталоге.");
                return;
            }

            book.Quantity++;

            orders.Remove(order);

            try
            {
                FileManager.SaveBooks(BooksStorage.Items);
                OrderFileManager.SaveOrders(orders);

                RefreshOrders();

                MessageBox.Show("Заказ отменён. Экземпляр книги возвращён в каталог.");
            }
            catch (Exception ex)
            {
                book.Quantity--;
                orders.Add(order);

                RefreshOrders();

                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}