namespace VanocniDilna;

public class Darek
{
    private double _cena;
    private string _nazev;

    public double Cena
    {
        get { return _cena; }
        set
        {
            if (value >= 0)
            {
                _cena = value;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Cena musi byt nezaporna");
            }
        }
    }

    public string Nazev
    {
        get => _nazev;
        set => _nazev = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Darek(string nazev, double cena)
    {
        Nazev = nazev;
        Cena = cena;
    }

    public override string ToString()
    {
        return Nazev + ", cena: " + Cena + "Kč ";
    }
}