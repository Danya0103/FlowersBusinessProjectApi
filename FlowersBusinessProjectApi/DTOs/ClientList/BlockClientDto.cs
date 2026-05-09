using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.ClientList;

public class BlockClientDto
{
    [Required]
    public int Id { get; set; }
}