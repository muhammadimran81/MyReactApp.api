namespace MyReactApp.api.Model
{
    public class CustomerProduct
    {
        public int Id { get; set; }
        public string? ProductName { get; set; }        
        public string? ProductDescription { get; set; }
        public decimal ProductPrice { get; set; }
        public int StockQuantity { get; set; }
    }
}
