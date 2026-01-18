using System;

class Program
{
    static void Main()
    {
        Console.Write("Ange ett heltal: ");
        int i1 = int.Parse(Console.ReadLine());

        int i2 = AntalPrimtalMindreÄn(i1);
        Console.WriteLine($"Det finns {i2} primtal mindre än {i1}.");
    }

    static bool ÄrPrimtal(int i3)
    {
        if (i3 <= 1)
            return false;

        for (int i = 2; i < i3; i++)
        {
            if (i3 % i == 0)
                return false;
        }

        return true;
    }

    static int AntalPrimtalMindreÄn(int i4)
    {
        int i5 = 0;

        for (int i = 2; i < i4; i++)
        {
            if (ÄrPrimtal(i))
                i5++;
        }

        return i5;
    }
}
