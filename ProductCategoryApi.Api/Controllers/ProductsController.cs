using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using ProductCategoryApi.Application.DTOs;
using ProductCategoryApi.Contracts.Interfaces;
using ProductCategoryApi.Domain.Entities;

namespace ProductCategoryApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(int page, int pageSize)
        {
            var product = await _service.GetAllAsync(page, pageSize);

            var dtos = product.Select(item => new ProductDto
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                CategoriIds = item.Categories.Select(F => F.Id).ToList()
            });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            if(product == null) return NotFound();

            var dto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoriIds = product.Categories.Select(item => item.Id).ToList()
            };
            return Ok(dto);
        }


        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Categories = dto.CategoriIds.Select(item => new Category { Id = item}).ToList()
            };
            var created = await _service.CreateAsync(product);
            dto.Id = created.Id;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> Update(int id, ProductDto dto)
        {
            var product = new Product
            {
                Id = id,
                Name = dto.Name,
                Price = dto.Price,
                Categories = dto.CategoriIds.Select(item => new Category {Id = item }).ToList()

            };

            var update = await _service.UpdayeAsync(id, product);

            dto.Id = update.Id;

            return Ok(dto);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
