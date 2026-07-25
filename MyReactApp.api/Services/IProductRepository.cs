using MyReactApp.api.Entities;
using MyReactApp.api.Model;

namespace MyReactApp.api.Services
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsReadOnlyAsync();
                

        Task<Product?> GetProductAsync(int ProductId);

        public Task<ProductDto> AddProductAsync(ProductDto product);
        

       
    }
}
