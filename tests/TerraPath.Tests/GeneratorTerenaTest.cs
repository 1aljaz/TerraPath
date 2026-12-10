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
}