using System;
using System.Collections.Generic;

namespace ToyShop.Model;

public partial class PynktVidach
{
    public int IdAdress { get; set; }

    public int IndexGor { get; set; }

    public string Gorod { get; set; } = null!;

    public string Ylisa { get; set; } = null!;

    public int Dom { get; set; }

    public virtual ICollection<Zakaz> Zakazs { get; set; } = new List<Zakaz>();
}
