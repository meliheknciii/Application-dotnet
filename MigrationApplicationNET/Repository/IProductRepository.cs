using MigrationApplicationNET.Models;

namespace MigrationApplicationNET.Repository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllWithCategoryAsync(); // Listeleme (takipsiz + Include) 
        Task<Product?> GetDetailsAsync(int id); // Tek kayit gosterme (takipsiz + Include)
        Task<Product?> GetByIdAsync(int id); // Guncelleme ve silme islemleri icin (takipli) EF Core normal sartlarinda kullanilan fonksiyon
        Task<List<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);

    }
}
