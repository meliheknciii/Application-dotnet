using Microsoft.EntityFrameworkCore;
using MigrationApplicationNET.Data;
using MigrationApplicationNET.Models;
using System.Threading.Tasks;

namespace MigrationApplicationNET.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync(); 
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var value = _context.Products.Find(id);
            if (value == null) return false;
            
            _context.Products.Remove(value);
            return true;
        }

        public async Task<List<Product>> GetAllAsync() => await _context.Products.ToListAsync();

        // Sadece gosterilecek -> AsNoTracking()
        // Kategori adi lazim. -> Include
        public async Task<List<Product>> GetAllWithCategoryAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .ToListAsync();

        }

        public async Task<Product?> GetDetailsAsync(int id)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

        }
        // Degistirilecek/ silinecek -> takipli (AsNoTracking YOK... )
        public async Task<Product> GetByIdAsync(int id) => await _context.Products.FindAsync(id);

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

        }
    }
}
