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
            var value = await _context.Products.FindAsync(id);
            if (value == null) return false;
            
            _context.Products.Remove(value);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Product>> GetAllAsync(CancellationToken ct = default) => await _context.Products.ToListAsync(ct);

        // Sadece gosterilecek -> AsNoTracking()
        // Kategori adi lazim. -> Include
        public async Task<List<Product>> GetAllWithCategoryAsync(CancellationToken ct = default)
        {
            // CancellationToken'in basit bir uygulamasi aslinda: burada Products sorgusu calismadan once 10 sn beklemesini istiyoruz. ve sekmeyi 10sn gecmeden kapatirsak
            // CancellationToken sayesinde sorgu calismadan iptal edilecek. ve bize hata dondurecektir. 

            //Console.WriteLine(">>>>Istek geldi 10 sn bekliyorum... "); 
            //await Task.Delay(1000, ct); 
            //Console.WriteLine(">>>>Bekleme bitti, sorgu calisiyor... ");
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .ToListAsync(ct);

        }

        public async Task<Product?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id, ct);

        }
        // Degistirilecek/ silinecek -> takipli (AsNoTracking YOK... )
        public async Task<Product> GetByIdAsync(int id,CancellationToken ct = default) => await _context.Products.FindAsync(new object[] { id }, ct);

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

        }
    }
}
