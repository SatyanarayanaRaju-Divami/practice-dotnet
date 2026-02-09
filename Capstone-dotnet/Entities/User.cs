using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capstone_dotnet.Entities
{
    [Table("users")]
    public class User
    {
        [Column("id")]
        public int Id { get; set; }
        
        [Column("name")]
        [Required]
        public string Name { get; set; }
        
        [Column("email")]
        [Required]
        public string Email { get; set; }
        
        [Column("password_hash")]
        [Required]
        public string PasswordHash { get; set; }
        
        [Column("role")]
        [Required]
        public string Role { get; set; } // "User" or "Admin"
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
