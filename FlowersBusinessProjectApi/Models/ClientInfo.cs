using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class ClientInfo
{
    public int ClientId { get; set; }

    public string ClientName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? PaymentMethod { get; set; }

    public DateOnly? RequestDate { get; set; }
}
