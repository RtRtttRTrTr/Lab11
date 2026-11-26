using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Npgsql;

namespace Lab11
{
    public partial class MainWindow : Window
    {
        private readonly ProductRepository _repo = new ProductRepository();
        private readonly ObservableCollection<Product> _products = new ObservableCollection<Product>();

        public MainWindow()
        {
            InitializeComponent();
            dgProducts.ItemsSource = _products;
            Loaded += (s, e) => {
                lblUser.Text = "Пользователь: " + Session.CurrentUser.Login + " (" + Session.CurrentUser.Role + ")";
                btnAdd.IsEnabled = Session.CanEdit; btnEdit.IsEnabled = false; btnDelete.IsEnabled = false;
                LoadProducts();
            };
        }

        private void LoadProducts() { _products.Clear(); foreach (var p in _repo.GetAll()) _products.Add(p); }
        private void dgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool has = dgProducts.SelectedItem != null;
            btnEdit.IsEnabled = Session.CanEdit && has; btnDelete.IsEnabled = Session.CanDelete && has;
        }
        private void dgProducts_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Delete) btnDelete_Click(sender, e); }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.CanEdit) return;
            if (new ProductEditWindow(null).ShowDialog() == true) LoadProducts();
        }
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.CanEdit) return;
            var sel = dgProducts.SelectedItem as Product;
            if (sel != null && new ProductEditWindow(sel).ShowDialog() == true) LoadProducts();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.CanDelete) { MessageBox.Show("Нет прав."); return; }
            var sel = dgProducts.SelectedItem as Product;
            if (sel == null) return;
            if (MessageBox.Show("Удалить " + sel.Name + "?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            try
            {
                if (_repo.Delete(sel.Id) == 1) _products.Remove(sel);
                else LoadProducts();
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23503") MessageBox.Show("Товар используется в заказах.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                else MessageBox.Show(ex.Message);
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            Session.Logout(); new LoginWindow().Show(); Close();
        }
    }
}