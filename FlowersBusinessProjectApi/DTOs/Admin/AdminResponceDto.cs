using System.ComponentModel.DataAnnotations;

namespace FlowersBusinessProjectApi.DTOs.Admin;

public class AdminResponceDto
{
    [Required]
    public int TotalProducts { get; set; }

    [Required]
    public int TotalClients { get; set; }

    [Required]
    public int ActiveOrdersCount { get; set; }

    [Required]
    public decimal TotalRevenue { get; set; }
}