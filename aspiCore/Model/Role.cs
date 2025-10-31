using System.ComponentModel.DataAnnotations;

namespace aspiCore.Model
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        public string NameRole { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}

