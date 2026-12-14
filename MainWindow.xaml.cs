
using System;
using System.Collections.Generic;
using System.Windows;

namespace LibraryAuth
{
    public partial class MainWindow : Window
    {
        List<User> users = new List<User>();
        User currentUser;

        public MainWindow()
        {
            InitializeComponent();

            LoadUsers();
            LoadLibrary();
            RefreshBooks();

            ShowLogin();
        }

        private void LoadUsers()
        {
            try
            {
                users = AccountFileManager.LoadUsers();

                if (users.Count == 0)
                {
                    Department department =
                        new Department("Библиотечный отдел");

                    users.Add(new Client(
                        "client", "1234", "Иванов Иван"));

                    users.Add(new Employee(
                        "employee", "5678", "Петров Петр", department));

                    AccountFileManager.SaveUsers(users);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки пользователей: " + ex.Message);

                users = new List<User>();
            }
        }

        private void LoadLibrary()
        {
            try
            {
                List<Book> savedBooks = FileManager.LoadBooks();

                if (savedBooks != null && savedBooks.Count > 0)
                {
                    BooksStorage.Items = savedBooks;
                }
                else
                {
                    AddDefaultBooks();
                    FileManager.SaveBooks(BooksStorage.Items);
                }
            }
            catch (Exception ex)
            {
                AddDefaultBooks();

                MessageBox.Show(
                    "Не удалось загрузить книги: " + ex.Message);
            }
        }

        private void AddDefaultBooks()
        {
            BooksStorage.Items.Clear();

            BooksStorage.Items.Add(new Book("Мастер и Маргарита", "М. Булгаков", "Роман", 1967));
            BooksStorage.Items.Add(new Book("Преступление и наказание", "Ф. Достоевский", "Роман", 1866));
            BooksStorage.Items.Add(new Book("Война и мир", "Л. Толстой", "Роман", 1869));
            BooksStorage.Items.Add(new Book("Евгений Онегин", "А. Пушкин", "Поэма", 1833));
            BooksStorage.Items.Add(new Book("Отцы и дети", "И. Тургенев", "Роман", 1862));
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            currentUser = null;

            foreach (User user in users)
            {
                if (user.Login == login && user.CheckPassword(password))
                {
                    currentUser = user;
                    break;
                }
            }

            if (currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }

            if (currentUser is Client)
            {
                ClientNameText.Text = "Клиент: " + currentUser.FullName;
                RefreshBooks();
                ShowClient();
            }
            else if (currentUser is Employee employee)
            {
                EmployeeNameText.Text =
                    "Сотрудник: " + employee.FullName +
                    " | Подразделение: " + employee.Department.Name;

                RefreshBooks();
                ShowEmployee();
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow window = new RegisterWindow(users);
            window.Owner = this;
            window.ShowDialog();
        }

        private void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser == null)
            {
                return;
            }

            ChangePasswordWindow window =
                new ChangePasswordWindow(currentUser, users);

            window.Owner = this;
            window.ShowDialog();
        }

        private void RefreshBooks()
        {
            ClientBooksList.ItemsSource = null;
            ClientBooksList.ItemsSource = BooksStorage.Items;

            EmployeeBooksGrid.ItemsSource = null;
            EmployeeBooksGrid.ItemsSource = BooksStorage.Items;
        }

        private void RefreshBooksButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshBooks();
            MessageBox.Show("Список книг обновлён.");
        }

        private void ManageBooksButton_Click(object sender, RoutedEventArgs e)
        {
            BookManagementWindow window = new BookManagementWindow();
            window.Owner = this;
            window.ShowDialog();

            RefreshBooks();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            currentUser = null;
            ShowLogin();
        }

        private void ShowLogin()
        {
            LoginPanel.Visibility = Visibility.Visible;
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;

            LoginTextBox.Clear();
            PasswordBox.Clear();
        }

        private void ShowClient()
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            ClientPanel.Visibility = Visibility.Visible;
            EmployeePanel.Visibility = Visibility.Collapsed;
        }

        private void ShowEmployee()
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Visible;
        }
    }
}
