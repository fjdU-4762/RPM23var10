namespace RPM23.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string? Address { get; set; }
        public int? Phone { get; set; }
        public string? ManagerName { get; set; }  

        public virtual ICollection<ProductInWarehouse> ProductInWarehouses { get; set; } = new List<ProductInWarehouse>();
    }
}