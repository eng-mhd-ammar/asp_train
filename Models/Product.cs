using System.ComponentModel.DataAnnotations;

public class Product : BaseEntity{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Required]
    public decimal Price { get; set; }
    
    [Required]
    public int Quantity { get; set; }

    public string? ImageUrl { get; set; }
}