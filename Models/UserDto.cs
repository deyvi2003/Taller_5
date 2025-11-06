namespace Front_Login.Models
{
    public class UserDto
    {
        public int Id { get; set; }     // ajusta a tu API
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty; // si API devuelve el nombre del rol
        public int? RoleId { get; set; } // si API solo devuelve el id
        public bool Active { get; set; }
    }
}
