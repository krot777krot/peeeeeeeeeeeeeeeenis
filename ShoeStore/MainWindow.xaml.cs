using System.Windows;
using ShoeStore.Pages;

namespace ShoeStore
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (App.IsAuthenticated)
            {
                txtUserInfo.Text = App.CurrentUserName;
                txtUserRole.Text = App.CurrentUserRoleName;

                if (App.CurrentUserRole == 1 || App.CurrentUserRole == 2)
                {
                    btnZakaz.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtUserInfo.Text = "Гость";
                txtUserRole.Text = "Гость";
            }

            MainFrame.Navigate(new TovarPage());
        }

        private void btnTovar_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TovarPage());
        }

        private void btnZakaz_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ZakazPage());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUserID = 0;
            App.CurrentUserRole = 0;
            App.CurrentUserName = "";
            App.CurrentUserRoleName = "";
            App.IsAuthenticated = false;

            Windows.LoginWindow loginWindow = new Windows.LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}