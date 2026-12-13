namespace Wypozyczalnia.Models;

public abstract class Sprzet : Encja
{
    private string _nazwa = "";
    private decimal _cena, _wartosc;

    public string Nazwa { get => _nazwa; set => _nazwa = Wymagane(value, "Nazwa"); }
    public decimal CenaZaDzien { get => _cena; set => _cena = Nieujemne(value, "Cena za dzień"); }
    public decimal Wartosc { get => _wartosc; set => _wartosc = Nieujemne(value, "Wartość"); }
    public string Parametr { get; set; } = "";
    public StanTechniczny Stan { get; set; }
    public int LiczbaWypozyczen { get; private set; }

    public abstract string Typ { get; }
    protected abstract decimal ProcentKaucji { get; }
    protected abstract int LimitDoPrzegladu { get; }

    public virtual decimal ObliczKaucje() => Math.Round(Wartosc * ProcentKaucji, 2);
    public void UstawLicznik(int n) => LiczbaWypozyczen = Math.Max(0, n);

    public void ZarejestrujZwrot(StanTechniczny stan)
    {
        LiczbaWypozyczen++;
        Stan = stan == StanTechniczny.Sprawny && LiczbaWypozyczen >= LimitDoPrzegladu
            ? StanTechniczny.WymagaPrzegladu : stan;
    }

    public void WykonajPrzeglad()
    {
        LiczbaWypozyczen = 0;
        Stan = StanTechniczny.Sprawny;
    }

    public override string Opis => $"{Typ}: {Nazwa} (#{Id})";

    public static Sprzet Utworz(string typ) => typ switch
    {
        "Narty" => new Narty(),
        "Rower" => new Rower(),
        "Sprzęt wodny" => new SprzetWodny(),
        _ => throw new ArgumentException("Wybierz typ sprzętu.")
    };
}