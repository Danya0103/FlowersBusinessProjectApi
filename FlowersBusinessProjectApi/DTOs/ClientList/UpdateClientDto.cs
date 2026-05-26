using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.ClientList;

public class UpdateClientDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } 
    
    [Required, Range(0, 15)]
    public int PhoneNumber { get; set; }
    
    [Required]
    public string Payment { get; set; } // TODO Enum payment 
    
    public DateTime? OrderDate { get; set; }
    
    [Required]
    public bool Block { get; set; }
}