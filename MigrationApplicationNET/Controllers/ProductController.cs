using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        [HttpGet]
        public IActionResult Index()
        {
            var products = _repo.GetAll();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult Details(int id)
        {
            var product = _repo.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public IActionResult Add(Product product)
        {
            _repo.Add(product);
            return Ok(product);
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Product product)
        {
            _repo.Update(product);
            return Ok(product);
        }
    }
}
