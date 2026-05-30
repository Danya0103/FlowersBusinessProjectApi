using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class AssortmentInfo
{
    public int AssortmentId { get; set; }

    public string AssortmentTitle { get; set; } = null!;

    public int AssortmentQuantity { get; set; }

    public bool AssortmentAvailability { get; set; } 

    public decimal AssortmentUnitPrice { get; set; }
}
