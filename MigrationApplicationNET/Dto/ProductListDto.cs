namespace MigrationApplicationNET.Dto
{
    // Dışarıya gösterilecek olan ürün listesi için kullanılan DTO sınıfıdır.
    public class ProductListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string CategoryName { get; set; }
    }
}
