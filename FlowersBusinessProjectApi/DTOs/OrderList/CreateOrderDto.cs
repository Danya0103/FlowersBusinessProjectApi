using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.OrderList;

public class CreateOrderDto
{
    [Required, MaxLength(100)]
    public string Description { get; set; }
    
    public DateTime? MadeToOrderDate { get; set; }
    
    [Required]
    public decimal Price { get; set; }
    
    public int ClientId { get; set; } // ???
}