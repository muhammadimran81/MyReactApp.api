using Microsoft.AspNetCore.Mvc;
using MyReactApp.api.Entities;
using MyReactApp.api.Model;
using MyReactApp.api.Services;
using System.Threading.Tasks;

namespace MyReactApp.api.Controllers
{
    public class ProductController(IProductRepository productInfoRepository) : Controller
    {
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var productEntities = await productInfoRepository.GetProductsReadOnlyAsync();
            
            if (productEntities == null || !productEntities.Any())
                return NoContent();

            return Ok(productEntities);
        }

        
        [HttpGet("{id:int}", Name = "GetProductById")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            if (id <= 0)
                return BadRequest($"Invalid Id {id} provided.");  // 400 - Bad input

            var product = await productInfoRepository.GetProductAsync(id);
            if (product == null)
                return NotFound($"product with Id {id} not found."); // 404 - Not found

            return Ok(product);                                // 200 - Success
        }
    }
}
