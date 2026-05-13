using StoreApp.Models;
using System;
using System.Windows;

namespace StoreApp  // Было: StoreClient
{
    public partial class QuickAddWarehouseWindow : Window
    {
        public Warehouse AddedWarehouse { get; private set; }

        public QuickAddWarehouseWindow()
        {
            InitializeComponent();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            string address = txtAddress.Text.Trim();
            string phoneText = txtPhone.Text.Trim();
            string managerName = txtManagerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Введите адрес склада", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int? phone = null;
                if (!string.IsNullOrWhiteSpace(phoneText) && int.TryParse(phoneText, out int phoneValue))
                {
                    phone = phoneValue;
                }

                var newWarehouse = new Warehouse
                {
                    Address = address,
                    Phone = phone,
                    ManagerName = string.IsNullOrWhiteSpace(managerName) ? null : managerName
                };

                var added = await ApiHelper.PostAsync("warehouses", newWarehouse);

                if (added != null)
                {
                    AddedWarehouse = added;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении склада", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}