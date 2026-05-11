using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.Admin;

public class DeleteProductDto
{   
    [Required]
    public int Id { get; set; } // TODO
}