using System;
using System.Windows;
using System.Windows.Controls;

namespace LibraryAuth
{
    public partial class BookManagementWindow : Window
    {
        public BookManagementWindow()
        {
            InitializeComponent();

            BooksGrid.ItemsSource = BooksStorage.Items;
        }

        private void BooksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Book book)
            {
                TitleTextBox.Text = book.Title;
                AuthorTextBox.Text = book.Author;
                GenreTextBox.Text = book.Genre;
                YearTextBox.Text = book.Year.ToString();
                QuantityTextBox.Text = book.Quantity.ToString();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorTextBox.Text) ||
                string.IsNullOrWhiteSpace(GenreTextBox.Text) ||
                !int.TryParse(YearTextBox.Text, out int year) ||
                !int.TryParse(QuantityTextBox.Text, out int quantity) ||
                quantity < 0)
            {
                MessageBox.Show("Заполните все поля правильно. Количество не может быть отрицательным.");
                return;
            }

            Book book = new Book(
                TitleTextBox.Text,
                AuthorTextBox.Text,
                GenreTextBox.Text,
                year);

            book.Quantity = quantity;

            BooksStorage.Items.Add(book);

            try
            {
                FileManager.SaveBooks(BooksStorage.Items);
                BooksGrid.Items.Refresh();
                ClearFields();

                MessageBox.Show("Книга добавлена и сохранена.");
            }
            catch (Exception ex)
            {
                BooksStorage.Items.Remove(book);

                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not Book book)
            {
                MessageBox.Show("Выберите книгу для изменения.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorTextBox.Text) ||
                string.IsNullOrWhiteSpace(GenreTextBox.Text) ||
                !int.TryParse(YearTextBox.Text, out int year) ||
                !int.TryParse(QuantityTextBox.Text, out int quantity) ||
                quantity < 0)
            {
                MessageBox.Show("Заполните все поля правильно. Количество не может быть отрицательным.");
                return;
            }

            string oldTitle = book.Title;
            string oldAuthor = book.Author;
            string oldGenre = book.Genre;
            int oldYear = book.Year;
            int oldQuantity = book.Quantity;

            book.Title = TitleTextBox.Text;
            book.Author = AuthorTextBox.Text;
            book.Genre = GenreTextBox.Text;
            book.Year = year;
            book.Quantity = quantity;

            try
            {
                FileManager.SaveBooks(BooksStorage.Items);

                BooksGrid.Items.Refresh();

                MessageBox.Show("Изменения сохранены в файл.");
            }
            catch (Exception ex)
            {
                book.Title = oldTitle;
                book.Author = oldAuthor;
                book.Genre = oldGenre;
                book.Year = oldYear;
                book.Quantity = oldQuantity;

                BooksGrid.Items.Refresh();

                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            TitleTextBox.Clear();
            AuthorTextBox.Clear();
            GenreTextBox.Clear();
            YearTextBox.Clear();
            QuantityTextBox.Text = "1";

            BooksGrid.SelectedItem = null;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}