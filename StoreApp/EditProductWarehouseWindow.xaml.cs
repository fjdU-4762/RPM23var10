using RPM23.Models;
using StoreApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StoreApp
{
    public partial class EditProductWarehouseWindow : Window
    {
        private int _productId;
        private string _productName;
        private List<ProductInWarehouse> _originalLinks;
        private List<Warehouse> _allWarehouses;

        public EditProductWarehouseWindow(int productId, string productName, List<ProductInWarehouse> existingLinks)
        {
            InitializeComponent();
            _productId = productId;
            _productName = productName;
            _originalLinks = existingLinks ?? new List<ProductInWarehouse>();
            DataContext = this;
            ProductName = _productName;
            LoadWarehouses();
            PrepareGrid();
        }

        public string ProductName { get; set; }

        private async void LoadWarehouses()
        {
            try
            {
                _allWarehouses = await ApiHelper.GetAsync<List<Warehouse>>("warehouses");
                colWarehouse.ItemsSource = _allWarehouses;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки складов: {ex.Message}");
            }
        }

        private void PrepareGrid()
        {
            var editableList = _originalLinks.Select(l => new ProductInWarehouse
            {
                WarehouseId = l.WarehouseId,
                ProductId = l.ProductId,
                Quantity = l.Quantity,
                Warehouse = l.Warehouse
            }).ToList();
            dgLinks.ItemsSource = editableList;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            var newLinks = dgLinks.ItemsSource as List<ProductInWarehouse>;
            if (newLinks == null) return;

            foreach (var old in _originalLinks)
            {
                if (!newLinks.Any(n => n.WarehouseId == old.WarehouseId))
                {
                    await ApiHelper.DeleteCompositeAsync("ProductInWarehouse", $"{old.WarehouseId}/{_productId}");
                }
            }

            foreach (var link in newLinks)
            {
                link.ProductId = _productId;
                var existing = _originalLinks.FirstOrDefault(l => l.WarehouseId == link.WarehouseId);
                if (existing == null)
                {
                    await ApiHelper.PostAsync("ProductInWarehouse", link);
                }
                else if (existing.Quantity != link.Quantity)
                {
                    await ApiHelper.PutCompositeAsync("ProductInWarehouse", $"{link.WarehouseId}/{_productId}", link);
                }
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}