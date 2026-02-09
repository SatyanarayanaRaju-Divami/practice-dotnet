using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capstone_dotnet.Entities
{
    [Table("enrollments")]
    public class Enrollment
    {
        [Column("id")]
        public int Id { get; set; }
        
        [Column("user_id")]
        [Required]
        public int UserId { get; set; }
        
        [Column("policy_id")]
        [Required]
        public int PolicyId { get; set; }
        
        [Column("status")]
        [Required]
        public string Status { get; set; } // "Pending", "Approved", "Rejected"
        
        [Column("enrolled_at")]
        public DateTime EnrolledAt { get; set; }
        
        [Column("reviewed_at")]
        public DateTime? ReviewedAt { get; set; }
        
        // Navigation properties
        [ForeignKey("UserId")]
        public User? User { get; set; }
        
        [ForeignKey("PolicyId")]
        public Policy? Policy { get; set; }
    }
}
