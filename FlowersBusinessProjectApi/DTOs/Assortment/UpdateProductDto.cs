using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.Assortment;

public class UpdateProductDto
{
    [Required, MaxLength(100)]
    public string Title { get; set; } 
    
    [Required, Range(0, 1000)]
    public int Quantity { get; set; }
    
    [Required]
    public string Availability { get; set; }
    
    [Range(0, 100000)]
    public decimal? Price { get; set; }
    
    public DateTime? ExpirationDate { get; set; }
}