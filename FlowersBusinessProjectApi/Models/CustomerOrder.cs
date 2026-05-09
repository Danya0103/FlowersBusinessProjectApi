using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class CustomerOrder
{
    public int CustomerOrderId { get; set; }

    public string CustomerOrderNumber { get; set; } = null!;

    public int? CustomerId { get; set; }

    public string? CustomerOrderDescription { get; set; }

    public DateTime? CustomerOrderDate { get; set; }
}
