using RPM23.Models;
using StoreApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace StoreApp
{
    public partial class EditProductWindow : Window
    {
        private Product _currentProduct;
        private bool _isNew;
        private List<Warehouse> _allWarehouses;
        private ObservableCollection<ProductLinkViewModel> _productLinks;

        public EditProductWindow(Product product)
        {
            InitializeComponent();
            _currentProduct = product ?? new Product();
            _isNew = (product == null);
            _productLinks = new ObservableCollection<ProductLinkViewModel>();

            Title = _isNew ? "Добавление товара" : "Редактирование товара";
            DataContext = _currentProduct;

            Loaded += async (s, e) => await LoadData();
        }

        public EditProductWindow(ProductWithWarehousesDTO dto) : this(new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            ProductGroup = dto.ProductGroup,
            Manufacturer = dto.Manufacturer
        })
        {
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            try
            {
                _allWarehouses = await ApiHelper.GetAsync<List<Warehouse>>("warehouses");
                colWarehouse.ItemsSource = _allWarehouses;

                if (!_isNew && _currentProduct.Id > 0)
                {
                    var links = await ApiHelper.GetAsync<List<ProductInWarehouse>>($"ProductInWarehouse/byproduct/{_currentProduct.Id}");
                    foreach (var link in links)
                    {
                        _productLinks.Add(new ProductLinkViewModel
                        {
                            WarehouseId = link.WarehouseId,
                            ProductId = link.ProductId,
                            Quantity = link.Quantity,
                            MarkForDelete = false
                        });
                    }
                }

                dgWarehouses.ItemsSource = _productLinks;

                if (!string.IsNullOrEmpty(_currentProduct.ProductGroup))
                {
                    cmbProductGroup.Text = _currentProduct.ProductGroup;
                }
                txtManufacturer.Text = _currentProduct.Manufacturer;
                txtName.Text = _currentProduct.Name;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void AddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new QuickAddWarehouseWindow();
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true && addWindow.AddedWarehouse != null)
            {
                _allWarehouses.Add(addWindow.AddedWarehouse);
                colWarehouse.ItemsSource = null;
                colWarehouse.ItemsSource = _allWarehouses;

                _productLinks.Add(new ProductLinkViewModel
                {
                    WarehouseId = addWindow.AddedWarehouse.Id,
                    ProductId = _currentProduct.Id,
                    Quantity = 0,
                    MarkForDelete = false
                });
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            _currentProduct.Name = txtName.Text.Trim();
            _currentProduct.ProductGroup = cmbProductGroup.Text.Trim();
            _currentProduct.Manufacturer = txtManufacturer.Text.Trim();

            if (string.IsNullOrWhiteSpace(_currentProduct.Name))
            {
                MessageBox.Show("Название товара обязательно", "Ошибка");
                return;
            }

            try
            {
                if (_isNew)
                {
                    var addedProduct = await ApiHelper.PostAsync("products", _currentProduct);
                    _currentProduct.Id = addedProduct.Id;
                }
                else
                {
                    await ApiHelper.PutAsync("products", _currentProduct.Id, _currentProduct);
                }

                int productId = _currentProduct.Id;

                foreach (var link in _productLinks.Where(l => l.MarkForDelete).ToList())
                {
                    await ApiHelper.DeleteCompositeAsync("ProductInWarehouse", $"{link.WarehouseId}/{productId}");
                    _productLinks.Remove(link);
                }

                foreach (var link in _productLinks.Where(l => !l.MarkForDelete))
                {
                    link.ProductId = productId;
                    await ApiHelper.PostAsync("ProductInWarehouse", new ProductInWarehouse
                    {
                        WarehouseId = link.WarehouseId,
                        ProductId = productId,
                        Quantity = link.Quantity
                    });
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
    }

    public class ProductLinkViewModel
    {
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public bool MarkForDelete { get; set; }
    }
}