using Microsoft.AspNetCore.Mvc;
using ProductCategoryApi.Application.DTOs;
using ProductCategoryApi.Contracts.Interfaces;
using ProductCategoryApi.Domain.Entities;

namespace ProductCategoryApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(int page, int pageSize)
        {
            var categories = await _service.GetAllAsync(page, pageSize);
            var dtos = categories.Select(item => new CategoryDto
            {
                Id = item.Id,
                Name = item.Name
            });
            return Ok(dtos);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null) return NotFound();

            var dto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name

            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };
            var created = await _service.CreateAsync(category);
            dto.Id = created.Id;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, dto);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryDto>> Update(int id, CategoryDto dto)
        {
            var category = new Category
            {
                Id = id,
                Name = dto.Name

            };
            var updated = await _service.UpdateAsync(id, category);
            dto.Id = updated.Id;
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id )
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

    }
}
