using System.ComponentModel.DataAnnotations;

namespace MyReactApp.api.Model
{
    //public class ProductDto
    //{
    //    public int Id { get; set; }

    //    public string Name { get; set; } = string.Empty;

    //    public string? Description { get; set; } = string.Empty;

    //    public decimal Price { get; set; }
    //    public int StockQuantity { get; set; }
    //}
    public record ProductDto(int Id, string Name,string? Description, decimal Price, int StockQuantity);
}
