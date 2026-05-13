namespace RPM23.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;           // обязательное поле
        public string? ProductGroup { get; set; }           // может быть null
        public string? Manufacturer { get; set; }           // может быть null

        public virtual ICollection<ProductInWarehouse> ProductInWarehouses { get; set; } = new List<ProductInWarehouse>();
    }
}