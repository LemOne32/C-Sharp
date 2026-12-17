using System.Windows;

namespace PasswordAuth
{
    public partial class UpdatePasswordWindow : Window
    {
        private readonly string _login;

        public UpdatePasswordWindow(string login)
        {
            InitializeComponent();
            _login = login;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            var newPassword = NewPasswordBox.Password;
            var confirm = ConfirmPasswordBox.Password;

            if (newPassword.Length == 0)
            {
                ShowError("Новый пароль не должен быть пустым");
                return;
            }

            if (newPassword != confirm)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            var user = UserStore.FindUser(_login);
            if (user != null && UserStore.CheckPassword(user, newPassword))
            {
                ShowError("Новый пароль совпадает со старым");
                return;
            }

            UserStore.SaveUser(_login, newPassword);
            MessageBox.Show("Пароль обновлён", "Обновление пароля",
                MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
