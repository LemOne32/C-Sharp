using System.Windows;
using System.Windows.Threading;

namespace PasswordAuth
{
    public partial class LoginWindow : Window
    {
        private readonly DispatcherTimer _unlockTimer = new DispatcherTimer();

        public LoginWindow()
        {
            InitializeComponent();
            _unlockTimer.Interval = TimeSpan.FromSeconds(10);
            _unlockTimer.Tick += (s, e) =>
            {
                _unlockTimer.Stop();
                AuthButton.IsEnabled = true;
                ErrorText.Visibility = Visibility.Collapsed;
            };
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;

            var user = UserStore.FindUser(login);
            if (user == null || !UserStore.CheckPassword(user, password))
            {
                AuthButton.IsEnabled = false;
                _unlockTimer.Stop();
                _unlockTimer.Start();
                ErrorText.Text = "Неверный логин или пароль";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            ErrorText.Visibility = Visibility.Collapsed;

            if (UserStore.IsPasswordExpired(user))
            {
                var updateWindow = new UpdatePasswordWindow(login);
                updateWindow.Owner = this;
                updateWindow.ShowDialog();
                return;
            }

            var successWindow = new SuccessWindow();
            successWindow.Owner = this;
            successWindow.ShowDialog();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }
    }
}
