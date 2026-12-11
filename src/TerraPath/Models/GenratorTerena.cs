using System;

namespace TerraPath.Models;

public class GeneratorTerena
{
    public double LinInterpolacija(double a, double b, double t) => a + t * (b-a);
    public double SmoothStep(double t) => 3*t*t - 2*t*t*t;
    public Teren SumTerena(int sirina, int dolzina, int korak, int seme)
    {
        if (korak <= 0)
        {
            throw new ArgumentException("Korak mora biti vecji od 0.");
        }

        var rnd = new Random(seme);
        var stVozlisc = Math.Max(dolzina, sirina)/korak + 2;
        double[,] vozlisca = new double[stVozlisc, stVozlisc];

        for (int x = 0; x < stVozlisc; x++)
        {
            for (int y = 0; y < stVozlisc; y++)
            {
                vozlisca[x, y] = rnd.NextDouble();
            }
        }

        Teren t = new Teren(sirina, dolzina);

        for (int x = 0; x < sirina; x++)
        {
            for (int y = 0; y < dolzina; y++)
            {
                var levo = x / korak;
                var desno = levo + 1;

                var gor = y / korak;
                var dol = gor + 1;

                var tx = SmoothStep((x - levo*korak) / (double)korak);

                double zgoraj = LinInterpolacija(vozlisca[levo, gor], vozlisca[desno, gor], tx);
                double spodaj = LinInterpolacija(vozlisca[levo, dol], vozlisca[desno, dol], tx);

                var ty = SmoothStep((y - gor*korak) / (double)korak);

                double visina = LinInterpolacija(zgoraj, spodaj, ty);

                t.SpremeniVisino(x, y, visina);
            }
        }

        return t;
    }

    public double SkalarniProdukt(double x1, double y1, double x2, double y2) => x1 * x2 + y1 * y2;

    public Teren PerlinovSum(int sirina, int dolzina, int korak, int seme)
    {
        if (korak <= 0)
        {
            throw new ArgumentException("Korak mora biti vecji od 0.");
        }

        var rnd = new Random(seme);
        var stVozlisc = Math.Max(dolzina, sirina)/korak + 2;
        double[,] gx = new double[stVozlisc, stVozlisc];
        double[,] gy = new double[stVozlisc, stVozlisc];

        for (int x = 0; x < stVozlisc; x++)
        {
            for (int y = 0; y < stVozlisc; y++)
            {
                var theta = rnd.NextDouble() * 2 * Math.PI;
                gx[x, y] = Math.Cos(theta);
                gy[x, y] = Math.Sin(theta); 
            }
        }

        Teren t = new Teren(sirina, dolzina);

        double maks = double.MinValue;
        double min = double.MaxValue;

        for (int x = 0; x < sirina; x++)
        {
            for (int y = 0; y < dolzina; y++)
            {
                var levo = x / korak;
                var desno = levo + 1;

                var gor = y / korak;
                var dol = gor + 1;

                var tx = (x - levo*korak) / (double)korak;
                var ty = (y - gor*korak) / (double)korak;

                var p00 = SkalarniProdukt(gx[levo, gor], gy[levo, gor], tx, ty); //zgoraj levo
                var p10 = SkalarniProdukt(gx[desno, gor], gy[desno, gor], tx-1, ty); //zgoraj desno
                var p01 = SkalarniProdukt(gx[levo, dol], gy[levo, dol], tx, ty-1);  //spodaj levo
                var p11 = SkalarniProdukt(gx[desno, dol], gy[desno, dol], tx-1, ty-1); //spodaj desno

                double zgoraj = LinInterpolacija(p00, p10 ,SmoothStep(tx));

                double spodaj = LinInterpolacija(p01, p11, SmoothStep(tx));

                double visina = LinInterpolacija(zgoraj, spodaj, SmoothStep(ty));

                if (visina > maks) maks = visina;
                if (visina < min) min = visina;

                t.SpremeniVisino(x, y, visina);
            }
        }
        
        double razlika = maks - min;

        for (int x = 0; x < sirina; x++)
        {
            for (int y = 0; y < dolzina; y++)
            {
                double nova = 0;
                var v = t.Visina(x, y);
                if (razlika > 0)
                {
                    nova = (v - min) / (maks - min);
                }
                t.SpremeniVisino(x, y, nova);
            }
        }

        return t;
    }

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