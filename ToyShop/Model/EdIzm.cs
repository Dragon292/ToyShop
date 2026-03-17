using System;
using System.Collections.Generic;

namespace ToyShop.Model;

public partial class EdIzm
{
    public string EdIzmer { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
