using RPM23.Models;
using StoreApp.Models;
using System;
using System.Windows;

namespace StoreApp
{
    public partial class MainWindow : Window
    {
        private string _userFullName;

        public MainWindow(string userFullName)
        {
            InitializeComponent();
            _userFullName = userFullName;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblUser.Text = $"Добро пожаловать, {_userFullName}";
            await LoadProducts();
        }

        private async System.Threading.Tasks.Task LoadProducts()
        {
            try
            {
                var products = await ApiHelper.GetAsync<System.Collections.Generic.List<ProductWithWarehousesDTO>>("products/withwarehouses");
                listViewProducts.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWin = new EditProductWindow((Product)null);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true)
                _ = LoadProducts();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (listViewProducts.SelectedItem is ProductWithWarehousesDTO selected)
            {
                var editWin = new EditProductWindow(selected);
                editWin.Owner = this;
                if (editWin.ShowDialog() == true)
                    _ = LoadProducts();
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (listViewProducts.SelectedItem is ProductWithWarehousesDTO selected)
            {
                var result = MessageBox.Show($"Удалить товар '{selected.Name}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await ApiHelper.DeleteAsync("products", selected.Id);
                        await LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Ошибка");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void BtnWarehouses_Click(object sender, RoutedEventArgs e)
        {
            if (listViewProducts.SelectedItem is ProductWithWarehousesDTO selected)
            {
                try
                {
                    var links = await ApiHelper.GetAsync<System.Collections.Generic.List<ProductInWarehouse>>($"ProductInWarehouse/byproduct/{selected.Id}");
                    var win = new EditProductWarehouseWindow(selected.Id, selected.Name, links);
                    win.Owner = this;
                    if (win.ShowDialog() == true)
                        await LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки остатков:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования складов", "Внимание");
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // При выходе показываем окно авторизации заново
            var loginWin = new LoginWindow();
            loginWin.Show();
            this.Close();
        }
    }
}