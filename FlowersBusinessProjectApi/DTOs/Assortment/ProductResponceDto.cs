namespace FlowersBusinessProjectApi.DTOs.Assortment;

public class ProductResponceDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public int Quantity { get; set; }
    
    public string Availability { get; set; }
    
    public decimal? Price { get; set; }
    
    public DateTime? ExpirationDate { get; set; }
}