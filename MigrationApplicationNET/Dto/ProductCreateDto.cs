namespace MigrationApplicationNET.Dto
{

    // POST ile gelen veri. 
    public class ProductCreateDto
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
