using System.Windows;

namespace Lab11
{
    public partial class LoginWindow : Window
    {
        private readonly UserRepository _users = new UserRepository();
        public LoginWindow() { InitializeComponent(); }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            User user = _users.Authenticate(txtLogin.Text.Trim(), pwdPassword.Password);
            if (user == null)
            {
                lblError.Text = "Неверный логин или пароль."; lblError.Visibility = Visibility.Visible;
                pwdPassword.Clear(); pwdPassword.Focus(); return;
            }
            Session.CurrentUser = user; DialogResult = true;
        }
    }
}
