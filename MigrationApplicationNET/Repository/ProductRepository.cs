using MigrationApplicationNET.Data;
using MigrationApplicationNET.Models;

namespace MigrationApplicationNET.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges(); 
        }

        public void Delete(int id)
        {
            var value = _context.Products.Find(id);
            _context.Products.Remove(value);
            _context.SaveChanges();
        }

        public List<Product> GetAll() => _context.Products.ToList();


        public Product GetById(int id) => _context.Products.Find(id);


        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();

        }
    }
}
