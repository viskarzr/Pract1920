using System;
using System.Collections.Generic;

namespace Pract1920.ModelsBD;

/// <summary>
/// Строительные объекты
/// </summary>
public partial class Bilding
{
    public int IdBild { get; set; }

    public string NameBild { get; set; } = null!;

    public string Locality { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateTime DateStart { get; set; }

    public virtual ICollection<AmountWork> AmountWorks { get; set; } = new List<AmountWork>();

    public virtual ICollection<FinishBilding> FinishBildings { get; set; } = new List<FinishBilding>();
}
