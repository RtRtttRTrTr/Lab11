using System;
using System.Windows;

namespace Lab11
{
    public partial class ProductEditWindow : Window
    {
        private readonly ProductRepository _repo = new ProductRepository();
        private readonly Product _product;
        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _product = product;
            if (_product != null) { txtName.Text = _product.Name; txtPrice.Text = _product.Price.ToString(); }
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            decimal price;
            if (string.IsNullOrEmpty(txtName.Text) || !decimal.TryParse(txtPrice.Text, out price) || price < 0)
            {
                lblError.Text = "Введите корректные данные."; lblError.Visibility = Visibility.Visible; return;
            }
            try
            {
                if (_product == null) _repo.Add(txtName.Text.Trim(), price);
                else _repo.Update(_product.Id, txtName.Text.Trim(), price);
                DialogResult = true;
            }
            catch (Exception ex) { lblError.Text = "Ошибка: " + ex.Message; lblError.Visibility = Visibility.Visible; }
        }
    }
}