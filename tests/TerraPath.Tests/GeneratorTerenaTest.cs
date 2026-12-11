using Avalonia.Controls;
using TerraPath.Models;

namespace GeneratorTerenaTest;

public class GeneratorTerenaTest
{
    [Fact]
    public void Sirina1()
    {
        var g = new GeneratorTerena();
        Assert.Throws<ArgumentException>(() => g.Gradient(1, 5));
    }

    [Fact]
    public void LeviRob()
    {
        var t = new GeneratorTerena().Gradient(10, 10);
        Assert.Equal(0.0, t.Visina(0, 3), 6);
    }
    [Fact]
    public void DesniRob()
    {
        var t = new GeneratorTerena().Gradient(10, 10);
        Assert.Equal(1.0, t.Visina(9, 3), 6);
    }
    [Fact]
    public void PerlinovSumSeme()
    {
        var t = new GeneratorTerena().PerlinovSum(10, 10, 5, 10);
        var g = new GeneratorTerena().PerlinovSum(10, 10, 5, 10);

        Assert.Equal(t.Visina(8,8), g.Visina(8,8));
    }
    [Fact]
    public void PerlinovSumRazpon()
    {
        var t = new GeneratorTerena().PerlinovSum(10, 10, 2, 10);

        for (int x = 0; x < t.Sirina; x++)
        {
            for (int y = 0; y < t.Dolzina; y++)
            {
                Assert.InRange(t.Visina(x, y), 0.0, 1.0);
            }
        }
    }
}