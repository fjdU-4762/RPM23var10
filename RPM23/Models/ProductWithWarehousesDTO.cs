namespace RPM23.Models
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