using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.ClientList;

public class AddClientDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } 
    
    [Required, Range(0, 15)]
    public string PhoneNumber { get; set; }
    
    [Required]
    public string Payment { get; set; } // TODO Enum payment 
    
    public DateTime? OrderDate { get; set; } // TODO: Model
    
    [Required]
    public bool Block { get; set; }
}


