using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class ClientInfo
{
    public int ClientId { get; set; }

    public string ClientName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateOnly? RequestDate { get; set; }

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
