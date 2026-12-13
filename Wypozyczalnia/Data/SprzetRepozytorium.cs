using System.Globalization;
using Microsoft.Data.Sqlite;
using Wypozyczalnia.Models;

namespace Wypozyczalnia.Data;

public class SprzetRepozytorium : Repozytorium<Sprzet>
{
    public SprzetRepozytorium(Baza b) : base(b) { }
    protected override string Tabela => "Sprzet";
    protected override Dictionary<string, object> NaPola(Sprzet s) => new()
    {
        ["Typ"] = s.Typ,
        ["Nazwa"] = s.Nazwa,
        ["Cena"] = s.CenaZaDzien,
        ["Wartosc"] = s.Wartosc,
        ["Parametr"] = s.Parametr,
        ["Stan"] = (int)s.Stan,
        ["Licznik"] = s.LiczbaWypozyczen
    };
    protected override Sprzet Mapuj(SqliteDataReader r)
    {
        var s = Sprzet.Utworz(Txt(r, "Typ"));
        s.Nazwa = Txt(r, "Nazwa");
        s.CenaZaDzien = Dec(r, "Cena");
        s.Wartosc = Dec(r, "Wartosc");
        s.Parametr = Txt(r, "Parametr");
        s.Stan = (StanTechniczny)Int(r, "Stan");
        s.UstawLicznik(Int(r, "Licznik"));
        return s;
    }
}