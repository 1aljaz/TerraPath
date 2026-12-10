using System.Collections.Generic;

namespace TerraPath.Models;

public class Teren
{
    private readonly double[,] visine;
    private readonly bool[,] ovire;

    private static readonly int[] dx = {1, 1, 1, 0, 0, -1, -1, -1};
    private static readonly int[] dy = {1, 0, -1, 1, -1, 1, -1, 0};

    public int Sirina => visine.GetLength(0);
    public int Dolzina => visine.GetLength(1);

    public Teren(int sirina, int visina)
    {
        visine = new double[sirina, visina];
        ovire = new bool[sirina, visina];
    }

    public void SpremeniVisino(int x, int y, double v)
    {
        visine[x,y] = v;
    }

    public void SpremeniOviro(int x, int y, bool jeOvira)
    {
        ovire[x, y] = jeOvira;
    }

    public bool JePrehodna(int x, int y)
    {
        return x>=0 && x < Sirina && y>=0 && y< Dolzina && !ovire[x, y];
    }

    public double Visina(int x, int y)
    {
        return visine[x, y];
    }

    public List<(int, int)> Sosedje(int x, int y)
    {
        List<(int, int)> ret = new();
        for (int i = 0; i < 8; i++)
        {
            if (JePrehodna(x+dx[i], y + dy[i]))
            {
                ret.Add((x+dx[i], y+dy[i]));
            }
        }
        return ret;
    }
}