using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.OrderList;

public class OrderResponceDto
{
    public int Id { get; set; }
    
    public string? Description { get; set; }
    
    public DateTime? MadeToOrderDate { get; set; }
    
    public decimal Price { get; set; }
    
    public int ClientId { get; set; }
}