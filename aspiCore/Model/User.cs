using System.ComponentModel.DataAnnotations;

namespace aspiCore.Model
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;
        public List<Role> Roles { get; set; } = new();
    }
}
