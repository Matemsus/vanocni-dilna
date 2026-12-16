namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        Console.WriteLine("Co má Ježíšek nadělit?");
        string? vstup = " ";
        List<string> darky = new List<string>();
        double vstupCena = null;
        List<string> darky = new List<string>();
        List<double> cenaDarku = new List<double>();
        
        while (vstup.Length !=0)
        {
            vstup = Console.ReadLine();
            if (vstup.Length !=0)
            {
                darky.Add(vstup);
                cenaDarku.Add(vstupCena);
            }
        }

        Console.WriteLine("*****SEZNAM PRANI*****");
        
        for (int i = 1; i <= darky.Count; i++)
        {
            Console.WriteLine($"{i}.{darky[i - 1]}");
        }

        Console.WriteLine("**********************");

        Console.WriteLine($"Tolik darku si prejes: {darky.Count}");

        Console.ReadLine();

    }
}