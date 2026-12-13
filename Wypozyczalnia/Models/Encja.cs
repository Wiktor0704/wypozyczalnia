namespace Wypozyczalnia.Models;

public abstract class Encja
{
    public int Id { get; set; }
    public abstract string Opis { get; }
    public override string ToString() => Opis;

    protected static string Wymagane(string v, string pole) =>
        string.IsNullOrWhiteSpace(v) ? throw new ArgumentException($"Pole „{pole}” jest wymagane.") : v.Trim();

    protected static decimal Nieujemne(decimal v, string pole) =>
        v < 0 ? throw new ArgumentException($"Pole „{pole}” nie może być ujemne.") : v;
}