using StoreApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RPM23.Models
{
    public class ProductInWarehouse
    {
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public Warehouse Warehouse { get; set; }
    }
}
