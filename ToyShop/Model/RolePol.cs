using System;
using System.Collections.Generic;

namespace ToyShop.Model;

public partial class RolePol
{
    public string Role { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
