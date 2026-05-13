using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StoreApp.Models
{
    public class ProductWithWarehousesDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ProductGroup { get; set; }
        public string Manufacturer { get; set; }
        public string WarehousesInfo { get; set; }
        public int TotalQuantity { get; set; }
    }
}

