using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class ClientInfo
{
    public int ClientId { get; set; }

    public string ClientName { get; set; } = null!;

    public string ClientPhoneNumber { get; set; } = null!;

    public string ClientPaymentMethod { get; set; } = null!;

    public DateOnly? ClientRequestDate { get; set; }
    
    public bool ClientBlock { get; set; }

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
