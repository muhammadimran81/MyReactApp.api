using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyReactApp.api.Entities
{
    public class Product(string name)
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = name;
        
        [StringLength(200)]
        public string? Description { get; set; }
        
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
