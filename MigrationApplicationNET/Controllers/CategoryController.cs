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
        public IActionResult Index()
        {
            var products = _repo.GetAll();
            return Ok(products);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _repo.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public IActionResult Add(Category category)
        {
            _repo.Add(category);
            return Ok(category);
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Category category)
        {
            _repo.Update(category);
            return Ok(category);
        }
    }
}
