using System;
using System.Collections.Generic;

namespace ToyShop.Model;

public partial class ZakazItem
{
    public int IdZak { get; set; }

    public string Articul { get; set; } = null!;

    public int Kolich { get; set; }

    public virtual Tovar ArticulNavigation { get; set; } = null!;

    public virtual Zakaz IdZakNavigation { get; set; } = null!;
}
