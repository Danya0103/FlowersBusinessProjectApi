using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.Assortment;


// DTO чисто для адміна - dto наповнення асортименту товарів що продаються
public class CreateProductDto 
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

// server status: 201, 404...