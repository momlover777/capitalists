
using System;
using System.Collections.Generic;
using System.Windows;

namespace LibraryAuth
{
    public partial class RegisterWindow : Window
    {
        private List<User> users;

        public RegisterWindow(List<User> users)
        {
            InitializeComponent();
            this.users = users;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string repeatPassword = RepeatPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (password != repeatPassword)
            {
                MessageBox.Show("Пароли не совпадают.");
                return;
            }

            if (AccountFileManager.LoginExists(users, login))
            {
                MessageBox.Show("Такой логин уже существует.");
                return;
            }

            Client client = new Client(login, password, fullName);

            users.Add(client);

            try
            {
                AccountFileManager.SaveUsers(users);

                MessageBox.Show("Регистрация прошла успешно.");
                Close();
            }
            catch (Exception ex)
            {
                users.Remove(client);

                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
