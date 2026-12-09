using System.Collections.Generic;
using System.Windows;

namespace LibraryAuth
{
    public partial class MainWindow : Window
    {
        List<User> users = new List<User>();
        Books library = new Books();

        public MainWindow()
        {
            InitializeComponent();

            Department department = new Department("Библиотечный отдел");

            users.Add(new Client("client", "1234", "Иванов Иван"));
            users.Add(new Employee("employee", "5678", "Петров Петр", department));

            library.Items.Add(new Book("Мастер и Маргарита", "М. Булгаков", "Роман", 1967));
            library.Items.Add(new Book("Преступление и наказание", "Ф. Достоевский", "Роман", 1866));
            library.Items.Add(new Book("Война и мир", "Л. Толстой", "Роман", 1869));
            library.Items.Add(new Book("Евгений Онегин", "А. Пушкин", "Поэма", 1833));
            library.Items.Add(new Book("Отцы и дети", "И. Тургенев", "Роман", 1862));

            ClientBooksList.ItemsSource = library.Items;
            EmployeeBooksGrid.ItemsSource = library.Items;

            ShowLogin();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            User currentUser = null;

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
                ShowClient();
            }
            else if (currentUser is Employee employee)
            {
                EmployeeNameText.Text =
                    "Сотрудник: " + employee.FullName +
                    " | Подразделение: " + employee.Department.Name;

                ShowEmployee();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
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