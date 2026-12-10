using System;

namespace TerraPath.Models;

public class GeneratorTerena
{
    public Teren Gradient(int sirina, int visina)
    {
        if (sirina < 2)
        {
            throw new ArgumentException ("Gradient mora biti sirok vsaj 2.");
        }
        Teren t = new Teren(sirina, visina);

        for (int x = 0; x < sirina; x++)
        {
            for (int y = 0; y < visina; y++)
            {
                t.SpremeniVisino(x, y, x/(double)(sirina-1));
            }
        }

        return t;
    }
}