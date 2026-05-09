using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 

namespace CreatingCenterApp.Models
{
    public class Club
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Schedule { get; set; }

        [JsonIgnore]  
        public virtual ICollection<Member>? Members { get; set; }
    }
}