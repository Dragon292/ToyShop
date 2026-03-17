using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using System.Windows.Media;

namespace ToyShop.Model;

public partial class Tovar
{
    public string Articul { get; set; } = null!;

    public string NaimenTovar { get; set; } = null!;

    public string EdIzmer { get; set; } = null!;

    public decimal Price { get; set; }
    [NotMapped]
    public decimal ItogPrice => Price - Price * DeistvSkidka / 100;

    public string Postavsik { get; set; } = null!;

    public string Proizvoditel { get; set; } = null!;

    public string KetgorTovar { get; set; } = null!;

    public int DeistvSkidka { get; set; }

    public int KolvoNaSklad { get; set; }

    public string? OpisanieTovar { get; set; }

    public string? FotoTov { get; set; } = "/Resources/Images/picture.png";

    public virtual EdIzm EdIzmerNavigation { get; set; } = null!;

    [NotMapped]
    public TextDecorationCollection? PriceDecoration => Price != ItogPrice ? TextDecorations.Strikethrough : null;

    [NotMapped]
    public SolidColorBrush PriceColor => new(Price != ItogPrice ? Colors.Red : Colors.Black);

    [NotMapped]
    public Visibility NewPriceVisibility => Price != ItogPrice ? Visibility.Visible : Visibility.Hidden;

    [NotMapped]
    public SolidColorBrush Background => new((Color)ColorConverter.ConvertFromString(DeistvSkidka > 15 ? "#FFDEAD" : "#F5DEB3"));

    [NotMapped]
    public SolidColorBrush SkladColor => KolvoNaSklad > 0 ? new SolidColorBrush(Colors.Transparent) : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#aaeeff"));
}
