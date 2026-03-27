using System;
using System.Collections.Generic;

namespace Pract1920.ModelsBD;

/// <summary>
/// Окончание работ
/// </summary>
public partial class FinishBilding
{
    public int IdFinish { get; set; }

    public int BildId { get; set; }

    public DateTime? DateFinished { get; set; }

    public virtual Bilding Bild { get; set; } = null!;
}
