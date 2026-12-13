using System.Globalization;
using Microsoft.Data.Sqlite;
using Wypozyczalnia.Models;

namespace Wypozyczalnia.Data;

public class KlientRepozytorium : Repozytorium<Klient>
{
    public KlientRepozytorium(Baza b) : base(b) { }
    protected override string Tabela => "Klienci";
    protected override Dictionary<string, object> NaPola(Klient k) => new()
    { ["Imie"] = k.Imie, ["Nazwisko"] = k.Nazwisko, ["Telefon"] = k.Telefon };
    protected override Klient Mapuj(SqliteDataReader r) => new()
    { Imie = Txt(r, "Imie"), Nazwisko = Txt(r, "Nazwisko"), Telefon = Txt(r, "Telefon") };
}