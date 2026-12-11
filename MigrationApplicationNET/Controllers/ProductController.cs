using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MigrationApplicationNET.Dto;
using MigrationApplicationNET.Models;
using MigrationApplicationNET.Repository;

namespace MigrationApplicationNET.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _repo;
        public ProductController(IProductRepository repo)
        {
            _repo = repo;
        }
        // READ - HEPSI
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var products = await _repo.GetAllWithCategoryAsync(ct);
            var result = products.Select(p => new ProductListDto
            {
                Id = p.Id,
                Name = p.Name,
                Price=p.Price,
                CategoryName = p.Category!.Name
            });
            return Ok(result);
        }
        // READ - TEK 
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var p = await _repo.GetDetailsAsync(id,ct);
            if (p == null) return NotFound();

            return Ok(new ProductListDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category!.Name
            });
        }
        [HttpPost]
        public async Task<IActionResult> Add(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            await _repo.AddAsync(product);
            return CreatedAtAction(nameof(Details), new { id = product.Id }, product.Id);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(Product product)
        {
            await _repo.UpdateAsync(product);
            return Ok(product);
        }
    }
}
