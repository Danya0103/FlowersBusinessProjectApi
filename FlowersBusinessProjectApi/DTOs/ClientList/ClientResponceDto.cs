namespace FlowersBusinessProjectApi.DTOs.ClientList;

public class ClientResponceDto
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public string PhoneNumber { get; set; }
    
    public string Payment { get; set; }
    
    public DateTime? ExpirationDate { get; set; }
    
    public bool Block { get; set; }
}