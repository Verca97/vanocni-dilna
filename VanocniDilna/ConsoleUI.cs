using System.Text;

namespace VanocniDilna;

public class ConsoleUI
{
    private List<Darek> _seznamDarku;
    private int _pocetDarku;
    public ConsoleUI()
    {
        PocetDarku = 0;
        NacteniDarku();
    }

    private int PocetDarku
    {
        get => _pocetDarku;
        set => _pocetDarku = value;
    }

    public void NacteniDarku()
    {
        _seznamDarku = new List<Darek>();
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        string nazevDarku = null;
        double cena = 0;
        bool probehlo;
        do
        { 
            Console.WriteLine("Co ti Ježíšek nadělí?");
            nazevDarku = Console.ReadLine();
            if (nazevDarku.IsWhiteSpace() != true)
            {
                PocetDarku++;
                probehlo = false;
                do
                {
                    Console.WriteLine("Kolik ten dárek stojí?");
                    try
                    {
                        cena = Int32.Parse(Console.ReadLine());
                        probehlo = true;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Cena darku musi byt nezaporne cislo");
                    }
                } while (!probehlo || cena < 0);
                _seznamDarku.Add(new Darek(nazevDarku, cena));
            }
        } while (nazevDarku.IsWhiteSpace() == false);

        Console.WriteLine(VypisDarku());
        Console.WriteLine("Dárků v seznamu máš: " + PocetDarku + ". Celkem to bude stát " + CelkovaCena() + "Kč.");
        Console.WriteLine("Pro ukončení programu napiš enter");
        Console.ReadKey();


    }

    public string VypisDarku()
    {
        int pocet = 1;
        StringBuilder vypis = new StringBuilder();
        foreach (Darek darek in _seznamDarku)
        {
            vypis.Append(pocet + ". " + darek.ToString() + "\n");
            pocet++;
        }

        return vypis.ToString();
    }

    public double CelkovaCena()
    {
        double cena = 0;
        foreach (Darek darek in _seznamDarku)
        {
            cena += darek.Cena;
        }

        return cena;
    }
    
    
    
    
}