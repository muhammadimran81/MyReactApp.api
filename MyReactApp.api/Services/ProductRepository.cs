using Microsoft.EntityFrameworkCore;
using MyReactApp.api.DBContext;
using MyReactApp.api.Entities;
using MyReactApp.api.Model;

namespace MyReactApp.api.Services
{
    public class ProductRepository(CityInfoContext context) : IProductRepository
    {
        public async Task<IEnumerable<Product>> GetProductsReadOnlyAsync()
        {
            return await context.Products.AsNoTracking().
                OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Product?> GetProductAsync(int productId)
        { 
            return await context.Products
                .Where(p => p.Id == productId)
                .FirstOrDefaultAsync();
        }

        //  ADD Method
        public async Task<ProductDto> AddProductAsync(ProductDto productDto)
        {
            //  Map DTO to Entity
            var newProduct = new Product("");
            DtoToEntity(productDto, newProduct);

            //  Add to DbContext & Save
            await context.Products.AddAsync(newProduct);
            await context.SaveChangesAsync();

            //  Return DTO with newly generated Id
            //houseDetailDto.Id = newHouseEntity.Id;
            //  Step 3 - Create NEW DTO object with generated Id
            //var houseDetail = houseDetailDto with { Id = newHouseEntity.Id };
            //return houseDetail;
            return EntityToDetailDto(newProduct);

        }

        private static ProductDto EntityToDetailDto(Product e)
        {
            return new ProductDto(e.Id, e.Name, e.Description, e.Price, e.StockQuantity);
        }

        private static void DtoToEntity(ProductDto dto, Product e)
        {
            e.Name = dto.Name;
            e.Description = dto.Description;            
            e.Price = dto.Price;
            e.StockQuantity = dto.StockQuantity;
        }


    }
}
