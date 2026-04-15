using System;
using System.Collections.Generic;

namespace Pract1920.ModelsDB;

/// <summary>
/// Объем работ
/// </summary>
public partial class AmountWork
{
    public int IdAmount { get; set; }

    public int BildId { get; set; }

    public int WorkId { get; set; }

    public decimal AmountWork1 { get; set; }

    public virtual Bilding Bild { get; set; } = null!;

    public virtual PricingWork Work { get; set; } = null!;
}
