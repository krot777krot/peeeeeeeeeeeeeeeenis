using System;
using System.Linq;
using System.Windows;
using ShoeStore.Models;

namespace ShoeStore.Windows
{
    public partial class LoginWindow : Window
    {
        private ShoeStoreEntities1 db;

        public LoginWindow()
        {
            InitializeComponent();
            db = new ShoeStoreEntities1();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                return;
            }

            var user = db.User.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                App.CurrentUserID = user.ID_User;
                App.CurrentUserRole = user.ID_Role;
                App.CurrentUserName = $"{user.Last_Name} {user.First_name} {user.Otchestvo}";

                var role = db.Role.FirstOrDefault(r => r.ID_Role == user.ID_Role);
                App.CurrentUserRoleName = role != null ? role.Role_Name : "Пользователь";
                App.IsAuthenticated = true;

                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                txtError.Text = "Неверный логин или пароль";
            }
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUserID = 0;
            App.CurrentUserRole = 0;
            App.CurrentUserName = "Гость";
            App.CurrentUserRoleName = "Гость";
            App.IsAuthenticated = false;

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}