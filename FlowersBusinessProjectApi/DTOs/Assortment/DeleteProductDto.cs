using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.Assortment;

public class DeleteProductDto
{   
    [Required]
    public int Id { get; set; }
}