
using System;
using System.Collections.Generic;
using System.Windows;

namespace LibraryAuth
{
    public partial class ChangePasswordWindow : Window
    {
        private User currentUser;
        private List<User> users;

        public ChangePasswordWindow(User user, List<User> users)
        {
            InitializeComponent();

            currentUser = user;
            this.users = users;
        }

        private void SavePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            string oldPassword = OldPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string repeatPassword = RepeatPasswordBox.Password;

            if (!currentUser.CheckPassword(oldPassword))
            {
                MessageBox.Show("Неверно введён текущий пароль.");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Введите новый пароль.");
                return;
            }

            if (newPassword != repeatPassword)
            {
                MessageBox.Show("Новые пароли не совпадают.");
                return;
            }

            string previousPassword = currentUser.GetPassword();

            currentUser.ChangePassword(newPassword);

            try
            {
                AccountFileManager.SaveUsers(users);

                MessageBox.Show("Пароль успешно изменён.");
                Close();
            }
            catch (Exception ex)
            {
                currentUser.ChangePassword(previousPassword);

                MessageBox.Show("Ошибка сохранения пароля: " + ex.Message);
            }
        }
    }
}
 