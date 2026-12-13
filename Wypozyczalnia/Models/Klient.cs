namespace Wypozyczalnia.Models;

public class Klient : Encja
{
    private string _imie = "", _nazwisko = "", _telefon = "";
    public string Imie { get => _imie; set => _imie = Wymagane(value, "Imię"); }
    public string Nazwisko { get => _nazwisko; set => _nazwisko = Wymagane(value, "Nazwisko"); }
    public string Telefon { get => _telefon; set => _telefon = Wymagane(value, "Telefon"); }
    public override string Opis => $"{Imie} {Nazwisko} (#{Id})";
}