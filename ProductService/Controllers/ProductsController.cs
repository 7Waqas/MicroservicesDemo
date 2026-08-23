using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.DTOs;
using ProductService.Models;
using ProductService.Repositories;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductReadDto>>> GetAll()
        {
            var products = await productRepository.GetAllAsync();
            var result = products.Select(p => new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuatity = p.StockQuatity

            }).ToList();
            return Ok(result);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductReadDto>> GetbyId(int id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }
            return Ok(new ProductReadDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuatity = product.StockQuatity
            });
        }

        [HttpPost]
        public async Task<ActionResult<ProductReadDto>> CreateProduct(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuatity = dto.StockQuatity
            };
            var created = await productRepository.AddAsync(product);
            var readDto = new ProductReadDto
            {
                Id = created.Id,
                Name = created.Name,
                Description = created.Description,
                Price = created.Price,
                StockQuatity = created.StockQuatity
            };
            return CreatedAtAction(nameof(GetbyId), new { id = readDto.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductReadDto>> UpdateProduct(int id, ProductUpdateDto dto)
        {
            var product = new Product
            {
                Id = id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuatity = dto.StockQuatity
            };
            var sucess = await productRepository.UpdateAsync(product);
            if (!sucess) return NotFound();

            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ProductReadDto>> DeleteProduct(int id)
        {
            var sucess = await productRepository.DeleteAsync(id);
            if (!sucess) return NotFound();

            return Ok(new ProductDeleteDto { Id = id, Deleted = true });
        }

    }
}








