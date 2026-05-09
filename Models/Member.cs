using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 

namespace CreatingCenterApp.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public int ClubId { get; set; }

        [JsonIgnore] 
        public virtual Club? Club { get; set; }
    }
}