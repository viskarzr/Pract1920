using System;
using System.Collections.Generic;

namespace Pract1920.ModelsDB;

/// <summary>
/// Типы работ
/// </summary>
public partial class TypeWork
{
    public int IdType { get; set; }

    public string NameType { get; set; } = null!;

    public string UnitOf { get; set; } = null!;

    public virtual ICollection<PricingWork> PricingWorks { get; set; } = new List<PricingWork>();
}
