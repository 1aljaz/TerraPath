using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using TerraPath.Models;

namespace TerraPath.Views;

public class TerenCanvas : Control
{
    public Teren? Teren {get; set;}
    public override void Render(DrawingContext context)
    {
        if (Teren == null) return;
        double celica = Math.Max(1, Math.Floor(Math.Min(Bounds.Width / Teren.Sirina, Bounds.Height / Teren.Dolzina)));
        for (int x = 0; x < Teren.Sirina; x++)
        {
            for (int y = 0; y < Teren.Dolzina; y++)
            {
                byte siva = (byte)(Teren.Visina(x, y) * 255);
                var barva = new SolidColorBrush(Color.FromRgb(siva, siva, siva));
                var pravokotnik = new Rect(x*celica,y*celica, celica, celica);
                context.FillRectangle(barva, pravokotnik);
            }
        }
        base.Render(context);
    }
}