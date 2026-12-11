using MigrationApplicationNET.Models;

namespace MigrationApplicationNET.Repository
{
    public interface IProductRepository
    {
        // CancellationToken = default -> Bu parametre, asenkron işlemlerde iptal etme yeteneği sağlar. Eğer bir işlem uzun sürüyorsa ve kullanıcı veya sistem tarafından iptal edilmek istenirse, bu token kullanılarak işlem durdurulabilir.
        // Default değeri, eğer çağıran taraf bir CancellationToken sağlamazsa, varsayılan olarak kullanılacak bir token sağlar.
        // CancellationToken, Son parametre olarak kullanilmali.

        Task<List<Product>> GetAllWithCategoryAsync(CancellationToken ct = default); // Listeleme (takipsiz + Include) 
        Task<Product?> GetDetailsAsync(int id,CancellationToken ct = default); // Tek kayit gosterme (takipsiz + Include)
        Task<Product?> GetByIdAsync(int id, CancellationToken ct = default); // Guncelleme ve silme islemleri icin (takipli) EF Core normal sartlarinda kullanilan fonksiyon
        Task<List<Product>> GetAllAsync(CancellationToken ct = default);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);

    }
}
