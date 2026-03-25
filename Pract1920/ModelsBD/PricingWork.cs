using System;
using System.Collections.Generic;

namespace Pract1920.ModelsBD;

public partial class PricingWork
{
    public int IdWork { get; set; }

    public int TypeId { get; set; }

    public string NameWork { get; set; } = null!;

    public decimal Price { get; set; }
}
