using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.CustomerOrder;

public class CustomerOrderDto
{
    public int Id { get; set; }
    
    public int OrderNumber { get; set; }
    
    public string OrderDescription { get; set; }
    
    public DateTime OrderDate { get; set; }
}