using System;
using System.Collections.Generic;

namespace FlowersBusinessProjectApi.Models;

public partial class AssortmentInfo
{
    public int AssortmentId { get; set; }

    public string AssortmentTitle { get; set; } = null!;

    public string? AssortmentQuantity { get; set; }

    public string? AssortmentAvailability { get; set; }

    public string? AssortmentUnitPrice { get; set; }

    public string? AssortmentShelfLife { get; set; }
}
