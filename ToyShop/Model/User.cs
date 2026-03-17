using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace ToyShop.Model;

public partial class User
{
    public string Role { get; set; } = "Гость";

    public string Fio { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual RolePol RoleNavigation { get; set; } = null!;

    public virtual ICollection<Zakaz> Zakazs { get; set; } = new List<Zakaz>();

    [NotMapped]
    public bool IsAdmin => Role == "Администратор";

    [NotMapped]
    public bool IsManager => Role == "Менеджер";

    [NotMapped]
    public bool IsUser => Role == "Авторизованный клиент";

    [NotMapped]
    public bool IsGuest => Role == "Гость";

    [NotMapped]
    public UserUiVisability UiVisability
    {
        get
        {
            if (IsAdmin) return new UserUiVisability
            {
                StoreFilterVisible = true,
                StoreButtonsVisible = true,
                OrdersVisible = true,
                OrdersButtonsVisible = true
            };
            else if (IsManager) return new UserUiVisability
            {
                StoreFilterVisible = true,
                StoreButtonsVisible = false,
                OrdersVisible = true,
                OrdersButtonsVisible = false
            };
            return new UserUiVisability();
        }
        set;
    }
}
