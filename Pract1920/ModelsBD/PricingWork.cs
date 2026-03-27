using System;
using System.Collections.Generic;

namespace Pract1920.ModelsBD;

/// <summary>
/// Расценки
/// </summary>
public partial class PricingWork
{
    public int IdWork { get; set; }

    public int TypeId { get; set; }

    public string NameWork { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual ICollection<AmountWork> AmountWorks { get; set; } = new List<AmountWork>();

    public virtual TypeWork Type { get; set; } = null!;
}
