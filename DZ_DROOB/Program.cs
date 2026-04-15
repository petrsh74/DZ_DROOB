using System;

struct Drib
{
    public int Numerator { get; set; }
    public int Denominator { get; set; }

    public Drib(int numerator, int denominator)
    {
        Numerator = numerator;
        Denominator = denominator == 0 ? 1 : denominator;
        zmensh();
    }

   public void zmensh()
    {
        int obsh_dil = Obsh_dil(Numerator, Denominator);
        Numerator /= obsh_dil;
        Denominator /= obsh_dil;
    }

    private static int Obsh_dil(int a, int b)
    {
        return b == 0 ? Math.Abs(a) : Obsh_dil(b, a % b);
    }

    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }
}

static class FractionCalculator
{
    public static Drib Add(Drib a, Drib b)
    {
        return new Drib(a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                        a.Denominator * b.Denominator);
    }

    public static Drib minus(Drib a, Drib b)
    {
        return new Drib(a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                        a.Denominator * b.Denominator);
    }

    public static Drib mnosh(Drib a, Drib b)
    {
        return new Drib(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
    }

    public static Drib dil(Drib a, Drib b)
    {
        return new Drib(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
    }
}

class Program
{
    static void Main()
    {
        Drib f1 = new Drib(2, 3);
        Drib f2 = new Drib(3, 4);

        Console.WriteLine($"f1 = {f1}");
        Console.WriteLine($"f2 = {f2}");

        Console.WriteLine($"Додавання: {FractionCalculator.Add(f1, f2)}");
        Console.WriteLine($"Віднімання: {FractionCalculator.minus(f1, f2)}");
        Console.WriteLine($"Множення: {FractionCalculator.mnosh(f1, f2)}");
        Console.WriteLine($"Ділення: {FractionCalculator.dil(f1, f2)}");
    }
}
