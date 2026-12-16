namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        Console.WriteLine("Co má Ježíšek nadělit?");
        string? vstup = " ";
        List<string> darecky = new List<string>();

        while (vstup.Length !=0)
        {
            vstup = Console.ReadLine();
            if (vstup.Length !=0)
            {
                darecky.Add(vstup);
            }
        }

        
}