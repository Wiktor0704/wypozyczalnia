using System.Globalization;
using Microsoft.Data.Sqlite;
using Wypozyczalnia.Models;

namespace Wypozyczalnia.Data;

public class RezerwacjaRepozytorium : Repozytorium<Rezerwacja>
{
    public RezerwacjaRepozytorium(Baza b) : base(b) { }
    protected override string Tabela => "Rezerwacje";
    protected override Dictionary<string, object> NaPola(Rezerwacja x) => new()
    {
        ["KlientId"] = x.KlientId,
        ["SprzetId"] = x.SprzetId,
        ["DataOd"] = x.DataOd.ToString("yyyy-MM-dd"),
        ["DataDo"] = x.DataDo.ToString("yyyy-MM-dd"),
        ["Status"] = (int)x.Status,
        ["Kaucja"] = x.Kaucja,
        ["Oplata"] = x.Oplata,
        ["Potracenie"] = x.Potracenie
    };
    protected override Rezerwacja Mapuj(SqliteDataReader r) => new()
    {
        KlientId = Int(r, "KlientId"),
        SprzetId = Int(r, "SprzetId"),
        DataOd = DateTime.Parse(Txt(r, "DataOd"), CultureInfo.InvariantCulture),
        DataDo = DateTime.Parse(Txt(r, "DataDo"), CultureInfo.InvariantCulture),
        Status = (StatusRezerwacji)Int(r, "Status"),
        Kaucja = Dec(r, "Kaucja"),
        Oplata = Dec(r, "Oplata"),
        Potracenie = Dec(r, "Potracenie")
    };
}