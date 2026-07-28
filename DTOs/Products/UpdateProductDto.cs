public class UpdateProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public bool? IsDeleted { get; set; }
    public string? DeletedAt { get; set; }
    public IFormFile? Image { get; set; }
}