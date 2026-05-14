using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class CustomerOrder
{
    public int CustomerOrderId { get; set; }

    public string? CustomerOrderDescription { get; set; }

    public DateTime? CustomerOrderDate { get; set; }

    public decimal CustomerOrderPrice { get; set; }

    public int? CustomerClientId { get; set; }

    public virtual ClientInfo? CustomerClient { get; set; }
}
