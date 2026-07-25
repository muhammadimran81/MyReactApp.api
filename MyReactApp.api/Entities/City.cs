using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyReactApp.api.Entities
{
    public class City(string name)
    {
        [Key]
        [DatabaseGenerated (DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = name;

        [StringLength(200)]
        public string? Description { get; set; }

        public ICollection<PointOfInterest> PointofInterests { get; set; } = [];
        
    }
}
