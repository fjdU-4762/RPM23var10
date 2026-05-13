namespace RPM23.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserLogin { get; set; } = null!;
        public string UserPassword { get; set; } = null!;
        public string UserSurname { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? UserPatronymic { get; set; }     // может быть null
        public int RoleId { get; set; }

        public virtual Role Role { get; set; } = null!;
    }
}