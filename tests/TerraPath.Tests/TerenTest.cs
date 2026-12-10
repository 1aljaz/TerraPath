using TerraPath.Models;

namespace TerraPath.Tests;

public class TerenTests
{
    [Fact]
    public void Sredina()
    {
        var t = new Teren(10, 10);
        Assert.Equal(8, t.Sosedje(5,5).Count);
    }
    [Fact]
    public void Kot()
    {
        var t = new Teren(10, 10);
        Assert.Equal(3, t.Sosedje(0, 0).Count);
    }
    [Fact]
    public void Rob()
    {
        var t = new Teren(10, 10);
        Assert.Equal(5, t.Sosedje(0, 5).Count);
    }
    [Fact]
    public void Ovira()
    {
        var t = new Teren(10, 10);
        t.SpremeniOviro(6, 6, true);
        Assert.Equal(7, t.Sosedje(5, 5).Count);
    }
}