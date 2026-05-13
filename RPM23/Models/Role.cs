namespace RPM23.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = null!;  // обязательное поле

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}