using System;
using System.Collections.Generic;

namespace Pract1920.ModelsBD;

public partial class TotalWorkPrice
{
    public string ВидРаботы { get; set; } = null!;

    public decimal? ИтоговаяСтоимость { get; set; }
}
