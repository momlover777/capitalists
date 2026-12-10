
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
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorTextBox.Text) ||
                string.IsNullOrWhiteSpace(GenreTextBox.Text) ||
                !int.TryParse(YearTextBox.Text, out int year))
            {
                MessageBox.Show("Заполните все поля правильно.");
                return;
            }

            Book book = new Book(
                TitleTextBox.Text,
                AuthorTextBox.Text,
                GenreTextBox.Text,
                year);

            BooksStorage.Items.Add(book);

            BooksGrid.Items.Refresh();
            ClearFields();

            MessageBox.Show("Книга добавлена.");
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not Book book)
            {
                MessageBox.Show("Выберите книгу для редактирования.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorTextBox.Text) ||
                string.IsNullOrWhiteSpace(GenreTextBox.Text) ||
                !int.TryParse(YearTextBox.Text, out int year))
            {
                MessageBox.Show("Заполните все поля правильно.");
                return;
            }

            book.Title = TitleTextBox.Text;
            book.Author = AuthorTextBox.Text;
            book.Genre = GenreTextBox.Text;
            book.Year = year;

            BooksGrid.Items.Refresh();

            MessageBox.Show("Изменения сохранены.");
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

            BooksGrid.SelectedItem = null;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
