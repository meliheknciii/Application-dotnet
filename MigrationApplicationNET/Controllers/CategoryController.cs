using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MigrationApplicationNET.Models;
using MigrationApplicationNET.Repository;

namespace MigrationApplicationNET.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repo;
        public CategoryController(ICategoryRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _repo.GetAllAsync();
            return Ok(products);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Add(Category category)
        {
            await _repo.AddAsync(category);
            return Ok(category);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =await _repo.DeleteAsync(id);
            return deleted? NoContent() : NotFound();
        }
        [HttpPut]
        public async Task<IActionResult> Update(Category category)
        {
           await _repo.UpdateAsync(category);
           return Ok(category);
        }
    }
}
