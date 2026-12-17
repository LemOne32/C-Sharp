using System.Windows;

namespace PasswordAuth
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;
            var confirm = ConfirmPasswordBox.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                ShowError("Логин и пароль не должны быть пустыми");
                return;
            }

            if (UserStore.UserExists(login))
            {
                ShowError("Такой логин уже существует");
                return;
            }

            if (password != confirm)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            UserStore.SaveUser(login, password);
            MessageBox.Show("Регистрация выполнена", "Регистрация",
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
