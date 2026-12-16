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

        while (vstup.Length !=0)
        {
            vstup = Console.ReadLine();
            if (vstup.Length !=0)
            {
                darky.Add(vstup);
            }
        }

        Console.WriteLine("*****SEZNAM PRANI*****");
        
        for (int i = 0; i < darky.Count; i++)
        {
            Console.WriteLine($"{i+1}. {darky]}");
        }

        Console.WriteLine("**********************");
    }
}