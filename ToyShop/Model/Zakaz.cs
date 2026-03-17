using System;
using System.Collections.Generic;

namespace ToyShop.Model;

public partial class Zakaz
{
    public int NomerZakaza { get; set; }

    public DateOnly DataZakaza { get; set; }

    public DateOnly DataDostavki { get; set; }

    public int Adress { get; set; }

    public string LoginKlient { get; set; } = null!;

    public int KodPoluch { get; set; }

    public virtual PynktVidach AdressNavigation { get; set; } = null!;

    public virtual User LoginKlientNavigation { get; set; } = null!;
}
