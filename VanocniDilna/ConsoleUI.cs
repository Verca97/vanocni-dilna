using System.Text;

namespace VanocniDilna;

public class ConsoleUI
{
    private List<string> _seznamDarku;
    public ConsoleUI()
    {
        NacteniDarku();
    }

    public void NacteniDarku()
    {
        _seznamDarku = new List<string>();
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        string nazevDarku = null;
        do
        { 
            Console.WriteLine("Co ti Ježíšek nadělí?");
            nazevDarku = Console.ReadLine();
            if (nazevDarku.IsWhiteSpace() != true)
            {
                _seznamDarku.Add(nazevDarku);
            }
        } while (nazevDarku.IsWhiteSpace() == false);

        Console.WriteLine(VypisDarku());
        

    }

    public string VypisDarku()
    {
        int pocet = 1;
        StringBuilder vypis = new StringBuilder();
        foreach (string darek in _seznamDarku)
        {
            vypis.Append(pocet + ". " + darek + ", ");
            pocet++;
        }

        return vypis.ToString();
    }
    
}