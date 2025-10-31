using System.ComponentModel.DataAnnotations;

namespace aspiCore.Dtos.User
{
    public class UserDto
    {
        public int Id { get; set; }
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        // return role names for the user
        public List<string> Roles { get; set; } = new();
    }

    public class CreateUserDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        // accept role names in create DTO
        public List<string> Roles { get; set; } = new();

    }
}
